# NewLife.Remoting — چارچوب یکپارچه Remoting (RPC + HTTP + WebSocket + SRMP)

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

NewLife.Remoting زیرساخت یکپارچه Remoting در پشته NewLife است و در قالب دو بسته NuGet عرضه می‌شود:

| بسته | نقش | پوشش |
|:---|:-----|:------|
| **NewLife.Remoting** | کتابخانه ارتباطی هسته | کلاینت/سرور RPC، کدک‌های پروتکل، مدیریت اتصال، فراخوانی جریانی، کلاس‌های پایه کلاینت، خط لوله توزیع فرمان، به‌روزرسانی خودکار |
| **NewLife.Remoting.Extensions** | کتابخانه افزونه | کلاس‌های پایه کنترلر سرور، میزبان Minimal API، سرویس‌های مدیریت دستگاه، احراز هویت توکن، گذرگاه پاسخ فرمان |

منبع: https://github.com/NewLifeX/NewLife.Remoting  
> NuGet: `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ ممکن است این ترجمه از نسخه اصلی عقب‌تر باشد؛ نسخه معتبر [English README](README.md) است.

## فهرست مستندات

| سند | توضیح |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | نیازمندی‌ها: چشم‌انداز، هدف‌های اصلی، نیازمندی‌های کارکردی (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | معماری: لایه‌بندی، طراحی ماژول‌های هسته، مدیریت حافظه، راهبرد آزمون، تصمیم‌های طراحی |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | معماری سمت سرور: لایه سرویس، جریان‌های اصلی (ورود/ثبت‌نام/خروج/ضربان قلب/به‌روزرسانی/ارسال رخداد/فشار فرمان)، چرخه عمر نشست آنلاین، استقرار خوشه‌ای |
| [Doc/功能清单.md](Doc/功能清单.md) | پیگیری ویژگی‌ها: وضعیت، موارد در حال انجام و کارهای باقی‌مانده (کارهای انتشار / اصلاح‌های در انتظار) |
| [Doc/竞品分析.md](Doc/竞品分析.md) | تحلیل رقبا: مقایسه چارچوب‌های RPC + ماتریس فشار فرمان IoT |
| [Doc/SRMP.MD](Doc/SRMP.MD) | مشخصات پروتکل SRMP |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | مدیریت حافظه بدون کپی |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | طراحی سرتاسری به‌روزرسانی خودکار |
| [Doc/重试策略.md](Doc/重试策略.md) | سیاست تلاش مجدد: `IRetryPolicy` و نمونه‌های عقب‌نشینی نمایی |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | دامنه پشتیبانی NativeAOT، <!--aot-scenarios:start-->23<!--aot-scenarios:end--> سناریوی تأییدشده (آزمون دود <!--aot-smoke:start-->23/23<!--aot-smoke:end-->)، راهنمای پایین‌دستی و محدودیت‌های شناخته‌شده |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | پیام‌های زمان اجرا به انگلیسی، جدول‌های `Locales/*.yml` و راهنمای یکپارچه‌سازی `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | قواعد ترتیب، اسکریپت‌های مولد و دروازه CI برای 11 زبان README |

---

## نکات برجسته

| قابلیت | توضیح |
|:---------|------|
| **هسته RPC** | پروتکل SRMP، کدک‌های JSON/دودویی، خط لوله درخواست، کلاینت/سرور، مدیریت اتصال خوشه‌ای، انتشار فراداده، سیاست تلاش مجدد، مسیر سرور کاملاً ناهمگام، ردیابی زنجیره فراخوانی با TraceId |
| **جریان STRM** | جریان‌سازی سمت سرور: `IAsyncEnumerable<T>` به‌صورت آیتم‌به‌آیتم روی SRMP و SSE |
| **کلاس پایه کلاینت CLNT** | ورود/ضربان قلب/به‌روزرسانی/فرمان/رخداد در یک جا، تعویض خودکار کانال WS/SSE |
| **به‌روزرسانی خودکار UPGD** | تشخیص → دانلود → بررسی → استخراج → بازنویسی → راه‌اندازی مجدد |
| **کلاس پایه سرور SRV** | ApiController/BaseController/BaseDeviceController، TokenService، IDeviceService؛ همان پروتکل نقطه پایانی هم میزبان MVC دارد و هم Minimal API (پیاده‌سازی‌های آینه‌ای که با آزمون قفل شده‌اند) |
| **فشار فرمان CMD** | SessionManager + پخش گذرگاه رخداد + کانال‌های WS/SSE/Ping |
| **بومی‌سازی L10N** | پیام‌های زمان اجرا متن انگلیسی را به‌عنوان متن مبنا به کار می‌برند؛ `Locales/*.yml` 31 زبان داخلی (شامل چینی ساده‌شده و سنتی) را عرضه می‌کند و موارد ناموجود به انگلیسی برمی‌گردند؛ بدون ResourceManager و اسمبلی‌های ماهواره‌ای |
| **پشتیبانی AOT** | تحلیل AOT همیشه‌فعال برای net8.0+ (0 هشدار در کتابخانه هسته و Extensions) + مولد کد منبع اختصاصی (جدول توزیع اکشن، پمپ‌های جریان، حفظ نوع امضا)؛ NativeAOT برای <!--aot-scenarios:start-->23<!--aot-scenarios:end--> سناریوی هسته، 11 سناریوی میزبان Minimal API و 6 سناریوی سرویس دستگاه XCode تأیید شده است (به §8 مستند AOT نگاه کنید) |

## شروع سریع

**پنج خط در سرور، پنج خط در کلاینت، و RPC کار می‌کند:**

```csharp
// === سرور ===
var server = new ApiServer(12345);
server.Register<MyController>();
server.Start();

public class MyController : ApiController
{
    public String Ping(String name) => $"Hello {name}, {DateTime.Now:HH:mm:ss}";
    // جریان‌سازی: برگرداندن IAsyncEnumerable<T> آیتم‌ها را یکی‌یکی ارسال می‌کند
    public async IAsyncEnumerable<String> StreamLogs(Int32 count)
    {
        for (var i = 0; i < count; i++)
        {
            await Task.Delay(100);
            yield return $"Log #{i}: {DateTime.Now:HH:mm:ss}";
        }
    }
}

// === کلاینت ===
var client = new ApiClient("tcp://127.0.0.1:12345");
client.Open();

// فراخوانی معمولی
var rs = await client.InvokeAsync<String>("My/Ping", new { name = "dev" });

// فراخوانی جریانی — دریافت فشارهای سرور یکی‌یکی
await foreach (var log in client.InvokeStreamAsync<String>("My/StreamLogs", new { count = 10 }))
    Console.WriteLine(log);

// انتشار فراداده (TraceId به‌طور خودکار تزریق می‌شود)
client.Headers["TenantId"] = "tenant-01";
```

## کارایی

| سنجه | معمول | اوج در آزمایشگاه |
|:----|:------:|:--------:|
| اتصال‌های TCP دیرپا | 10,000 | 4,000,000 |
| توان عملیاتی RPC | 100,000 TPS | 455,000 msg/s |
| تأخیر یک فراخوانی RPC | ~41 μs | — |
| چارچوب‌های هدف | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (هم‌راستا با NewLife.Core v12؛ NativeAOT روی net8.0+) |

## ارتقا به v4

v4 با NewLife.Core v12 هم‌راستا است و لایه‌بندی شبکه را تغییر می‌دهد. پیش از ارتقا:

- **دو پورت**: پورت اصلی فقط SRMP را سرویس می‌دهد؛ برای فعال‌کردن HTTP باید `HttpPort` را صریحاً تنظیم کنید (به‌طور پیش‌فرض خاموش است).
- **بدون SRMP روی WebSocket**: نشانی‌های `ws://`/`wss://` اکنون `NotSupportedException` پرتاب می‌کنند؛ برای SRMP از `tcp://`/`udp://` و برای فراخوانی HTTP از `http(s)://` استفاده کنید.
- **حذف انواع کدک**: `WsClient`، `HttpCodec`، `WebSocketClientCodec`، `WebSocketServerCodec` و متدهای فریم `HttpMessage` حذف شده‌اند؛ HTTP را `HttpServer` در Core انجام می‌دهد و فریم‌بندی سفارشی باید `IMessageCodec` را پیاده‌سازی کند.
- **کلیدهای پیام انگلیسی**: پیام‌های زمان اجرا از متن انگلیسی به‌عنوان کلید استفاده می‌کنند؛ به‌جای متن بومی‌شده، `ApiCode` یا کدهای خطا را مقایسه کنید.
- **چارچوب‌های هدف**: دارایی‌های net5.0/net7.0/net9.0 دیگر عرضه نمی‌شوند؛ NuGet به‌طور خودکار به نزدیک‌ترین چارچوب پشتیبانی‌شده برمی‌گردد.

فهرست کامل را در [ChangeLog.md](ChangeLog.md) ببینید.

---
## کار با سایر مؤلفه‌های NewLife

| مؤلفه | ارزش |
| ---- | -------- |
| NewLife.Core | ثبت لاگ، پیکربندی، سریال‌سازی، بومی‌سازی، محفظه شیء، TimerX، ردیابی کارایی |
| NewLife.Net | پشته شبکه پرکارایی، WebSocket/کدک‌ها، بازاستفاده از پورت |
| NewLife.Redis | حافظه نهان توزیع‌شده / صف پیام برای نشست‌های مشترک یا پخش فشار |
| Stardust | ثبت گره، مرکز پیکربندی، APM، مرکز انتشار؛ می‌تواند گره‌های ApiServer را میزبانی کند |
| AntJob | زمان‌بندی کار و محاسبه توزیع‌شده از طریق ClientBase |
| NewLife.MQTT / Modbus / IoT | گردآوری پروتکل دستگاه و ارسال بالادستی از طریق Remoting |

## مشارکت و بازخورد

از مشارکت استقبال می‌کنیم: گزارش اشکال، PRهای کارایی، کدک‌های پروتکل جدید، نمونه‌های کنترلر، مستندات و ترجمه‌های جدید.
هنگام ثبت Issue لطفاً این موارد را ذکر کنید: محیط زمان اجرا، چارچوب هدف، نمونه بازتولید حداقلی و بخشی از لاگ.

---
## نقشه زیست‌بوم

NewLife یک زیست‌بوم لایه‌ای از پروژه‌های متن‌باز با نسخه‌بندی مستقل است. نقشه زیر عیناً در همه مخزن‌های NewLife استفاده می‌شود؛ هر پروژه به مخزن خود و بسته اصلی NuGet خود پیوند دارد.

| پروژه | کارکرد | دانلودها |
| --- | --- | --- |
| **پایه** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | ثبت لاگ، پیکربندی، حافظه نهان، شبکه، سریال‌سازی، زمان‌بندی و ردیابی APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | میان‌افزار داده: جدول‌های منفرد در مقیاس ده‌ها میلیارد ردیف، شاردینگ خودکار، تفکیک خواندن/نوشتن، بیش از 10 پایگاه داده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | کتابخانه شبکه پرکارایی: 1.77M pps / 14.5 Gbps روی یک ماشین (TCP 1KB، 2026-10)، 4M اتصال TCP دیرپا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | چارچوب ارتباط پروتکلی و RPC برای برنامه‌های کلاینت/سرور و دستگاه‌های IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | برنامه‌های .NET را به‌عنوان دیمن سیستم‌عامل نصب می‌کند: سرویس‌های Windows و systemd لینوکس. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | قالب‌های پروژه `dotnet new` برای پروژه‌های کنسول، وب، API، سرویس، داده و IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **داده و پیام‌رسانی** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | کلاینت Redis با تأخیر میکروثانیه‌ای، میلیون‌ها عملیات در ثانیه و صف‌های پیام داخلی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | کلاینت RocketMQ کاملاً مدیریت‌شده برای Apache RocketMQ و Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | کلاینت و سرور MQTT، شامل اتصال به Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | پایگاه داده هیبریدی به C#: نهفته یا شبکه‌ای، رابطه‌ای، سری زمانی، صف پیام و KV در یک بسته. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | درایور MySql و لایه کمکی ساخته‌شده روی پشته داده NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | درایور ADO.NET کاملاً مدیریت‌شده TDengine با انتقال‌های REST، WebSocket و RPC بومی، بدون وابستگی بومی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | درایور ADO.NET کاملاً C# برای Presto/Trino بدون هیچ وابستگی شخص ثالث و با یکپارچگی ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **وب و توزیع‌شده** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | چارچوب سریع پلتفرم مدیریت: مجوزها، SSO، سرور OAuth و اسکلت‌بندی CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | نمونه فرانت‌اند جداشده برای Cube: بک‌اند WebAPI با Swagger به‌همراه کلاینت‌های React، Vue و Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | پلتفرم سرویس توزیع‌شده: مدیریت گره، APM، مرکز پیکربندی، رجیستری و مرکز انتشار. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | پلتفرم زمان‌بندی کارهای توزیع‌شده و داده بلادرنگ با شاردینگ، تلاش مجدد و پرکردن عقب‌افتاده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **هوش مصنوعی و بینایی** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | کلاینت یکپارچه برای 46 ارائه‌دهنده LLM به‌همراه ChatAI، یک برنامه گفتگوی وب آماده اجرا. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | شالوده تصویرپردازی کاملاً مدیریت‌شده: مدل پیکسل، قراردادهای کدک، رسم و فراداده بدون هیچ وابستگی بومی. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | الگوریتم‌های بینایی: OCR، بارکد، تشخیص شیء و تشخیص چهره بر پایه NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | یادگیری ماشین جدولی برای .NET: جدول‌های پایگاه داده و برگه‌های Excel را به مدل‌های پیش‌بینی و طبقه‌بندی قابل استقرار تبدیل می‌کند. | — |
| **صنعتی و IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | کتابخانه استاندارد IoT که قراردادهای پروتکل و انتزاع‌های دستگاه را تعریف می‌کند. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | پیاده‌سازی Modbus TCP/RTU/ASCII بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | پروتکل PLC زیمنس بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | پروتکل PLC Omron بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | پروتکل PLC Mitsubishi Melsec بر پایه NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | درایور ارتباط PLC Schneider ساخته‌شده روی Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | کلاینت OPC برای دسترسی به داده صنعتی. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | پشته پروتکل اتوماسیون ساختمان BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | پروتکل گسترده‌باند کم‌مصرف LoRaWAN برای اتصال IoT در فواصل دور. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | پلتفرم IoT متن‌باز سبک با مدیریت گیت‌وی و دستگاه. | — |
| **تله‌ماتیک خودرو** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | پروتکل موقعیت‌یابی خودرو JT/T 808: بیش از 70 بدنه پیام، 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | پروتکل پلتفرم به پلتفرم JT/T 809 برای سازمان‌های حمل‌ونقل. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | ویدیوی درون‌خودرو JT/T 1078: تجزیه RTP، بازبسته‌بندی FLV/fMP4 و پخش زنده. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **مؤلفه‌های دامنه** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | یک بسته برای Excel، Word، PPT، PDF و بیش از 15 قالب سند. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | صدای چندپلتفرمی: کدک‌ها، ورودی/خروجی دستگاه، DSP، ظرف‌ها و پخش جریانی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | کدک‌های ویدیو، قالب‌های ظرف، پردازش فریم و پخش جریانی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | رابط یکپارچه روی Baidu، AMap، Tencent و Tianditu با ژئوکدینگ و تبدیل مختصات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | مکانیابی جغرافیایی IPv4 با پایگاه داده نگاشت‌شده در حافظه به‌صورت آفلاین و API آنلاین به‌عنوان جایگزین. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | کتابخانه تشخیص تعطیلات چین و روزهای کاری جابه‌جاشده با داده سالانه داخلی و پشتیبانی از جشن‌های قمری، کاملاً آفلاین. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **ابزارها و محصولات** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | جعبه ابزار توسعه‌دهنده: شبکه، پورت سریال، رمزنگاری، عبارت باقاعده، Modbus و MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | افزونه‌های آزمون واحد: کلاس‌های پایه آزمون، آزمون‌های داده‌گرا و کمک‌تابع‌های تزریق وابستگی. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | سیستم مدیریت کد منبع Git خودمیزبان. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | هنگام اجرا از یک میزبان قدیمی، زمان اجرای .NET متناسب را به‌طور خودکار نصب می‌کند. | — |

> نشان‌ها بسته اصلی هر پروژه را نشان می‌دهند؛ بسته‌های پوسته، افزونه و ماهواره‌ای در صفحه‌های NuGet هر پروژه فهرست شده‌اند. بیش از 30 بسته که در اینجا فهرست نشده‌اند (FTP، افزونه‌های Office، درایورهای پروتکل و بیشتر) در [سازمان NewLifeX](https://github.com/NewLifeX) و در [newlifex.com](https://newlifex.com) در دسترس هستند.

---
## تیم

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

تیم NewLife در سال 2002 بنیان‌گذاری شد و بیش از دو دهه را در زیست‌بوم .NET و IoT گذرانده است؛ نزدیک به 100 پروژه متن‌باز (که 44 از آن‌ها هسته این نقشه هستند) را نگهداری می‌کند و راه‌حل‌های یکپارچه نرم‌افزاری و سخت‌افزاری برای صنایع برق، لجستیک، بهداشت و درمان، کنترل صنعتی و اینترنت ارائه می‌دهد. شعار ما این است: «دانش ارشدیت نمی‌شناسد — تسلط، احترام می‌آورد».

مؤلفه‌های متن‌باز <!--nuget-total:start-->6.48M<!--nuget-total:end--> بار از NuGet دانلود شده‌اند (در کل زیست‌بوم، تا 2026-10).

وب‌سایت: https://newlifex.com · سازمان متن‌باز: https://github.com/NewLifeX

<details>
<summary>حساب رسمی WeChat: 智能大石头 (برای دنبال‌کردن اسکن کنید)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

---
## مجوز

MIT © NewLife. استفاده تجاری و توسعه ثانویه پذیرفته است.
