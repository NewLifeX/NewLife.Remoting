# 新生命远程通信库（NewLife.Remoting）变更日志

## v4.2.2027.0101 (2027-01-01)

> 本版本以 AOT 诊断与客户端可观测性为主，公共 API 向后兼容；两个发布包的 VersionPrefix 升至 4.2。

### 源生成器与 AOT 诊断
- **编译期诊断**：源生成器新增 NLREM0001~NLREM0004，针对运行期类型注册、非字面量方法名、`InvokeAsync<Object>` 复杂载荷与自定义值类型流式元素给出 Info/Warning 提示，默认不阻断构建
- **运行期诊断开关**：`ApiHost.AotDiagnostic` 开启后，服务启动阶段输出动态代码可用性、动作调用委托命中率与流式泵数量，并对 AOT 下可能回退反射的动作输出告警；新增 `ApiActionTable.StreamPumpCount` 统计属性
- **SQLite 裁剪根自动注入**：Extensions 新增 buildTransitive 目标，应用引用 Microsoft.Data.Sqlite 且启用 PublishAot/PublishTrimmed 时自动追加四项 SQLite 裁剪根，已声明项自动去重，可通过 `NewLifeRemotingAutoSqliteTrimmer=false` 关闭

### 客户端
- **HTTP 原始日志**：ClientBase 新增带 `ApiContext` 的 `InvokeAsync`/`OnInvokeAsync` 重载，调试级别下直接记录实际请求与响应原文（二进制仅显示字节数），不再为日志重复序列化对象；HTTP 请求同时透传 Tracer

### Bug 修复
- **[fix]** WebSocket 令牌续期或刷新后立即断开旧连接并用新令牌重连，不再等待旧连接自然断开
- **[fix]** 补齐 AOT 诊断日志的 31 种语言译文

### 测试与质量
- **测试稳定性**：隔离共享工作目录与端口回收竞态；WebSocket 重连用例改由信号控制服务端关闭，消除并行负载下的时序竞态
- **AOT 冒烟**：新增自定义值类型流、运行期类型注册与 AotDiagnostic 等场景，核心冒烟扩展至 26 项并同步 AOT 兼容性文档
- **CI**：修复 iOS 移动冒烟工具链、Alpine 测试宿主与 .NET 10 CI 兼容问题，增强端口分配探针

### 依赖更新
- **NewLife.Core**：升级至 12.2.2027.101（最新正式版）；NewLife.XCode 升级至 12.5.2027.101（最新正式版）；NewLife.IoT 3.2.2026.1024、NewLife.UnitTest 1.2.2026.1201 已核对为最新正式版，保持不变
- **样例与测试**：NewLife.Cube.Core 6.17.2026.1202 已核对为最新正式版；NewLife.Redis 升级至 7.0.2027.101，NewLife.MQTT 升级至 4.2.2027.101，NewLife.Stardust/Stardust.Extensions 3.11.2026.1201 已核对为最新正式版；Microsoft.Data.Sqlite 与 System.Speech 至 11.0.1
- **构建与测试工具**：Microsoft.SourceLink.GitHub 升级至 11.0.101，Microsoft.NET.Test.Sdk 至 18.13.0，xunit.runner.visualstudio 至 4.0.2，Microsoft.Extensions.DependencyInjection 至 11.0.1（net8.0 目标使用 10.0.16），Microsoft.AspNetCore.Mvc.Testing 至 10.0.16（net10.0 可用的最新正式版），测试工程 Microsoft.CodeAnalysis.CSharp 至 5.13.0；源生成器保留 4.8.0，以兼容 SDK 8/10/11 编译器，避免 CS9057 导致分析器无法加载

### 文档
- README 扩充至 20 种语言并同步生态版图与 NuGet 包说明

---

## v4.1.2026.1201 (2026-12-01)

> 本版本以安全加固与通信稳定性为主，公共 API 保持兼容；部分安全默认值收紧，依赖旧行为的宿主需按「行为变更与兼容性」显式开启对应开关。

### 安全加固
- **设备身份绑定**：首次登记绑定设备 Uuid，密钥校验通过后比对唯一标识，不一致默认拒绝（`AllowIdentityMismatch` 可放宽为仅告警）；历史数据缺 Uuid 时在鉴权成功后补录
- **密钥重置收紧**：设备鉴权失败默认拒绝重置密钥，仅在显式开启恢复流程且全局注册策略允许时放行；注册失败恢复注册前内存快照，避免实体缓存被未保存密钥污染
- **命令下发鉴权**：`SendCommand` 在服务层先验令牌再查设备，拒绝刷新令牌与设备自身令牌作为调用凭据，避免任一设备登录后控制其它设备
- **令牌来源收敛**：默认只认 `Authorization: Bearer`，Query/Cookie/`X-Token` 需通过 `ApiFilterAttribute.AllowTokenInQuery/AllowTokenInCookie/AllowTokenInHeader` 显式开启
- **成对吊销**：访问令牌与刷新令牌写入同一会话标识，注销时一并吊销，刷新令牌用过立即失效；畸形令牌解码异常统一收敛为鉴权失败
- **回包与日志脱敏**：非业务异常统一回 500 + `Internal Server Error` + traceId，完整异常只写日志与设备历史；日志参数递归脱敏，下发的设备密钥只保留末四位
- **可信代理**：默认不信任 `X-Forwarded-For` 等转发头，仅当直连来源命中 `WebHelper.TrustedProxies` 才解析转发链
- **诊断端点最小化**：`Api/Info` 与 `Api/All` 默认只返回最小健康检查，机器名、内网 IP、程序集版本与会话统计需 `ApiServer.EnableDiagnostics=true`
- **背压与超时**：单连接与全局在途请求上限（默认 64/1024），流式请求体物化默认 30 秒超时；令牌密钥只按首个冒号切分，兼容含冒号的 Base64 与随机串

### 通信稳定性
- **WebSocket 收发加固**：分片消息聚合到 `EndOfMessage` 再解析，命令、事件与心跳共用发送闸门串行发送，单条消息超过 16M 断开
- **WS 通道断线**：存活判断改用会话 `Active`，对端关闭后新建会话；`DoPull` 收到 null 立即退出，不再空转占 CPU；回 Pong 使用捕获的会话，避免串写新连接
- **SSE 重连**：每次连接使用独立取消源，旧连接收尾不再误杀刚建立的新连接
- **流式调用隔离**：只接收本次请求序号的帧（序号为 0 保持旧行为），同一连接上的并发流不再互相串数据
- **帧解码校验**：动作名长度前缀按上限预留缓冲，数据长度越界与截断帧按无效帧返回，畸形帧不再打断接收循环
- **并发安全**：请求上下文改按异步流程（`AsyncLocal`）存放，客户端请求头默认并发字典，重复命令号只由抢到登记权的一方清理等待回调
- **参数解析**：HTTP 参数解析只对表单编码体解码，不再改写 JSON 中的 `a+b`、`%41`；绝对形式请求的 Query 前导问号一并处理

### 客户端与自动更新
- **平台默认语言**：登录与心跳响应新增 `DefaultLanguage`，客户端按「本地锁定 > 平台默认 > 系统语言」应用并写入核心配置，`DefaultDeviceService` 在登录与心跳中下发服务端默认语言
- **登录时间校准**：错误信封新增 `serverTime`，登录失败时读取并校准本地时间差后重试，调用异常保留原始响应信封
- **AOT 元数据**：新增 `AotRoots`，以 `DynamicDependency` 保留登录、心跳、命令、事件与升级等内置模型的公开成员，修复 NativeAOT 下登录成功但名称为空的裁剪问题
- **升级下载**：改用 Core `HttpDownloadOptions` 统一分段超时与重试，`DownloadTimeoutSeconds` 与 `DownloadFileAsync` 以 `Obsolete` 兼容壳保留，同大版本二进制兼容
- **升级去重**：按版本与文件哈希去重并上报成功失败结果；强制升级回滚后不再记去重标识，允许服务端重新下发

### 设备历史与本地化
- **英文规范键**：新增 `DeviceActions` 常量，登录、注销、鉴权、注册、命令与事件统一为语言无关英文键，新增 `DeviceOnline` 表示离线后重新上线；备注固定英文与 `yyyy-MM-dd HH:mm:ss`，不随服务器区域设置漂移
- **词表门禁**：补齐默认语言等词条并同步 31 种语言，门禁改为提取带前缀日志的正文参数，不再把名字前缀当词条

### 框架与依赖
- **net11.0**：包与多 TFM 测试工程新增 net11.0，CI 测试矩阵、AOT 分析与包资产校验同步支持
- **依赖升级（正式版）**：两个待发布包只引用正式版上游，且均为最新：NewLife.Core 12.1.2026.1201、NewLife.XCode 12.4.2026.1201
- **样例与测试依赖**：非打包工程同步到最新可用版本：NewLife.Stardust/Stardust.Extensions 3.10.2026.1126-beta0758、NewLife.Redis 7.0.2026.1122-beta1520、NewLife.Cube.Core 6.16.2026.1128-beta0715、NewLife.MQTT 4.0.2026.1122-beta1517、NewLife.IoT 3.2.2026.1024、NewLife.UnitTest 1.2.2026.1201
- **源生成器修复**：未命中时返回空数组，避免 `default(ImmutableArray)` 被枚举导致整次编译零产物

### CI 与测试
- **NuGet Trusted Publishing**：发布流程迁移到 Trusted Publishing；GitHub Actions 升级到最新主版本，消除 Node.js 20 弃用告警
- **跨平台冒烟**：龙芯测试容器安装 ICU 并将输出落盘；移动端冒烟固定 iOS workload，架构测试跳过缺少 SQLite 驱动的 RPC 用例
- **回归测试**：补充设备身份校验、密钥重置、令牌吊销、可信代理、默认语言、时间校准、WebSocket 分片与断线重连、升级去重等用例

### 行为变更与兼容性
- **安全默认值收紧**：令牌来源、可信代理、诊断端点、密钥重置与设备身份校验默认更严格，依赖旧行为的宿主需显式开启对应开关
- **设备历史键变更**：持久化的历史动作由中文组合标签改为英文规范键（如 `LoginValidation` → `IdentityMismatch`、`SendCommand` → `CommandSent`），按旧标签查询历史的下游需同步映射或做一次性归一
- **无公共 API 破坏**：升级下载旧入口保留为 `Obsolete` 兼容壳，同大版本内保持二进制兼容

---

## v4.0.2026.1024 (2026-10-24)

> 本次为对齐 NewLife.Core v12 网络层重构的大版本升级，包含端口模型、协议入口与运行时消息键的破坏性变更，升级前请阅读下方「破坏性变更」。

### NativeAOT 与源生成器
- **NativeAOT 支持**：net8.0+ 常驻 AOT 兼容分析，库自身告警清零；新增动作静态表与流式泵，AOT 下零反射调用
- **内置源生成器**：新增 NewLife.Remoting.SourceGenerator，扫描 `Register<T>()` 调用点生成强类型委托、流式泵与签名类型保留，随主包 analyzers 分发，未命中自动回退反射
- **单方法注册**：源生成器支持 `Register(controller, "Method")` 实例入口，并保留按名查找所需的可反射元数据
- **AOT 冒烟矩阵**：新增 AotSmoke、AotSmoke.Web、AotSmoke.XCode 三个冒烟工程，覆盖核心链路、最小 API 宿主与 XCode 设备链路

### NewLife.Core v12 适配
- **消息泵与 HttpServer**：SRMP 封包改由 Core 消息泵编解码器承载，HTTP 入口改用 Core HttpServer，SRMP 与 HTTP 端口拆分，`HttpPort` 默认关闭
- **UDP 请求响应匹配**：改用 Core 内置 ResponseMatcher，删除自建配对表
- **移除 SRMP-over-WS**：删除自研 HTTP/WS 帧栈，`ws://` 地址明确抛 `NotSupportedException`，WebSocket 握手返回 501

### 安全增强
- **令牌吊销**：`TokenService.RevokeToken` 支持令牌黑名单，设备注销自动吊销当前访问令牌；访问令牌与刷新令牌分离，旧令牌平滑兼容
- **可信代理**：`GetUserHost` 支持单一 IP 折叠，并按 `TrustedProxies` 解析 `X-Forwarded-For`，防止客户端伪造来源地址

### 最小 API 端点
- **MapRemoting**：Extensions 新增最小 API 端点宿主，登录、注销、心跳、升级、WebSocket、SSE 通知、命令回执与事件上报端点与 MVC 控制器镜像实现同一协议
- **AddRemotingCore**：拆出不含 MVC 配置的注册入口，供 NativeAOT 宿主使用

### 多语言本地化
- **31 种语言**：核心库与扩展库词表扩展至 31 种语言，语言集合与 NewLife.Core 对齐；词表门禁强制逐条覆盖，仅 `MD5` 等专有名词保留原文
- **请求语言协商**：支持按 `Accept-Language` 选择请求语言，宿主启用 `RequestLocalization` 时优先让位宿主
- **元数据与门禁**：程序集标题与描述英文化并纳入词表；词表门禁拦截未翻译的句子级词条

### 测试与质量
- **测试覆盖**：补充 AOT、最小 API、令牌吊销、可信代理、请求语言与本地化回归测试，测试端口改为跨进程独占分片
- **CI 矩阵**：新增 Android/iOS 移动端与 riscv64/s390x 指令集冒烟，重写多 RID 测试矩阵并纳入龙芯 LA64 观察期
- **示例修复**：Samples 夹具预热服务端并按时间预算重试登录，修复 IoTZero 预置产品与实体缓存的竞争

### 依赖更新
- **NewLife 组件**：升级 NewLife.Core 至 12.0.2026.1024，XCode、Redis、IoT、MQTT、Stardust 至最新 beta

### 破坏性变更
- **`WsClient` 删除**：`ws://` 承载 SRMP 的能力取消；SRMP 请改用 `ApiClient` 的 `tcp://`/`udp://`，HTTP 调用请改用 `ApiHttpClient` 的 `http(s)://`
- **自研 HTTP/WS 帧栈删除**：`Http.HttpCodec`、`WebSocketClientCodec`、`WebSocketServerCodec` 移除，HTTP 入口改由 NewLife.Core `HttpServer` 承载；自定义帧协议请实现 `IMessageCodec`
- **`HttpMessage` 帧层方法删除**：`TryParse`/`WriteHeader`/`Read`/`ToPacket` 等移除，该类仅保留动作分发所需的头部与负载
- **同端口三协议取消**：`ApiServer` 主端口只跑 SRMP，HTTP 需显式设置 `HttpPort`（默认关闭）；原单端口同时承载 RPC/HTTP/WS 的部署需改为双端口
- **`IApiHost.GetMessageCodec()` 返回类型变更**：由 `IPipelineHandler` 改为 `IMessageCodec`，重载该方法的子类需同步调整（返回 `SrmpCodec` 即保持原协议）
- **`RemotingServiceResolver` 不再解析 ws/wss**：配置中的 `ws://`/`wss://` 地址会抛 `NotSupportedException`，请改为 `tcp://`/`udp://` 或 `http(s)://`
- **目标框架由 10 个收敛为 7 个**：不再直接提供 net5.0/net7.0/net9.0 资产（net5.0→netstandard2.1、net7.0→net6.0、net9.0→net8.0），NuGet 自动回退，消费方无需改框架
- **运行时消息改为英文原文**：异常与日志文案以英文原文作为词表键；按中文文案做字符串匹配的调用方需改用 `ApiCode` 或错误码判断

### Bug 修复
- **[fix]** 修复简单类型返回值未按目标类型解码导致调用失败
- **[fix]** 修复请求取消时底层空响应被误判为“服务端返回空”，改为抛出超时异常
- **[fix]** 修复带前缀日志包装器导致本地化失效
- **[fix]** 修正令牌密钥格式提示中的词内空格

---

## v3.9.2026.0901 (2026-09-01)

### 客户端健壮性
- **登录失败自动重试**：`ClientBase.Login` 登录失败后自动启动重试定时器，配合滚动登录超时设计，避免服务端冷启动时首次登录失败后不再重试（调用方显式取消时不启动）

### 示例修复
- **ZeroServer/IoTZero**：客户端测试改用 `Open()` 规范用法，登录失败自动重试；ZeroServer 响应总线端到端自测（SelfTest）恢复正常执行

### 依赖更新
- **NewLife 组件**：同步升级 NewLife.Core 至 11.19.2026.901，保持最新兼容

### 构建与质量
- **编译警告清理**：消除 `ApiNetServer` 可空性警告（CS8604）与主构造函数双重捕获警告（CS9107）；示例过时 API `TrimEnd` 替换为 `TrimSuffix`

---

## v3.9.2026.0802 (2026-08-02)

### 性能优化
- **服务端全链路异步化**：服务端请求处理全链路异步化，消除线程阻塞，提升高并发场景吞吐能力
- **处理器路由反射消除**：新增 `IAsyncApiHandler` 标记接口，消除处理器路由反射，降低调用开销
- **热路径性能优化**：优化热路径反射与模型绑定性能，移除接口实现类型静态缓存改为动态解析

### 新功能
- **TraceId 调用链追踪**：响应消息自动注入 TraceId，支持跨服务调用链追踪
- **登录时间字段**：节点在线与设备在线表新增登录时间字段，便于在线状态审计

### WebSocket 增强
- **心跳判死优化**：优化 WebSocket 心跳判死机制与会话管理，提升连接稳定性
- **断开日志降级**：WebSocket 正常断开异常从 Error 降为 Debug，减少误报警日志

### 设备服务与在线管理
- **在线记录优化**：在线记录长连接字段重命名与结算机制优化，统一长连接通知处理流程
- **登录持久化统一**：重构设备登录与在线持久化流程，统一在 Login 方法执行，兼容不同 SessionID 字段命名
- **控制器基类重构**：重构控制器基类依赖注入与构造逻辑，优化设备上下文 Online 获取方式

### 客户端与健壮性
- **客户端缺陷修复**：修复客户端与通道代码缺陷，优化连接池与异步调用，增强健壮性
- **Upgrade 健壮性**：增强自动更新 `Upgrade.Run` 健壮性与路径处理
- **Headers 注入优化**：优化 Headers 注入逻辑，避免数组/列表类型参数转换为字典导致数据丢失

### 测试与质量
- **测试扩展**：补充 CancellationToken 与设备控制器 HTTP 端点测试，同步测试计数至 631；统一测试用例端口复用配置；升级 ObjectPool 与 NewLife.* 依赖包版本

---

## v3.8.2026.0706 (2026-07-06)

### RPC 流式调用增强
- **Server-Streaming 流式调用**：支持服务端流式响应调用（F1-F4 RPC 重构），显著提升大规模数据推送场景效率
- **元数据透传**：支持 RPC 调用上下文元数据传递，增强链路追踪与自定义上下文能力

### 指令下发架构升级
- **响应总线与同步等待**：重构指令下发架构，支持响应总线机制与同步等待返回结果，提升指令下发可靠性
- **命令响应总线重构**：合并能力至 SessionManager，简化集群路由与节点转发逻辑
- **命令模型精简**：移除命令持久化与重试相关实现，精简命令模型，降低复杂度
- **批量下发反馈优化**：完善物模型服务响应，提升批量命令下发反馈准确性

### 推送通道增强
- **SSE 通道自动降级**：支持 SSE（Server-Sent Events）通道自动降级推送，完善浏览器端推送兼容性
- **WebSocket 积压命令推送**：WebSocket 连接建立后自动推送积压命令，增强离线消息投递能力
- **WebSocket 埋点优化**：分离 HTTP 头与链路追踪，优化监控埋点

### 自动更新机制增强
- **冒烟测试与回滚**：增强自动更新机制，支持升级后冒烟测试、自动回滚与兼容性校验
- **Linux 兼容性**：优化 Linux 下升级后文件权限设置流程
- **升级诊断增强**：增强升级进程拉起失败诊断信息与系统兼容性

### Bug 修复
- **[fix]** 修复设备控制器异常处理逻辑，优化客户端运行健壮性

---

## v3.7.2026.0601 (2026-06-01)

### 优化改进
- **参数默认值处理**：优化 `ApiHandler` 参数默认值处理逻辑，提升边界场景下调用稳定性
- **字符串处理优化**：改进字符串处理实现并更新相关依赖，减少不必要开销

### Bug 修复
- **[fix]** 修复响应消息重复解码导致的处理异常
- **[fix]** 修复缓冲区脏读问题，提升高并发通信正确性

### 依赖更新
- **NewLife 组件**：同步升级核心依赖版本，增强整体兼容性

---

## v3.7.2026.0501 (2026-05-01)

### 测试与质量
- **集成测试重构**：将集成测试重构为9个有序独立步骤方法，提升测试可读性与隔离性
- **测试目录规范**：调整单元测试类的目录结构，优化测试项目组织

### 依赖更新
- 升级 NewLife.* 相关组件到最新版本

---

## v3.7.2026.0402 (2026-04-02)

### 新功能
- **多协议服务解析器**：新增 RemotingServiceResolver，支持多协议服务发现与解析

### 优化改进
- 优化 WebSocket 消息收发的内存管理与异常处理，提升稳定性

### 测试与质量
- 新增 NewLife.Remoting 全面集成测试用例，扩展测试覆盖至 409 项
- 增强并发与压力测试场景健壮性
- 完善 csproj 元数据及描述信息

### 依赖更新
- 升级 NewLife.* 相关组件到最新版本

---

## v3.7.2026.0302 (2026-03-02)

### 新功能
- 新增 RPC 性能基准测试项目（Benchmark），使用 BenchmarkDotNet，覆盖6种 API 场景和4种并发级别

### Bug修复
- 修复 DefaultMessage 被对象池回收后多线程访问导致的冲突问题，暂时禁用连接复用
- 重新启用连接复用，新增 EnsureOwnedPayload 方法确保消息 Payload 独立持有内存，防止多线程冲突

### 优化改进
- 优化服务端 RPC 处理性能：预编译委托替代反射，减少对象分配
- 优化编码器日志，避免热路径 params 数组分配
- 优化 ApiServer 内存管理，完善 Process 内存释放逻辑，避免提前释放缓冲区
- 优化 ApiClient/WsClient 超时与取消令牌联合机制，统一资源释放逻辑
- ApiServer 默认控制器注册调整，避免重复注册
- 依赖注入测试 DIService 改为单例，增强测试用例隔离

### 安全改进
- 数据库异常信息脱敏，防止 SQL 泄漏

### 文档改进
- 新增 RPC 内存管理设计文档
- 新增 RPC 性能测试报告（6场景×4并发级别基准数据与优化建议）

### 依赖更新
- 升级 NewLife.* 相关组件到最新版本

---

## v3.7.2026.0201 (2026-02-01)

### 新功能
- ApiServer 支持动态端口分配
- 新增 ApiServer/Client 全量单元测试

### Bug修复
- 修正动态注册下发证书时，错误把密钥赋值给 Code 的问题
- 修正通过 Http 请求 ApiServer 时，服务端按 json 返回，不要走 IAccessor 的问题

### 优化改进
- 优化 OAuth 异常处理，细化 HTTP 状态码返回
- 优化 HttpMessage 请求行与头部解析，增强兼容性
- 单元测试端口改为动态分配，提升 CI 稳定性
- 优化 test.yml 构建与测试流程

### 文档改进
- 增强接口文档与注释
- 完善设备服务注释文档
- 补充命令客户端单元测试

### 依赖更新
- 升级 NewLife.* 相关组件到最新版本

---

## v3.7.2026.0102 (2026-01-02)

### 新功能
- ApiServer 支持异步方法
- ClientBase 客户端支持事件总线
- 支持 EventHub 分发 WebSocket 事件
- 增加阿里云 OpenAPI 客户端
- ICacheProvider 支持创建默认事件总线

### 优化改进
- 优化 SessionManager/WsCommandSession，完善代码注释
- WsCommandSession 支持事件广播与 IEventDispatcher
- 重构 WebSocket 通信，统一消息处理与收发
- 引入 IEventDispatcher 架构来分发消息
- 引入 ITraceMessage，从接收消息中解码 TraceId
- 优先使用 IJsonHost 序列化
- 支持配置 SaltPasswordProvider 的算法和盐值时间
- 加大接收缓冲区
- 等待大循环等长耗时（>500ms）任务，采用 LongRunning 创建，避免占用线程池

### Bug修复
- 禁止异常 CommandModel 进入命令处理流程
- 释放 WebSocket，使用安全销毁，因为 WebSocket 关闭时经常会抛出异常
- 修正对管道处理器的使用
- 修正在线记录更新返回 0 时的处理逻辑

---

## v3.6.2025.1112 (2025-11-12)

### 新功能
- 支持 .NET 10

### Bug修复
- 修正使用缓存时，必须增加 Name 前缀，解决了星尘平台中 Node 和 App 相互冲突的问题

---

## v3.2.2024.1202 (2024-12-02)

### Bug修复
- 修正 RPC 传输超大报文（>64k）时解码失败的问题
- 修正 IPacket.ReadBytes 导致链表式数据读取错误
- 修正单元测试 BigMessage 大报文响应时出现混乱的问题

### 优化改进
- 响应结果可能是 IOwnerPacket，需要释放资源，把缓冲区还给池
- 优化登录状态，注销后进入 Ready，允许重新登录，修正 StarAgent 切换服务器时无法自动重新登录的问题
