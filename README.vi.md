# NewLife.Remoting — Khung Remoting thống nhất (RPC + HTTP + WebSocket + SRMP)

![GitHub License](https://img.shields.io/github/license/NewLifeX/NewLife.Remoting?logo=github)
![NuGet Downloads](https://img.shields.io/nuget/dt/NewLife.Remoting?logo=nuget)
![NuGet](https://img.shields.io/nuget/v/NewLife.Remoting?logo=nuget)
![NuGet prerelease](https://img.shields.io/nuget/vpre/NewLife.Remoting?label=dev%20nuget&logo=nuget)
![NuGet Downloads (Extensions)](https://img.shields.io/nuget/dt/NewLife.Remoting.Extensions?logo=nuget)
![NuGet (Extensions)](https://img.shields.io/nuget/v/NewLife.Remoting.Extensions?logo=nuget)
![NuGet prerelease (Extensions)](https://img.shields.io/nuget/vpre/NewLife.Remoting.Extensions?label=dev%20nuget&logo=nuget)
[![NativeAOT](https://github.com/NewLifeX/NewLife.Remoting/actions/workflows/aot.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.Remoting/actions/workflows/aot.yml)
[![test](https://github.com/NewLifeX/NewLife.Remoting/actions/workflows/test.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.Remoting/actions/workflows/test.yml)
<!-- metrics:start -->
[![AOT smoke](https://img.shields.io/badge/AOT%20smoke-23%2F23-brightgreen?logo=dotnet)](Doc/AOT兼容性分析.md)
[![TFM](https://img.shields.io/badge/TFM-8%20%28net45%20%E2%86%92%20net11.0%29-512BD4?logo=dotnet)](https://www.nuget.org/packages/NewLife.Remoting)
[![locales](https://img.shields.io/badge/locales-31-2ea44f?logo=dotnet)](Doc/多语言本地化接入.md)
<!-- metrics:end -->
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS%20%7C%20Android%20%7C%20iOS-blue)
![arch](https://img.shields.io/badge/arch-x64%20%7C%20arm64%20%7C%20loongarch64%20%7C%20riscv64%20%7C%20s390x-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/NewLife.Remoting?logo=github)](https://github.com/NewLifeX/NewLife.Remoting/graphs/contributors)

<!-- lang:start -->
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

NewLife.Remoting là hạ tầng remoting thống nhất của hệ sinh thái NewLife, được phát hành dưới dạng hai gói NuGet:

| Gói | Vai trò | Phạm vi |
|:---|:-----|:------|
| **NewLife.Remoting** | Thư viện giao tiếp lõi | Client/máy chủ RPC, codec giao thức, quản lý kết nối, gọi streaming, lớp cơ sở client, pipeline điều phối lệnh, tự động cập nhật |
| **NewLife.Remoting.Extensions** | Thư viện mở rộng | Lớp cơ sở controller máy chủ, host minimal API, dịch vụ quản lý thiết bị, xác thực token, bus phản hồi lệnh |

Mã nguồn: https://github.com/NewLifeX/NewLife.Remoting  
> NuGet: `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ Bản dịch này có thể chậm cập nhật hơn bản gốc; bản có thẩm quyền là [README tiếng Anh](README.md).

## Mục lục tài liệu

| Tài liệu | Mô tả |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | Yêu cầu: tầm nhìn, mục tiêu cốt lõi, yêu cầu chức năng (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | Kiến trúc: phân tầng, thiết kế mô-đun lõi, quản lý bộ nhớ, chiến lược kiểm thử, quyết định thiết kế |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | Kiến trúc nghiệp vụ máy chủ: tầng dịch vụ, luồng chính (đăng nhập/đăng ký/đăng xuất/nhịp tim/nâng cấp/tải sự kiện/đẩy lệnh), vòng đời phiên trực tuyến, triển khai cụm |
| [Doc/功能清单.md](Doc/功能清单.md) | Theo dõi tính năng: trạng thái, hạng mục đang làm và backlog (TODO phát hành / mục chờ sửa) |
| [Doc/竞品分析.md](Doc/竞品分析.md) | Phân tích đối thủ: so sánh khung RPC + ma trận đẩy lệnh cho IoT |
| [Doc/SRMP.MD](Doc/SRMP.MD) | Đặc tả giao thức SRMP |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | Quản lý bộ nhớ zero-copy |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | Thiết kế tự động cập nhật từ đầu đến cuối |
| [Doc/重试策略.md](Doc/重试策略.md) | Chính sách thử lại: `IRetryPolicy` và mẫu backoff lũy thừa |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | Phạm vi hỗ trợ NativeAOT, <!--aot-scenarios:start-->23<!--aot-scenarios:end--> kịch bản đã xác minh (smoke <!--aot-smoke:start-->23/23<!--aot-smoke:end-->), hướng dẫn cho downstream và các giới hạn đã biết |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | Thông điệp lúc chạy bằng tiếng Anh, bảng `Locales/*.yml` và hướng dẫn tích hợp `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | Quy tắc sắp xếp, script sinh và cổng CI cho 11 ngôn ngữ README |

---

## Điểm nổi bật

| Khả năng | Mô tả |
|:---------|------|
| **Lõi RPC** | Giao thức SRMP, codec JSON/nhị phân, pipeline yêu cầu, client/máy chủ, quản lý kết nối cụm, lan truyền siêu dữ liệu, chính sách thử lại, máy chủ bất đồng bộ hoàn toàn, tracing chuỗi gọi bằng TraceId |
| **STRM streaming** | Streaming từ máy chủ: `IAsyncEnumerable<T>` được đẩy từng mục qua SRMP và SSE |
| **CLNT nền tảng client** | Đăng nhập/nhịp tim/nâng cấp/lệnh/sự kiện gói trong một chỗ, tự động chuyển kênh WS/SSE |
| **UPGD tự động cập nhật** | Phát hiện → tải xuống → xác minh → giải nén → ghi đè → khởi động lại |
| **SRV nền tảng máy chủ** | ApiController/BaseController/BaseDeviceController, TokenService, IDeviceService; cùng một giao thức endpoint có cả host MVC và host minimal API (hai bản triển khai song ánh, được kiểm thử khóa lại) |
| **CMD đẩy lệnh** | SessionManager + phát sóng qua event bus + kênh WS/SSE/Ping |
| **L10N bản địa hóa** | Thông điệp lúc chạy dùng văn bản tiếng Anh làm nguồn; `Locales/*.yml` cung cấp sẵn 31 ngôn ngữ tích hợp (gồm tiếng Trung giản thể và phồn thể), mục thiếu sẽ quay về tiếng Anh; không dùng ResourceManager hay satellite assembly |
| **Hỗ trợ AOT** | Phân tích AOT luôn bật từ net8.0+ (0 cảnh báo ở thư viện lõi và Extensions) + source generator nội bộ (bảng điều phối action, stream pump, bảo toàn kiểu chữ ký); NativeAOT đã xác minh cho <!--aot-scenarios:start-->23<!--aot-scenarios:end--> kịch bản lõi, 11 kịch bản host minimal API và 6 kịch bản dịch vụ thiết bị XCode (xem tài liệu AOT §8) |

## Bắt đầu nhanh

**Năm dòng cho máy chủ, năm dòng cho client là RPC đã chạy:**

```csharp
// === Server ===
var server = new ApiServer(12345);
server.Register<MyController>();
server.Start();

public class MyController : ApiController
{
    public String Ping(String name) => $"Hello {name}, {DateTime.Now:HH:mm:ss}";
    // Streaming: trả về IAsyncEnumerable<T> sẽ đẩy từng mục một
    public async IAsyncEnumerable<String> StreamLogs(Int32 count)
    {
        for (var i = 0; i < count; i++)
        {
            await Task.Delay(100);
            yield return $"Log #{i}: {DateTime.Now:HH:mm:ss}";
        }
    }
}

// === Client ===
var client = new ApiClient("tcp://127.0.0.1:12345");
client.Open();

// Gọi thông thường
var rs = await client.InvokeAsync<String>("My/Ping", new { name = "dev" });

// Gọi streaming — nhận từng mục máy chủ đẩy về
await foreach (var log in client.InvokeStreamAsync<String>("My/StreamLogs", new { count = 10 }))
    Console.WriteLine(log);

// Lan truyền siêu dữ liệu (TraceId được chèn tự động)
client.Headers["TenantId"] = "tenant-01";
```

## Hiệu năng

| Chỉ số | Thông thường | Đỉnh trong phòng thí nghiệm |
|:----|:------:|:--------:|
| Kết nối TCP dài hạn | 10.000 | 4.000.000 |
| Thông lượng RPC | 100.000 TPS | 455.000 msg/s |
| Độ trễ mỗi lệnh RPC | ~41 μs | — |
| Framework hỗ trợ | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (đồng bộ với NewLife.Core v12; NativeAOT trên net8.0+) |

## Nâng cấp lên v4

v4 đồng bộ với NewLife.Core v12 và thay đổi cách phân tầng mạng. Trước khi nâng cấp:

- **Hai cổng**: cổng chính chỉ phục vụ SRMP; phải đặt `HttpPort` rõ ràng để bật HTTP (mặc định tắt).
- **Không còn SRMP qua WebSocket**: địa chỉ `ws://`/`wss://` giờ ném `NotSupportedException`; dùng `tcp://`/`udp://` cho SRMP và `http(s)://` cho các cuộc gọi HTTP.
- **Loại bỏ các kiểu codec**: `WsClient`, `HttpCodec`, `WebSocketClientCodec`, `WebSocketServerCodec` và các phương thức khung của `HttpMessage` không còn; HTTP do `HttpServer` của Core đảm nhận, khung tùy biến nên triển khai `IMessageCodec`.
- **Khóa thông điệp tiếng Anh**: thông điệp lúc chạy dùng văn bản tiếng Anh làm khóa ngôn ngữ; hãy so khớp `ApiCode` hoặc mã lỗi thay vì văn bản đã bản địa hóa.
- **Framework mục tiêu**: không còn phát hành asset net5.0/net7.0/net9.0; NuGet tự động lùi về framework gần nhất được hỗ trợ.

Xem danh sách đầy đủ tại [ChangeLog.md](ChangeLog.md).

---

## Làm việc cùng các thành phần NewLife khác

| Thành phần | Giá trị |
| ---- | -------- |
| NewLife.Core | Ghi log, cấu hình, tuần tự hóa, bản địa hóa, object pool, TimerX, tracing hiệu năng |
| NewLife.Net | Ngăn xếp mạng hiệu năng cao, WebSocket/codec, tái sử dụng cổng |
| NewLife.Redis | Cache phân tán / hàng đợi thông điệp cho phiên dùng chung hoặc phân tán push |
| Stardust | Đăng ký nút, trung tâm cấu hình, APM, trung tâm phát hành; có thể host các nút ApiServer |
| AntJob | Lập lịch tác vụ và tính toán phân tán qua ClientBase |
| NewLife.MQTT / Modbus / IoT | Thu thập giao thức thiết bị và báo cáo lên qua Remoting |

## Đóng góp và phản hồi

Hoan nghênh đóng góp: báo lỗi, PR về hiệu năng, codec giao thức mới, mẫu controller, tài liệu và bản dịch mới.
Khi mở issue, vui lòng nêu: môi trường chạy, framework mục tiêu, bản tái hiện tối thiểu và trích đoạn log.

---

## Bản đồ hệ sinh thái

Hệ sinh thái NewLife được phân lớp theo phụ thuộc, mỗi dự án có phiên bản riêng và phát hành độc lập. Bản đồ dưới đây được dùng nguyên văn trong mọi kho NewLife; mỗi dự án liên kết tới kho mã nguồn và gói NuGet tương ứng.

| Dự án | Chức năng | Lượt tải |
| --- | --- | --- |
| **Nền tảng cơ sở** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Thư viện lõi nền tảng của hệ sinh thái NewLife: cung cấp thống nhất các tính năng ghi log, cấu hình, cache, mạng, tuần tự hóa, lập lịch định kỳ và theo vết APM, cân bằng giữa hiệu năng cao và cấp phát thấp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dữ liệu .NET hiệu năng cao: dùng cache nhiều tầng, tự động chia bảng và chia cơ sở dữ liệu, truy vấn kiểu mạnh để hỗ trợ bảng đơn quy mô hàng chục tỷ dòng, tương thích hàng chục loại cơ sở dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Thư viện truyền thông mạng .NET hiệu năng cao, hỗ trợ giao thức TCP/UDP và SRMP, đo thực tế trên một máy đạt 1,77 triệu pps và 4 triệu kết nối dài hạn. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Khung truyền thông từ xa thống nhất cho .NET: dùng SRMP, HTTP và WebSocket để truyền tải RPC, đẩy dữ liệu dạng luồng, gửi lệnh xuống thiết bị và tự động cập nhật. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Khung dịch vụ đa nền tảng cho ứng dụng .NET chạy lâu dài: cài chương trình thành dịch vụ hệ thống, cung cấp thống nhất khởi động/dừng, giám sát, khởi động lại và tự phục hồi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Bộ mẫu dotnet new cho các dự án NewLife: gồm trang quản trị, WebApi, tầng dữ liệu, tác vụ nền, dịch vụ hệ thống và dịch vụ mạng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Lưu trữ dữ liệu & nhắn tin** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis .NET hiệu năng cao: độ trễ cỡ micro giây, tích hợp sẵn connection pool và hàng đợi thông điệp, tương thích với Redis trên Alibaba Cloud, Tencent Cloud và Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ .NET thuần managed: hỗ trợ truy cập qua cả hai giao thức Remoting và gRPC, không phụ thuộc bên thứ ba, tương thích với Apache RocketMQ và nhiều dịch vụ hàng đợi thông điệp trên đám mây. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Triển khai giao thức MQTT không phụ thuộc bên thứ ba: cùng một gói cung cấp client và Broker, hỗ trợ từ phiên bản 3.1 đến 5.0, tích hợp sẵn cụm máy chủ, cầu nối và bộ máy luật. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Cơ sở dữ liệu lai thuần C#: chạy ở cả chế độ nhúng và qua mạng, một bộ máy hợp nhất cơ sở dữ liệu quan hệ, chuỗi thời gian, hàng đợi thông điệp và lưu trữ khóa-giá trị; chỉ cần sao chép thư mục là có thể sao lưu và di chuyển. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Trình điều khiển MySQL ADO.NET thuần C#, không phụ thuộc bên thứ ba: tăng thông lượng bằng ghi hàng loạt theo pipeline và xử lý bất đồng bộ xuyên suốt, hỗ trợ XCode và EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Trình điều khiển TDengine ADO.NET thuần C#: tự động chọn REST, WebSocket hoặc RPC gốc theo địa chỉ; hai cách đầu không cần thư viện động trên máy. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Trình điều khiển ADO.NET thuần C#, không phụ thuộc bên thứ ba: một gói tương thích cả PrestoDB và Trino, ưu tiên tích hợp XCode và hỗ trợ EF Core/EF6 ở chế độ chỉ đọc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & phân tán** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Hạ tầng phát triển nhanh trang quản trị cho .NET: chỉ cần định nghĩa thực thể là có trang quản trị kèm phân quyền người dùng và API chuẩn; tích hợp sẵn SSO, máy chủ OAuth và khả năng multi-tenant. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Skin giao diện Vue 3 + Element Plus cho Cube: sau khi định nghĩa controller và siêu dữ liệu trường ở backend là có trang CRUD sử dụng được, hỗ trợ ghi đè cục bộ và lắp ghép micro-frontend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Skin giao diện React 19 + Ant Design 6 cho Cube: sinh danh sách và biểu mẫu theo siêu dữ liệu trường ở backend; kết hợp với NewLife.Cube, chỉ cần thêm gói là có ngay trang quản trị hoàn chỉnh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Gom đăng ký và khám phá dịch vụ, cấu hình, giám sát, phát hành và gateway của ứng dụng phân tán vào một nền tảng; ứng dụng chỉ cần thêm hai dòng mã, mỗi nút chỉ cần cài một agent là có thể kết nối vào. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Nền tảng lập lịch tác vụ phân tán và tính toán dữ liệu thời gian thực thuần .NET: chia tác vụ lớn thành các phân mảnh song song, tự động thử lại khi thất bại; phía nghiệp vụ chỉ cần viết một Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, giao diện & thị giác** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Thư viện AI mã nguồn mở cho .NET: dùng giao diện IChatClient thống nhất để kết nối 47 nhà cung cấp dịch vụ mô hình, cung cấp tính năng gọi hàm, MCP, đa phương thức và đa tác nhân. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Hệ thống hội thoại Web tiêu chuẩn mã nguồn mở và AI gateway dựa trên NewLife.AI: cung cấp hội thoại đa mô hình, kỹ năng và quản lý mức sử dụng; có thể triển khai độc lập hoặc nhúng vào ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Thư viện nền tảng hình ảnh .NET thuần managed: không cần thành phần đồ họa hệ thống vẫn mã hóa/giải mã đa định dạng, xử lý điểm ảnh và kết xuất 2D; hỗ trợ NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Khung giao diện đa nền tảng cho HMI công nghiệp, bảng giám sát và văn phòng trên nền công nghệ nội địa: cung cấp cây giao diện, bố cục, kiểu dáng và định tuyến đầu vào thuần managed; ưu tiên cầu nối native, tự vẽ làm phương án dự phòng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Thư viện hiểu thị giác cho .NET: biến điểm ảnh thành kết quả văn bản, mã vạch, đối tượng và khuôn mặt có thể tìm kiếm, phục vụ ra quyết định; có thể thay thế bộ máy nhận dạng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Thư viện học máy cho dữ liệu dạng bảng và dữ liệu luồng trên .NET: biến bảng nghiệp vụ thành mô hình có thể triển khai qua bốn bước lấy dữ liệu, huấn luyện, lưu và dự đoán; tái sử dụng kết quả huấn luyện bên ngoài qua ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Công nghiệp & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Thư viện chuẩn IoT: định nghĩa giao diện trình điều khiển, mô hình thiết bị (thing model) và khế ước truyền tải thống nhất, tách nền tảng IoT khỏi trình điều khiển phần cứng, đồng thời cung cấp các trình điều khiển phổ biến cho cổng nối tiếp, TCP, HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Thư viện giao thức Modbus cho hiện trường công nghiệp: đầy đủ cả phía master và slave, bao gồm 19 mã chức năng và truyền tải TCP/UDP/RTU/ASCII, hỗ trợ gom các địa chỉ liên tiếp để thu thập hàng loạt. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Thư viện giao thức S7 của Siemens: truy cập thuần managed các dòng S7-200 đến S7-1500, hỗ trợ đọc/ghi vùng DB và vùng đầu vào/đầu ra, tích hợp sẵn trình mô phỏng PLC và có thể dùng làm trình điều khiển chuẩn IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Thư viện giao thức PLC Omron: dùng FINS/TCP, FINS/UDP và HostLink để bao quát các dòng dùng cổng mạng và cổng nối tiếp, đọc/ghi vùng nhớ và giám sát thiết bị mà không phụ thuộc bên thứ ba. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Thư viện truyền thông PLC Mitsubishi: dùng FxLinks qua cổng nối tiếp cùng khung Ethernet MC, SLMP để bao quát các dòng FX, Q, iQ-R; thuần managed và không phụ thuộc thư viện bản quyền thương mại. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Trình điều khiển truyền thông PLC Schneider: dựa trên Modbus TCP để phân tích các địa chỉ gốc như %MW, %M, %I, %QW; che giấu chi tiết giao thức bằng đọc/ghi theo nhãn và tự động chuyển đổi kiểu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Trình điều khiển giao thức OPC UA và OPC DA: hợp nhất hai loại máy chủ OPC thành giao diện đọc/ghi điểm IoT, trả kết quả kèm mã chất lượng và dấu thời gian, hướng tới điều khiển quá trình và thu thập dữ liệu sản xuất. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Ngăn xếp giao thức điều khiển tòa nhà BACnet/IP: triển khai thuần managed việc phát hiện thiết bị, đọc/ghi thuộc tính, đăng ký thay đổi COV và xử lý cảnh báo; có cả client và máy chủ, có thể dùng làm trình điều khiển cho nền tảng IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Ngăn xếp đầy đủ cho máy chủ mạng và máy chủ ứng dụng LoRaWAN: triển khai thuần C#, kết nối gateway Semtech và hoàn tất nhập mạng OTAA/ABP, lập lịch đường xuống Class A/C cùng lưu trữ dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Nền tảng IoT nhẹ và gateway biên: phía thiết bị (southbound) dùng trình điều khiển NewLife.IoT để thu thập dữ liệu, phía nền tảng (northbound) báo cáo và gửi lệnh điều khiển qua HTTP/MQTT; có thể dùng làm bộ khung khởi đầu cho nền tảng tùy chỉnh. | — |
| **Telematics xe cộ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Toàn bộ chuỗi định vị và giám sát phương tiện JT/T 808: bao gồm ba phiên bản giao thức 2011/2013/2019 và hơn 70 thân thông điệp, kèm gateway TCP, quản trị Web và dịch vụ tiêu thụ dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Giao thức kết nối nền tảng tiêu chuẩn ngành JT/T 809: cung cấp client và máy chủ cho các nền tảng giám sát vận tải cấp trên và cấp dưới, hỗ trợ mã hóa đường truyền, bao gồm thông điệp nghiệp vụ của ba phiên bản 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Giao thức video trên xe JT/T 1078: phân tích RTP và đóng gói lại thành FLV/fMP4, cung cấp kết nối TCP/UDP, phát trực tiếp qua HTTP/WebSocket và phát lại bản ghi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Thành phần miền** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Thư viện tài liệu văn phòng mã nguồn mở cho .NET: đọc/ghi thống nhất các định dạng như Excel, Word, PPT, PDF mà không phụ thuộc bên ngoài; cung cấp ảnh chụp cấu trúc và bản vá theo điểm neo cho AI biên tập. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Thư viện xử lý âm thanh đa nền tảng cho .NET: ưu tiên thuần managed trong mã hóa/giải mã, DSP, tiền xử lý giọng nói và đọc/ghi container; chuỗi tín hiệu có thể kết hợp tự do. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Thư viện video .NET hướng tới giám sát IoT và truyền phát đa phương tiện thời gian thực: dùng API cấp khung hình để tổ chức mã hóa/giải mã, container và đẩy luồng, bao quát các tình huống video như ONVIF, GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Dùng một bộ giao diện IMap để hợp nhất các dịch vụ địa lý như Baidu, AMap, Tencent và Tianditu; tích hợp sẵn chuyển đổi tọa độ và cơ chế circuit breaker cho nhiều Key, doanh nghiệp đổi nhà cung cấp mà không cần sửa mã. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Thư viện tra cứu vị trí IPv4 cho phía máy chủ: ngoại tuyến dùng tìm kiếm nhị phân bằng ánh xạ bộ nhớ để tránh nạp toàn bộ bảng, trực tuyến là tùy chọn kèm cache, tệp dữ liệu tự động cập nhật. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Thư viện ngày lễ Trung Quốc ngoại tuyến cho chấm công, xếp ca và tính phí: tích hợp sẵn lịch nghỉ lễ và làm bù các năm, có thể suy ra các năm tương lai, kèm âm lịch và 24 tiết khí. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Công cụ & sản phẩm** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Hộp công cụ ngoại tuyến đa nền tảng cho nhà phát triển và vận hành: tích hợp các khả năng thông dụng như sinh mã nguồn, gỡ lỗi mạng và thiết bị công nghiệp, mã hóa/giải mã, regex và xử lý văn bản. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Thư viện kiểm soát thứ tự thực thi kiểm thử xUnit: hỗ trợ chạy theo thứ tự mã nguồn hoặc chỉ định độ ưu tiên bằng thuộc tính TestOrder, giúp các ca kiểm thử có phụ thuộc thứ tự chạy đúng như mong đợi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host máy chủ proxy: một tiến trình đồng thời chạy chuyển tiếp cổng NAT, proxy HTTP thuận và ngược; có thể cài thành dịch vụ hệ thống, hỗ trợ cập nhật nóng cấu hình và NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Nền tảng Git tự lưu trữ sẵn sàng dùng ngay: hỗ trợ kho công khai, kho riêng tư và phân quyền hai cấp nhóm/cá nhân, tích hợp sẵn duyệt mã, xem Blame và kiểm toán thao tác. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Trình cài đặt .NET runtime khởi chạy được từ host phiên bản thấp: tự động chọn phiên bản LTS/STS theo hệ thống và cài đặt im lặng, bao quát Windows cũ và Linux. | — |

> Huy hiệu lấy gói NuGet chính của từng dự án; OPC hiển thị song song hai gói UA và DA, còn các gói theme, gói mở rộng và gói vệ tinh khác xem trên trang NuGet tương ứng. Các thành phần khác không có trong bảng (tiện ích Office, các trình điều khiển giao thức và skin, v.v.) xem tại [tổ chức NewLifeX](https://github.com/NewLifeX) và [newlifex.com](https://newlifex.com).

## Nhóm

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Thành lập năm 2002, nhóm NewLife đã dành hơn hai thập kỷ cho hệ sinh thái .NET, IoT và AI, dẫn dắt gần 100 dự án mã nguồn mở (bản đồ hệ sinh thái gồm 48 dự án trụ cột) và theo đuổi phương châm “học vấn không phân thứ bậc — tinh thông ắt được tôn trọng”.

Các dự án mã nguồn mở bao quát các ngành điện lực, logistics và chuyển phát nhanh, y tế và sức khỏe, điện tử ô tô, điều khiển công nghiệp, giáo dục, thương mại điện tử xuyên biên giới, quản trị doanh nghiệp, internet, dữ liệu lớn và công nghệ thông tin nội địa; nhóm cung cấp giải pháp tích hợp phần cứng và phần mềm cho các ngành này.

Các thành phần mã nguồn mở đã được tải <!--nuget-total:start-->6.97M<!--nuget-total:end--> lần từ NuGet (toàn hệ sinh thái, tính đến 2026-12).

Website: https://newlifex.com · Tổ chức mã nguồn mở: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Tài khoản WeChat chính thức: 智能大石头 (quét mã để theo dõi)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Giấy phép

MIT © NewLife. Hoan nghênh sử dụng thương mại và phát triển thứ cấp.
