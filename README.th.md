# NewLife.Remoting — เฟรมเวิร์ก Remoting แบบรวมศูนย์ (RPC + HTTP + WebSocket + SRMP)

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

NewLife.Remoting คือโครงสร้างพื้นฐานการสื่อสารระยะไกลแบบรวมศูนย์ของสแตก NewLife และเผยแพร่เป็นแพ็กเกจ NuGet สองตัว:

| แพ็กเกจ | บทบาท | ขอบเขต |
|:---|:-----|:------|
| **NewLife.Remoting** | ไลบรารีสื่อสารหลัก | ไคลเอนต์/เซิร์ฟเวอร์ RPC, codec ของโปรโตคอล, การจัดการการเชื่อมต่อ, การเรียกแบบสตรีมมิ่ง, คลาสฐานของไคลเอนต์, ไปป์ไลน์การกระจายคำสั่ง, การอัปเดตอัตโนมัติ |
| **NewLife.Remoting.Extensions** | ไลบรารีส่วนขยาย | คลาสฐานคอนโทรลเลอร์ฝั่งเซิร์ฟเวอร์, โฮสต์ minimal API, บริการจัดการอุปกรณ์, การยืนยันตัวตนด้วยโทเคน, บัสตอบกลับคำสั่ง |

ซอร์สโค้ด: https://github.com/NewLifeX/NewLife.Remoting  
> NuGet: `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ คำแปลนี้อาจล้าสมัย ฉบับที่ถือเป็นทางการคือ [README ภาษาอังกฤษ](README.md)

## ดัชนีเอกสาร

| เอกสาร | คำอธิบาย |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | ความต้องการ: วิสัยทัศน์, เป้าหมายหลัก, ความต้องการเชิงฟังก์ชัน (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | สถาปัตยกรรม: การแบ่งชั้น, การออกแบบโมดูลหลัก, การจัดการหน่วยความจำ, กลยุทธ์การทดสอบ, การตัดสินใจออกแบบ |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | สถาปัตยกรรมธุรกิจฝั่งเซิร์ฟเวอร์: ชั้นบริการ, โฟลว์หลัก (เข้าสู่ระบบ/ลงทะเบียน/ออกจากระบบ/heartbeat/อัปเกรด/อัปโหลดอีเวนต์/พุชคำสั่ง), วงจรชีวิตของเซสชันออนไลน์, การติดตั้งแบบคลัสเตอร์ |
| [Doc/功能清单.md](Doc/功能清单.md) | การติดตามฟีเจอร์: สถานะ, รายการที่กำลังดำเนินการ และรายการค้าง (TODO ก่อนออกรุ่น / รายการรอแก้ไข) |
| [Doc/竞品分析.md](Doc/竞品分析.md) | การวิเคราะห์คู่แข่ง: การเปรียบเทียบเฟรมเวิร์ก RPC + เมทริกซ์การพุชคำสั่งสำหรับ IoT |
| [Doc/SRMP.MD](Doc/SRMP.MD) | ข้อกำหนดโปรโตคอล SRMP |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | การจัดการหน่วยความจำแบบ zero-copy |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | การออกแบบการอัปเดตอัตโนมัติแบบครบวงจร |
| [Doc/重试策略.md](Doc/重试策略.md) | นโยบายการลองใหม่: `IRetryPolicy` และตัวอย่าง exponential backoff |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | ขอบเขตการรองรับ NativeAOT, สถานการณ์ที่ตรวจสอบแล้ว <!--aot-scenarios:start-->23<!--aot-scenarios:end--> สถานการณ์ (smoke <!--aot-smoke:start-->23/23<!--aot-smoke:end-->), คำแนะนำสำหรับผู้ใช้ปลายน้ำและข้อจำกัดที่ทราบ |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | ข้อความขณะรันภาษาอังกฤษ, ตาราง `Locales/*.yml` และคู่มือการผสาน `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | กฎการเรียงลำดับ, สคริปต์ตัวสร้าง และ CI gate สำหรับ README 11 ภาษา |

---

## จุดเด่น

| ความสามารถ | คำอธิบาย |
|:---------|------|
| **แกน RPC** | โปรโตคอล SRMP, codec แบบ JSON/ไบนารี, ไปป์ไลน์คำขอ, ไคลเอนต์/เซิร์ฟเวอร์, การจัดการการเชื่อมต่อแบบคลัสเตอร์, การส่งต่อเมทาดาทา, นโยบายการลองใหม่, เส้นทางฝั่งเซิร์ฟเวอร์แบบอะซิงโครนัสทั้งหมด, การติดตาม call-chain ด้วย TraceId |
| **สตรีมมิ่ง STRM** | สตรีมมิ่งฝั่งเซิร์ฟเวอร์: `IAsyncEnumerable<T>` ถูกพุชทีละรายการผ่าน SRMP และ SSE |
| **ฐานไคลเอนต์ CLNT** | เข้าสู่ระบบ/heartbeat/อัปเกรด/คำสั่ง/อีเวนต์ รวมไว้ที่เดียว พร้อมสลับช่องทาง WS/SSE อัตโนมัติ |
| **การอัปเดตอัตโนมัติ UPGD** | ตรวจพบ → ดาวน์โหลด → ตรวจสอบ → แตกไฟล์ → เขียนทับ → รีสตาร์ท |
| **ฐานเซิร์ฟเวอร์ SRV** | ApiController/BaseController/BaseDeviceController, TokenService, IDeviceService; โปรโตคอลปลายทางเดียวกันมีทั้งโฮสต์ MVC และ minimal API (การใช้งานที่สะท้อนกันได้รับการยืนยันด้วยการทดสอบ) |
| **การพุชคำสั่ง CMD** | SessionManager + การกระจายผ่านบัสอีเวนต์ + ช่องทาง WS/SSE/Ping |
| **การแปลภาษา L10N** | ข้อความขณะรันใช้ภาษาอังกฤษเป็นข้อความต้นฉบับ; `Locales/*.yml` มาพร้อม 31 ภาษาที่มีในตัว (รวมภาษาจีนตัวย่อและตัวเต็ม) รายการที่ขาดหายจะถอยกลับไปใช้ภาษาอังกฤษ; ไม่ต้องใช้ ResourceManager หรือ satellite assembly |
| **การรองรับ AOT** | เปิดการวิเคราะห์ AOT ตลอดเวลาสำหรับ net8.0+ (0 คำเตือนในไลบรารีหลักและ Extensions) + source generator ของเราเอง (ตาราง dispatch, stream pump, การรักษาชนิดใน signature); ตรวจสอบ NativeAOT แล้วสำหรับ <!--aot-scenarios:start-->23<!--aot-scenarios:end--> สถานการณ์หลัก, 11 สถานการณ์โฮสต์ minimal API และ 6 สถานการณ์บริการอุปกรณ์ XCode (ดูเอกสาร AOT §8) |

## เริ่มต้นอย่างรวดเร็ว

**ห้าบรรทัดฝั่งเซิร์ฟเวอร์ ห้าบรรทัดฝั่งไคลเอนต์ แล้ว RPC ก็ทำงานได้:**

```csharp
// === Server ===
var server = new ApiServer(12345);
server.Register<MyController>();
server.Start();

public class MyController : ApiController
{
    public String Ping(String name) => $"Hello {name}, {DateTime.Now:HH:mm:ss}";
    // Streaming: การคืนค่า IAsyncEnumerable<T> จะพุชทีละรายการ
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

// การเรียกปกติ
var rs = await client.InvokeAsync<String>("My/Ping", new { name = "dev" });

// การเรียกแบบสตรีมมิ่ง — รับการพุชจากเซิร์ฟเวอร์ทีละรายการ
await foreach (var log in client.InvokeStreamAsync<String>("My/StreamLogs", new { count = 10 }))
    Console.WriteLine(log);

// การส่งต่อเมทาดาทา (TraceId ถูกใส่ให้อัตโนมัติ)
client.Headers["TenantId"] = "tenant-01";
```

## ประสิทธิภาพ

| ตัวชี้วัด | โดยทั่วไป | สูงสุดในห้องแล็บ |
|:----|:------:|:--------:|
| การเชื่อมต่อ TCP แบบยาว | 10,000 | 4,000,000 |
| ปริมาณงาน RPC | 100,000 TPS | 455,000 msg/s |
| ความหน่วงต่อการเรียก RPC | ~41 μs | — |
| เฟรมเวิร์กที่รองรับ | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (สอดคล้องกับ NewLife.Core v12; NativeAOT บน net8.0+) |

## การอัปเกรดเป็น v4

v4 สอดคล้องกับ NewLife.Core v12 และเปลี่ยนการแบ่งชั้นเครือข่าย ก่อนอัปเกรด:

- **สองพอร์ต**: พอร์ตหลักให้บริการเฉพาะ SRMP; ต้องตั้งค่า `HttpPort` อย่างชัดเจนเพื่อเปิด HTTP (ปิดไว้เป็นค่าเริ่มต้น)
- **ไม่รองรับ SRMP ผ่าน WebSocket**: ที่อยู่ `ws://`/`wss://` จะทำให้เกิด `NotSupportedException` แล้ว; ใช้ `tcp://`/`udp://` สำหรับ SRMP และ `http(s)://` สำหรับการเรียก HTTP
- **ลบชนิด codec ออก**: `WsClient`, `HttpCodec`, `WebSocketClientCodec`, `WebSocketServerCodec` และเมธอดเฟรมของ `HttpMessage` ถูกนำออกแล้ว; HTTP ใช้ `HttpServer` ของ Core และการกำหนดเฟรมเองควรใช้ `IMessageCodec`
- **คีย์ข้อความภาษาอังกฤษ**: ข้อความขณะรันใช้ข้อความต้นฉบับภาษาอังกฤษเป็นคีย์ภาษา; เปรียบเทียบ `ApiCode` หรือรหัสข้อผิดพลาดแทนข้อความที่แปลแล้ว
- **เฟรมเวิร์กเป้าหมาย**: ไม่มี asset ของ net5.0/net7.0/net9.0 แล้ว; NuGet จะถอยกลับไปใช้เฟรมเวิร์กที่ใกล้ที่สุดที่รองรับโดยอัตโนมัติ

ดูรายการทั้งหมดได้ที่ [ChangeLog.md](ChangeLog.md)

---
## การทำงานร่วมกับคอมโพเนนต์อื่น ๆ ของ NewLife

| คอมโพเนนต์ | คุณค่า |
| ---- | -------- |
| NewLife.Core | การบันทึก, การกำหนดค่า, การทำให้เป็นอนุกรม, การแปลภาษา, object pool, TimerX, performance tracing |
| NewLife.Net | สแตกเครือข่ายประสิทธิภาพสูง, WebSocket/codec, การใช้พอร์ตซ้ำ |
| NewLife.Redis | แคชแบบกระจาย / คิวข้อความ สำหรับเซสชันที่ใช้ร่วมกันหรือการกระจายการพุช |
| Stardust | การลงทะเบียนโหนด, ศูนย์การกำหนดค่า, APM, ศูนย์ Release; สามารถโฮสต์โหนด ApiServer |
| AntJob | การจัดตารางงานและการประมวลผลแบบกระจายผ่าน ClientBase |
| NewLife.MQTT / Modbus / IoT | เก็บข้อมูลโปรโตคอลของอุปกรณ์และรายงานขึ้นต้นทางผ่าน Remoting |

## การมีส่วนร่วมและข้อเสนอแนะ

ยินดีต้อนรับการมีส่วนร่วม: รายงานบั๊ก, PR ด้านประสิทธิภาพ, codec โปรโตคอลใหม่, ตัวอย่างคอนโทรลเลอร์, เอกสาร และคำแปลใหม่ ๆ
เมื่อเปิด issue โปรดระบุ: สภาพแวดล้อมรันไทม์, เฟรมเวิร์กเป้าหมาย, ตัวอย่างที่ทำซ้ำได้น้อยที่สุด และตัวอย่าง log

---
## แผนผังระบบนิเวศ

NewLife คือระบบนิเวศแบบหลายชั้นของโปรเจ็กต์โอเพนซอร์สที่แยกเวอร์ชันจากกัน แผนผังด้านล่างใช้ร่วมกันแบบคำต่อคำในทุกคลังของ NewLife; แต่ละโปรเจ็กต์ลิงก์ไปยังคลังของตนและแพ็กเกจ NuGet หลัก

| โปรเจ็กต์ | หน้าที่ | ดาวน์โหลด |
| --- | --- | --- |
| **รากฐาน** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | การบันทึก, การกำหนดค่า, แคช, เครือข่าย, การทำให้เป็นอนุกรม, การจัดตารางเวลา และ APM tracing | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | มิดเดิลแวร์ข้อมูล: ตารางเดี่ยวระดับหมื่นล้านแถว, sharding อัตโนมัติ, การแยกอ่าน/เขียน, ฐานข้อมูลกว่า 10 ตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | ไลบรารีเครือข่ายประสิทธิภาพสูง: 1.77M pps / 14.5 Gbps บนเครื่องเดียว (TCP 1KB, 2026-10), การเชื่อมต่อ TCP อายุยาว 4M รายการ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | การสื่อสารโปรโตคอลและกรอบ RPC สำหรับแอปพลิเคชันไคลเอนต์/เซิร์ฟเวอร์และอุปกรณ์ IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | ติดตั้งแอปพลิเคชัน .NET เป็นดีมอนของระบบปฏิบัติการ: บริการ Windows และ systemd บน Linux | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | เทมเพลตโปรเจ็กต์ `dotnet new` สำหรับโปรเจ็กต์คอนโซล, เว็บ, API, บริการ, ข้อมูล และ IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **ข้อมูลและข้อความ** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | ไคลเอนต์ Redis ที่มีความหน่วงระดับไมโครวินาที ล้านครั้งต่อวินาที และคิวข้อความในตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | ไคลเอนต์ RocketMQ แบบ managed ล้วน สำหรับ Apache RocketMQ และ Alibaba Cloud Message Queue | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | ไคลเอนต์และเซิร์ฟเวอร์ MQTT รวมถึงการเชื่อมต่อ Alibaba Cloud IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | ฐานข้อมูลไฮบริดใน C#: แบบฝังตัวหรือแบบเครือข่าย, รีเลชันแนล, อนุกรมเวลา, คิวข้อความ และ KV ในตัวเดียว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | ไดรเวอร์ MySql และเลเยอร์ตัวช่วยที่สร้างบนสแตกข้อมูลของ NewLife | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | ไดรเวอร์ TDengine ADO.NET แบบ managed ล้วน พร้อมการขนส่ง REST, WebSocket และ RPC แบบเนทีฟ ไม่ต้องพึ่งไบนารีเนทีฟ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | ไดรเวอร์ Presto/Trino ADO.NET แบบ C# ล้วน ไม่มีดีเพนเดนซีจากบุคคลที่สาม และผสานกับ ORM ของ XCode | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **เว็บและระบบกระจาย** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | กรอบแพลตฟอร์มผู้ดูแลระบบที่รวดเร็ว: สิทธิ์, SSO, เซิร์ฟเวอร์ OAuth และโครง CRUD | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | ตัวอย่างฟรอนต์เอนด์แบบแยกส่วนสำหรับ Cube: แบ็กเอนด์ WebAPI พร้อม Swagger และไคลเอนต์ React, Vue และ Blazor | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | แพลตฟอร์มบริการแบบกระจาย: การจัดการโหนด, APM, ศูนย์การกำหนดค่า, registry และศูนย์ Release | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | แพลตฟอร์มจัดงานแบบกระจายและการจัดตารางข้อมูลแบบเรียลไทม์ พร้อม sharding, retry และ backfill | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI และ Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | ไคลเอนต์แบบรวมศูนย์สำหรับผู้ให้บริการ LLM 46 ราย พร้อม ChatAI แอปแชทเว็บที่พร้อมใช้งาน | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | รากฐาน imaging แบบ managed ล้วน: โมเดลพิกเซล, สัญญา codec, การวาด และเมทาดาทา โดยไม่พึ่งไบนารีเนทีฟ | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | อัลกอริทึม Vision: OCR, บาร์โค้ด, การตรวจจับวัตถุ และการจดจำใบหน้า บนพื้นฐาน NewLife.Imaging | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | แมชชีนเลิร์นนิงแบบตารางสำหรับ .NET: เปลี่ยนตารางฐานข้อมูลและชีต Excel เป็นโมเดลพยากรณ์และจำแนกที่นำไปใช้ได้จริง | — |
| **อุตสาหกรรมและ IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | ไลบรารีมาตรฐาน IoT ที่กำหนดสัญญาโปรโตคอลและนามธรรมของอุปกรณ์ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | การใช้งาน Modbus TCP/RTU/ASCII บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | โปรโตคอล PLC ของ Siemens บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | โปรโตคอล PLC ของ Omron บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | โปรโตคอล PLC Mitsubishi Melsec บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | ไดรเวอร์สื่อสาร PLC ของ Schneider ที่สร้างบน Modbus TCP | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | ไคลเอนต์ OPC สำหรับการเข้าถึงข้อมูลอุตสาหกรรม | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | สแตกโปรโตคอล BACnet สำหรับระบบอัตโนมัติในอาคาร | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | โปรโตคอล LoRaWAN กำลังส่งต่ำแบบเครือข่ายกว้าง สำหรับการเชื่อมต่อ IoT ระยะไกล | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | แพลตฟอร์ม IoT โอเพนซอร์สแบบเบา พร้อมการจัดการเกตเวย์และอุปกรณ์ | — |
| **โทรมาติกส์ยานพาหนะ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | โปรโตคอลระบุตำแหน่งยานพาหนะ JT/T 808: ข้อความกว่า 70 ชนิด, 2011/2013/2019 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | โปรโตคอลแพลตฟอร์มถึงแพลตฟอร์ม JT/T 809 สำหรับหน่วยงานขนส่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | วิดีโอในรถ JT/T 1078: การแยกวิเคราะห์ RTP, remux เป็น FLV/fMP4 และการสตรีมสด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **คอมโพเนนต์เฉพาะทาง** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | แพ็กเกจเดียวสำหรับ Excel, Word, PPT, PDF และรูปแบบเอกสารกว่า 15 แบบ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | เสียงข้ามแพลตฟอร์ม: codec, I/O อุปกรณ์, DSP, คอนเทนเนอร์ และสตรีมมิ่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | codec วิดีโอ, รูปแบบคอนเทนเนอร์, การประมวลผลเฟรม และสตรีมมิ่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | อินเทอร์เฟซแบบรวมศูนย์เหนือ Baidu, AMap, Tencent และ Tianditu พร้อม geocoding และการแปลงพิกัด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | การระบุตำแหน่ง IPv4 ด้วยฐานข้อมูลออฟไลน์แบบ memory-mapped และ API ออนไลน์เป็นตัวสำรอง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | ไลบรารีระบุวันหยุดจีนและวันทำการชดเชย พร้อมข้อมูลรายปีในตัวและรองรับเทศกาลจันทรคติ ทำงานแบบออฟไลน์ทั้งหมด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **เครื่องมือและผลิตภัณฑ์** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | กล่องเครื่องมือนักพัฒนา: เครือข่าย, พอร์ตอนุกรม, การเข้ารหัส, regex, Modbus และ MQTT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | ส่วนขยายการทดสอบหน่วย: คลาสฐานสำหรับทดสอบ, การทดสอบแบบขับด้วยข้อมูล และตัวช่วย dependency injection | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | ระบบจัดการซอร์สโค้ด Git ที่โฮสต์เอง | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | ติดตั้งรันไทม์ .NET ที่ตรงกันโดยอัตโนมัติเมื่อเปิดจากโฮสต์รุ่นเก่า | — |

> ป้ายแสดงแพ็กเกจหลักของแต่ละโปรเจ็กต์; แพ็กเกจธีม ส่วนขยาย และแพ็กเกจดาวเทียมแสดงอยู่ในหน้า NuGet ของแต่ละโปรเจ็กต์ แพ็กเกจกว่า 30 รายการที่ไม่ได้ระบุไว้ที่นี่ (FTP, ส่วนขยาย Office, ไดรเวอร์โปรโตคอล และอื่น ๆ) มีอยู่ใน[องค์กร NewLifeX](https://github.com/NewLifeX) และบน [newlifex.com](https://newlifex.com)

---
## ทีมงาน

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

ทีม NewLife ก่อตั้งในปี 2002 และใช้เวลากว่าสองทศวรรษในระบบนิเวศ .NET และ IoT ดูแลโปรเจ็กต์โอเพนซอร์สเกือบ 100 โปรเจ็กต์ (44 โปรเจ็กต์เป็นแกนของแผนผังนี้) และส่งมอบโซลูชันซอฟต์แวร์และฮาร์ดแวร์แบบครบวงจรสำหรับอุตสาหกรรมพลังงาน โลจิสติกส์ การแพทย์ การควบคุมอุตสาหกรรม และอินเทอร์เน็ต เรายึดคติว่า "การเรียนรู้ไม่มีอาวุโส ผู้เชี่ยวชาญคือผู้ที่ได้รับความนับถือ"

คอมโพเนนต์โอเพนซอร์สถูกดาวน์โหลด <!--nuget-total:start-->6.48M<!--nuget-total:end--> ครั้งจาก NuGet (ทั้งระบบนิเวศ ณ 2026-10)

เว็บไซต์: https://newlifex.com · องค์กรโอเพนซอร์ส: https://github.com/NewLifeX

<details>
<summary>บัญชีทางการ WeChat: 智能大石头 (สแกนเพื่อติดตาม)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

---
## สัญญาอนุญาต

MIT © NewLife. ยินดีต้อนรับการใช้งานเชิงพาณิชย์และการพัฒนาต่อยอด
