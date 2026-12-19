#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
PROJECT="$ROOT/Samples/MobileSmoke/MobileSmoke.csproj"
CONFIGURATION="${CONFIGURATION:-Release}"

# 模拟器与宿主同架构：arm64 主机用 iossimulator-arm64，x64 主机用 iossimulator-x64
if [ "$(uname -m)" = "arm64" ]; then
  DEFAULT_RUNTIME="iossimulator-arm64"
else
  DEFAULT_RUNTIME="iossimulator-x64"
fi
RUNTIME="${RUNTIME:-$DEFAULT_RUNTIME}"
# 构建和运行使用同一个 iOS workload 所在目录，不混用宿主预装的其他 SDK。
DOTNET_ROOT="${DOTNET_ROOT:-${HOME}/.dotnet}"
export DOTNET_ROOT
PATH="$DOTNET_ROOT:$PATH"

BUNDLE_ID="com.newlife.smoke.remoting"
TIMEOUT="${TIMEOUT:-180}"
ARTIFACTS="$ROOT/Bin/MobileSmoke/artifacts"

mkdir -p "$ARTIFACTS"

# 项目是 android+ios 双目标，必须把目标框架收窄到单一平台；
# 否则 macOS 上还原期仍会解析 Android workload，缺失时直接 NETSDK1178。
# 模拟器不发布；用解释器运行预编译包，由模拟器执行全部断言。程序集的链接方式由项目中的 MtouchLink 控制。
dotnet build "$PROJECT" -c "$CONFIGURATION" -f net10.0-ios \
  -p:MobileTargetFramework=net10.0-ios -p:RuntimeIdentifier="$RUNTIME" \
  -p:MtouchUseInterpreter=true -p:MtouchUseLlvm=false --nologo

APP="$(find "$ROOT/Bin/MobileSmoke/net10.0-ios/$RUNTIME" -maxdepth 3 -name "*.app" -print -quit 2>/dev/null || true)"
if [ -z "$APP" ]; then
  echo "iOS app bundle not found."
  exit 1
fi

UDID="$(xcrun simctl list devices available | awk -F '[()]' '/iPhone/ {print $2; exit}')"
if [ -z "$UDID" ]; then
  echo "No iPhone simulator available."
  exit 1
fi

xcrun simctl boot "$UDID" 2>/dev/null || true
xcrun simctl bootstatus "$UDID" -b > "$ARTIFACTS/ios-boot.log" 2>&1 || {
  cat "$ARTIFACTS/ios-boot.log"
  exit 1
}
xcrun simctl install "$UDID" "$APP"
xcrun simctl terminate "$UDID" "$BUNDLE_ID" 2>/dev/null || true
xcrun simctl launch "$UDID" "$BUNDLE_ID"

RESULT=""
DEADLINE=$((SECONDS + TIMEOUT))
while [ "$SECONDS" -lt "$DEADLINE" ]; do
  DATA_DIR="$(xcrun simctl get_app_container "$UDID" "$BUNDLE_ID" data 2>/dev/null || true)"
  if [ -n "$DATA_DIR" ]; then
    RESULT="$(find "$DATA_DIR" -name smoke.json -print -quit 2>/dev/null || true)"
    if [ -n "$RESULT" ]; then break; fi
  fi
  sleep 1
done

if [ -z "$RESULT" ]; then
  echo "smoke.json not found within ${TIMEOUT}s."
  xcrun simctl spawn "$UDID" log show --last 2m --style compact --predicate 'process == "MobileSmoke"' > "$ARTIFACTS/ios-log.txt" 2>&1 || true
  cat "$ARTIFACTS/ios-log.txt" || true
  exit 1
fi

cp "$RESULT" "$ARTIFACTS/ios-smoke.json"
cat "$RESULT"
python3 - "$RESULT" <<'PY'
import json, sys
with open(sys.argv[1], encoding="utf-8") as stream:
    result = json.load(stream)
if not result.get("pass") or result.get("fail") != 0:
    raise SystemExit("iOS smoke did not pass")
PY
echo "iOS smoke passed."
