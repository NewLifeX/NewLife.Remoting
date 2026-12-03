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

NewLife là một hệ sinh thái phân tầng gồm các dự án mã nguồn mở được đánh phiên bản độc lập. Bản đồ dưới đây được dùng nguyên văn ở mọi kho NewLife; mỗi dự án liên kết tới kho của nó và gói NuGet chính.

| Dự án | Chức năng | Lượt tải |
| --- | --- | --- |
| **Nền tảng** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Ghi log, cấu hình, cache, mạng, tuần tự hóa, lập lịch và tracing APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dữ liệu: bảng đơn ở quy mô hàng chục tỷ dòng, tự động phân mảnh, tách đọc-ghi, hơn 10 cơ sở dữ liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Thư viện mạng hiệu năng cao: 1,77 triệu pps / 14,5 Gbps trên một máy (TCP 1KB, 2026-10), 4 triệu kết nối TCP dài hạn. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Giao tiếp giao thức và khung RPC cho ứng dụng client/server và thiết bị IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Cài đặt ứng dụng .NET như daemon của hệ điều hành: dịch vụ Windows và systemd trên Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Mẫu dự án `dotnet new` cho console, web, API, dịch vụ, dữ liệu và IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Dữ liệu & nhắn tin** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis với độ trễ micro giây, hàng triệu thao tác/giây và hàng đợi thông điệp tích hợp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ thuần managed cho Apache RocketMQ và Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Client và máy chủ MQTT, bao gồm kết nối Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Cơ sở dữ liệu lai viết bằng C#: nhúng hoặc qua mạng, quan hệ, chuỗi thời gian, hàng đợi thông điệp và KV trong một. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Trình điều khiển MySql và lớp trợ giúp xây trên ngăn xếp dữ liệu NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Trình điều khiển TDengine ADO.NET thuần managed với truyền tải REST, WebSocket và RPC gốc, không phụ thuộc native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Trình điều khiển Presto/Trino ADO.NET thuần C# không phụ thuộc bên thứ ba, tích hợp ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & phân tán** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Khung nền tảng quản trị nhanh: phân quyền, SSO, máy chủ OAuth và khung CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Mẫu front-end tách rời cho Cube: backend WebAPI kèm Swagger cùng client React, Vue và Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Nền tảng dịch vụ phân tán: quản lý nút, APM, trung tâm cấu hình, đăng ký và trung tâm phát hành. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Nền tảng lập lịch tác vụ phân tán và dữ liệu thời gian thực với phân mảnh, thử lại và backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & thị giác** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Client thống nhất cho 46 nhà cung cấp LLM cùng ChatAI, ứng dụng chat web sẵn sàng chạy. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Nền tảng xử lý ảnh thuần managed: mô hình pixel, khế ước codec, vẽ và siêu dữ liệu không phụ thuộc native. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Thuật toán thị giác: OCR, mã vạch, phát hiện đối tượng và nhận diện khuôn mặt trên nền NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Học máy dạng bảng cho .NET: biến bảng cơ sở dữ liệu và trang tính Excel thành mô hình dự đoán và phân loại có thể triển khai. | — |
| **Công nghiệp & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Thư viện chuẩn IoT định nghĩa khế ước giao thức và trừu tượng thiết bị. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Triển khai Modbus TCP/RTU/ASCII trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Giao thức PLC Siemens trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Giao thức PLC Omron trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Giao thức PLC Mitsubishi Melsec trên nền NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Trình điều khiển giao tiếp PLC Schneider xây trên Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Client OPC cho truy cập dữ liệu công nghiệp. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Ngăn xếp giao thức tự động hóa tòa nhà BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Giao thức diện rộng công suất thấp LoRaWAN cho kết nối IoT tầm xa. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Nền tảng IoT mã nguồn mở nhẹ với quản lý gateway và thiết bị. | — |
| **Telematics xe cộ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Giao thức định vị xe JT/T 808: hơn 70 thân thông điệp, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Giao thức nền tảng-nền tảng JT/T 809 cho cơ quan quản lý giao thông. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video trên xe JT/T 1078: phân tích RTP, remux FLV/fMP4 và phát trực tiếp. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Thành phần miền** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Một gói cho Excel, Word, PPT, PDF và hơn 15 định dạng tài liệu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Âm thanh đa nền tảng: codec, I/O thiết bị, DSP, container và streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, định dạng container, xử lý khung hình và streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Giao diện thống nhất trên Baidu, AMap, Tencent và Tianditu với mã hóa địa lý và chuyển đổi tọa độ. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Định vị địa lý IPv4 với cơ sở dữ liệu ánh xạ bộ nhớ ngoại tuyến và API trực tuyến dự phòng. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Thư viện nhận diện ngày lễ và ngày làm bù của Trung Quốc với dữ liệu theo năm tích hợp và hỗ trợ lễ âm lịch, hoàn toàn ngoại tuyến. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Công cụ & sản phẩm** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Hộp công cụ nhà phát triển: mạng, cổng nối tiếp, mã hóa, regex, Modbus và MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Tiện ích mở rộng kiểm thử đơn vị: lớp cơ sở test, test hướng dữ liệu và trợ giúp tiêm phụ thuộc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Hệ thống quản lý mã nguồn Git tự lưu trữ. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Tự động cài đặt .NET runtime phù hợp khi được khởi chạy từ host cũ hơn. | — |

> Huy hiệu hiển thị gói chính của mỗi dự án; các gói theme, tiện ích mở rộng và vệ tinh được liệt kê trên trang NuGet tương ứng. Hơn 30 gói không có trong danh sách này (FTP, tiện ích Office, trình điều khiển giao thức, v.v.) có tại [tổ chức NewLifeX](https://github.com/NewLifeX) và trên [newlifex.com](https://newlifex.com).

---
## Nhóm

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Thành lập năm 2002, nhóm NewLife đã dành hơn hai thập kỷ cho hệ sinh thái .NET và IoT, duy trì gần 100 dự án mã nguồn mở (44 dự án là nòng cốt của bản đồ này) và cung cấp giải pháp phần cứng, phần mềm tích hợp cho các ngành điện lực, logistics, y tế, điều khiển công nghiệp và internet. Chúng tôi theo đuổi phương châm “học vấn không phân thứ bậc — tinh thông ắt được tôn trọng”.

Các thành phần mã nguồn mở đã được tải <!--nuget-total:start-->6.48M<!--nuget-total:end--> lần từ NuGet (toàn hệ sinh thái, tính đến 2026-10).

Website: https://newlifex.com · Tổ chức mã nguồn mở: https://github.com/NewLifeX

<details>
<summary>Tài khoản WeChat chính thức: 智能大石头 (quét mã để theo dõi)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

---
## Giấy phép

MIT © NewLife. Hoan nghênh sử dụng thương mại và phát triển thứ cấp.
