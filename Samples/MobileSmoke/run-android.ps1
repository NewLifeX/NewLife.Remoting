param(
    [String]$Configuration = "Release",
    [Int32]$TimeoutSec = 180
)

$ErrorActionPreference = "Stop"

$root = Resolve-Path "$PSScriptRoot/../.."
$project = Join-Path $PSScriptRoot "MobileSmoke.csproj"
$package = "com.newlife.smoke.remoting"
$artifacts = Join-Path $root "Bin/MobileSmoke/artifacts"
New-Item -ItemType Directory -Force -Path $artifacts | Out-Null

# 项目是 android+ios 双目标，必须把目标框架收窄到单一平台；
# 否则在 Linux/macOS 上只跑一端时，还原期仍会解析另一平台的 workload，缺失时直接 NETSDK1178。
# 模拟器冒烟在 Mono 上运行，关闭 AOT/R8 与体积优化；保留调试符号，并使用完整嵌入的程序集与运行时。
dotnet build $project -c $Configuration -f net10.0-android -p:MobileTargetFramework=net10.0-android `
    -p:AndroidUseSharedRuntime=true -p:AndroidUseFastDeployment=false -p:EmbedAssembliesIntoApk=true `
    -p:PublishAot=false -p:RunAOTCompilation=false -p:PublishTrimmed=false -p:AndroidEnableProfiledAot=false `
    -p:AndroidLinkTool= -p:AndroidPackageFormat=apk -p:AndroidIncludeDebugSymbols=true --nologo
if ($LASTEXITCODE -ne 0) { throw "Android build failed" }

$apk = Get-ChildItem (Join-Path $root "Bin/MobileSmoke") -Recurse -Filter *-Signed.apk |
    Where-Object { $_.FullName -match 'android' } |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $apk) {
    $apk = Get-ChildItem (Join-Path $root "Bin/MobileSmoke") -Recurse -Filter *.apk |
        Where-Object { $_.FullName -match 'android' } |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
}
if (-not $apk) { throw "APK not found" }
$apk | Select-Object FullName,Length,LastWriteTime | Out-Host
# 保留安装包构建信息，便于核对安装 APK 的签名与调试属性。
& apksigner verify --print-certs $apk.FullName *> (Join-Path $artifacts "android-signature.txt")
adb install -r $apk.FullName | Out-Host
if ($LASTEXITCODE -ne 0) { throw "adb install failed: $($apk.Name)" }
adb shell pm path $package | Out-Host
adb logcat -c
# 不用 monkey：显式从 MainLauncher 解析组件并启动，安装/启动错误直接捕获。
$activity = adb shell cmd package resolve-activity --brief -c android.intent.category.LAUNCHER $package
if ($LASTEXITCODE -ne 0 -or -not $activity) { throw "Launcher activity not found for $package" }
$component = $activity | Select-Object -Last 1 | ForEach-Object { $_.Trim() }
$component | Set-Content -LiteralPath (Join-Path $artifacts "android-launch.txt") -Encoding utf8
adb logcat -c
# 读用同一 ADB 会话的启动结果——崩溃可能发生在 am 返回之前。
$launchLog = Join-Path $artifacts "android-start.txt"
adb shell am start -W -n $component 2>&1 | Tee-Object -FilePath $launchLog | Out-Host
if ($LASTEXITCODE -ne 0) { throw "Android activity failed to start: $component" }

$deadline = (Get-Date).AddSeconds($TimeoutSec)
while ((Get-Date) -lt $deadline) {
    $logs = adb logcat -d
    $logs | Out-File (Join-Path $artifacts "android-logcat.txt") -Encoding utf8
    $hit = $logs | Select-String "SMOKE_OK|SMOKE_FAIL" | Select-Object -Last 1
    if ($hit) {
        Write-Host $hit.Line
        if ($hit.Line -match "SMOKE_OK") { exit 0 }
        adb logcat -d -s MobileSmoke:* | Out-Host
        exit 1
    }
    Start-Sleep -Seconds 2
}

# 超时原因是应用启动失败、崩溃还是断言未结束，用每次采样保留的完整 logcat 定位。
adb logcat -d -s MobileSmoke:* | Out-Host
throw "Android smoke timed out"
