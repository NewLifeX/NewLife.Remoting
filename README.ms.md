# NewLife.Remoting — Rangka Kerja Remoting Bersatu (RPC + HTTP + WebSocket + SRMP)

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md)
<!-- lang:end -->

NewLife.Remoting ialah infrastruktur remoting bersatu bagi timbunan NewLife, dihantar sebagai dua pakej NuGet:

| Pakej | Peranan | Liputan |
|:---|:-----|:------|
| **NewLife.Remoting** | Pustaka komunikasi teras | Klien/pelayan RPC, codec protokol, pengurusan sambungan, panggilan penstriman, kelas asas klien, saluran penghantaran arahan, kemas kini automatik |
| **NewLife.Remoting.Extensions** | Pustaka sambungan | Kelas asas pengawal pelayan, hos API minimum, perkhidmatan pengurusan peranti, pengesahan token, bas respons arahan |

Sumber: https://github.com/NewLifeX/NewLife.Remoting  
> NuGet: `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ Terjemahan ini mungkin ketinggalan zaman; [English README](README.md) ialah versi muktamad.

## Indeks Dokumentasi

| Dokumen | Keterangan |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | Keperluan: visi, matlamat teras, keperluan fungsi (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | Seni bina: lapisan, reka bentuk modul teras, pengurusan memori, strategi ujian, keputusan reka bentuk |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | Seni bina pelayan: lapisan perkhidmatan, aliran teras (log masuk/daftar/log keluar/debaran/kemas kini/muat naik peristiwa/tolak arahan), kitaran hayat sesi dalam talian, penggunaan kelompok |
| [Doc/功能清单.md](Doc/功能清单.md) | Penjejakan ciri: status, item sedang berjalan dan senarai tugasan tertunggak (TODO pelepasan / pembaikan tertunda) |
| [Doc/竞品分析.md](Doc/竞品分析.md) | Analisis pesaing: perbandingan rangka kerja RPC + matriks tolakan arahan IoT |
| [Doc/SRMP.MD](Doc/SRMP.MD) | Spesifikasi protokol SRMP |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | Pengurusan memori tanpa salinan |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | Reka bentuk kemas kini automatik hujung ke hujung |
| [Doc/重试策略.md](Doc/重试策略.md) | Dasar cubaan semula: `IRetryPolicy` dan contoh backoff eksponen |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | Skop sokongan NativeAOT, <!--aot-scenarios:start-->23<!--aot-scenarios:end--> senario yang disahkan (smoke <!--aot-smoke:start-->23/23<!--aot-smoke:end-->), panduan hiliran dan had yang diketahui |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | Mesej masa jalan bahasa Inggeris, jadual `Locales/*.yml` dan panduan integrasi `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | Peraturan susunan, skrip penjana dan gat CI untuk 11 bahasa README |

---

## Ciri-ciri Utama

| Keupayaan | Keterangan |
|:---------|------|
| **Teras RPC** | Protokol SRMP, codec JSON/binari, saluran permintaan, klien/pelayan, pengurusan sambungan kelompok, penyebaran metadata, dasar cubaan semula, laluan pelayan tak segerak sepenuhnya, penjejakan rantaian panggilan TraceId |
| **Penstriman STRM** | Penstriman pelayan: `IAsyncEnumerable<T>` ditolak item demi item melalui SRMP dan SSE |
| **Asas klien CLNT** | Log masuk/debaran/kemas kini/arahan/peristiwa di satu tempat, penukaran saluran WS/SSE automatik |
| **Kemas kini automatik UPGD** | Kesan → muat turun → sahkan → ekstrak → tulis ganti → mula semula |
| **Asas pelayan SRV** | ApiController/BaseController/BaseDeviceController, TokenService, IDeviceService; protokol titik akhir yang sama tersedia sebagai hos MVC dan API minimum (pelaksanaan cermin dikunci oleh ujian) |
| **Tolakan arahan CMD** | SessionManager + penyiaran bas peristiwa + saluran WS/SSE/Ping |
| **Penyetempatan L10N** | Mesej masa jalan menggunakan bahasa Inggeris sebagai teks sumber; `Locales/*.yml` membawa 31 bahasa terbina dalam (termasuk Cina Ringkas dan Cina Tradisional), entri yang tiada kembali kepada bahasa Inggeris; tiada ResourceManager atau assembly satelit |
| **Sokongan AOT** | Analisis AOT sentiasa aktif untuk net8.0+ (0 amaran dalam pustaka teras dan Extensions) + penjana sumber dalaman (jadual penghantaran tindakan, pam strim, pengekalan jenis tandatangan); NativeAOT disahkan untuk <!--aot-scenarios:start-->23<!--aot-scenarios:end--> senario teras, 11 senario hos API minimum dan 6 senario perkhidmatan peranti XCode (lihat dokumen AOT §8) |

## Mula Pantas

**Lima baris di pelayan, lima baris di klien, dan RPC terus berjalan:**

```csharp
// === Server ===
var server = new ApiServer(12345);
server.Register<MyController>();
server.Start();

public class MyController : ApiController
{
    public String Ping(String name) => $"Hello {name}, {DateTime.Now:HH:mm:ss}";
    // Streaming: returning IAsyncEnumerable<T> pushes items one by one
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

// Regular call
var rs = await client.InvokeAsync<String>("My/Ping", new { name = "dev" });

// Streaming call — receive server pushes one by one
await foreach (var log in client.InvokeStreamAsync<String>("My/StreamLogs", new { count = 10 }))
    Console.WriteLine(log);

// Metadata propagation (TraceId is injected automatically)
client.Headers["TenantId"] = "tenant-01";
```

## Prestasi

| Metrik | Biasa | Puncak di makmal |
|:----|:------:|:--------:|
| Sambungan TCP jangka panjang | 10,000 | 4,000,000 |
| Daya pemprosesan RPC | 100,000 TPS | 455,000 msg/s |
| Kependaman RPC tunggal | ~41 μs | — |
| Sokongan rangka kerja | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (selaras dengan NewLife.Core v12; NativeAOT pada net8.0+) |

## Naik Taraf ke v4

v4 selaras dengan NewLife.Core v12 dan mengubah lapisan rangkaian. Sebelum naik taraf:

- **Dua port**: port utama hanya menyediakan SRMP; tetapkan `HttpPort` secara jelas untuk mengaktifkan HTTP (dimatikan secara lalai).
- **Tiada SRMP melalui WebSocket**: alamat `ws://`/`wss://` kini melontar `NotSupportedException`; gunakan `tcp://`/`udp://` untuk SRMP dan `http(s)://` untuk panggilan HTTP.
- **Jenis codec dibuang**: `WsClient`, `HttpCodec`, `WebSocketClientCodec`, `WebSocketServerCodec` dan kaedah bingkai `HttpMessage` telah tiada; HTTP dikendalikan oleh `HttpServer` dalam Core, dan pembingkaian tersuai perlu melaksanakan `IMessageCodec`.
- **Kunci mesej bahasa Inggeris**: mesej masa jalan menggunakan teks sumber bahasa Inggeris sebagai kunci setempat; padankan `ApiCode` atau kod ralat, bukan teks yang telah disetempatkan.
- **Rangka kerja sasaran**: aset net5.0/net7.0/net9.0 tidak lagi dihantar; NuGet secara automatik kembali kepada rangka kerja terdekat yang disokong.

Lihat [ChangeLog.md](ChangeLog.md) untuk senarai penuh.

---

## Bekerjasama dengan Komponen NewLife Lain

| Komponen | Nilai |
| ---- | -------- |
| NewLife.Core | Pengelogan, konfigurasi, serialisasi, penyetempatan, pengumpulan objek, TimerX, penjejakan prestasi |
| NewLife.Net | Timbunan rangkaian berprestasi tinggi, WebSocket/codec, penggunaan semula port |
| NewLife.Redis | Cache teragih / baris gilir mesej untuk sesi dikongsi atau penyebaran tolakan |
| Stardust | Pendaftaran nod, pusat konfigurasi, APM, pusat pelepasan; boleh menghos nod ApiServer |
| AntJob | Penjadualan tugas dan pengkomputeran teragih melalui ClientBase |
| NewLife.MQTT / Modbus / IoT | Kumpul protokol peranti dan laporkan ke huluan melalui Remoting |

## Menyumbang dan Maklum Balas

Sumbangan dialu-alukan: laporan pepijat, PR prestasi, codec protokol baharu, contoh pengawal, dokumentasi dan terjemahan baharu.
Apabila membuka isu, sila sertakan: persekitaran masa jalan, rangka kerja sasaran, pembiakan minimum dan petikan log.

---

## Peta Ekosistem

Ekosistem NewLife disusun secara berlapis mengikut kebergantungan, dan setiap projek mempunyai versi serta kitaran pelepasan tersendiri. Peta di bawah dikongsi secara verbatim oleh setiap repositori NewLife; setiap projek dipautkan kepada repositori kod dan pakej NuGet yang sepadan.

| Projek | Fungsi | Muat Turun |
| --- | --- | --- |
| **Asas** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Pustaka teras asas ekosistem NewLife: menyediakan pengelogan, konfigurasi, cache, rangkaian, serialisasi, penjadualan dan penjejakan APM secara bersatu, dengan prestasi tinggi serta peruntukan memori yang rendah. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data .NET berprestasi tinggi: menyokong jadual tunggal berskala puluhan bilion melalui cache berbilang peringkat, pecahan jadual dan pangkalan data automatik serta pertanyaan berjenis kuat, dan serasi dengan puluhan pangkalan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka komunikasi rangkaian .NET berprestasi tinggi, menyokong TCP/UDP dan protokol SRMP; diukur pada satu mesin mencapai 1.77 juta pps dan 4 juta sambungan berterusan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Rangka kerja komunikasi jauh .NET yang bersatu: menggunakan SRMP, HTTP dan WebSocket untuk RPC, tolakan penstriman, penghantaran arahan peranti dan kemas kini automatik. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Rangka kerja perkhidmatan rentas platform untuk aplikasi .NET yang berjalan lama: memasang program sebagai perkhidmatan sistem dan menyediakan pengurusan mula dan henti, pemantauan, mula semula serta pemulihan kendiri secara bersatu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Set templat dotnet new untuk projek NewLife: merangkumi panel pentadbir, WebApi, lapisan data, tugas latar belakang, daemon sistem dan perkhidmatan rangkaian. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Storan Data & Pemesejan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis .NET berprestasi tinggi: kependaman tahap mikrosaat, kolam sambungan dan baris gilir mesej terbina dalam, serta serasi dengan Redis Alibaba Cloud, Tencent Cloud dan Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ .NET terurus sepenuhnya: menyokong akses dua protokol Remoting dan gRPC, sifar kebergantungan pihak ketiga, serta serasi dengan Apache RocketMQ dan pelbagai perkhidmatan baris gilir mesej awan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Pelaksanaan protokol MQTT tanpa kebergantungan pihak ketiga: pakej yang sama menyediakan klien dan Broker, merangkumi versi 3.1 hingga 5.0, dengan kluster, jambatan dan enjin peraturan terbina dalam. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pangkalan data hibrid C# tulen: beroperasi dalam mod terbenam atau berangkaian, dengan satu enjin menggabungkan pangkalan data relasional, siri masa, baris gilir mesej dan storan nilai kunci; menyalin folder sudah cukup untuk sandaran dan migrasi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pemacu ADO.NET MySQL C# tulen tanpa kebergantungan pihak ketiga: meningkatkan daya pemprosesan melalui penulisan kelompok berpaip dan async hujung ke hujung, serta menyokong XCode dan EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pemacu ADO.NET TDengine C# tulen: memilih REST, WebSocket atau RPC asli secara automatik berdasarkan alamat; dua yang pertama tidak memerlukan pustaka dinamik tempatan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pemacu ADO.NET C# tulen tanpa kebergantungan pihak ketiga: satu pakej serasi dengan PrestoDB dan Trino, mengutamakan keserasian dengan XCode serta menyokong EF Core/EF6 baca sahaja. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Teragih** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infrastruktur pembangunan pantas panel pentadbir .NET: hanya dengan mentakrifkan entiti, panel pentadbir dengan kebenaran pengguna dan API standard terus tersedia; SSO, pelayan OAuth dan keupayaan berbilang penyewa terbina dalam. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Kulit hadapan Vue 3 + Element Plus untuk Cube: selepas backend mentakrifkan pengawal dan metadata medan, halaman CRUD siap guna terus diperoleh; menyokong tindih ganti separa dan pemasangan mikro-frontend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Kulit hadapan React 19 + Ant Design 6 untuk Cube: menjana senarai dan borang mengikut metadata medan backend; bersama NewLife.Cube, cukup dengan mengimport pakej untuk memperoleh panel pentadbir yang lengkap. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Menggabungkan pendaftaran dan penemuan, konfigurasi, pemantauan, pelepasan serta gerbang aplikasi teragih dalam satu platform; aplikasi hanya perlu menambah dua baris kod dan setiap nod memasang satu ejen untuk menyertainya. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadualan tugas teragih dan pengiraan data masa nyata .NET tulen: memecahkan tugas besar kepada serpihan selari, mencuba semula secara automatik apabila gagal, dan pihak perniagaan hanya perlu menulis satu Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, Antara Muka & Penglihatan** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Pustaka asas AI sumber terbuka untuk .NET: menggunakan antara muka bersatu IChatClient untuk menyambung 47 pembekal perkhidmatan model, serta menyediakan panggilan fungsi, MCP, multimodal dan keupayaan berbilang agen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Sistem dialog Web standard sumber terbuka dan gerbang AI berasaskan NewLife.AI: menyediakan dialog berbilang model, pengurusan kemahiran dan penggunaan, serta boleh digunakan secara berasingan atau disematkan dalam ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Pustaka asas imej .NET terurus sepenuhnya: mampu melakukan pengekodan dan penyahkodan berbilang format, pemprosesan piksel serta pemaparan 2D tanpa komponen grafik sistem, dan menyokong NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Rangka kerja antara muka rentas platform untuk HMI kawalan industri, papan pemuka pemantauan dan pejabat dalam ekosistem inovasi teknologi domestik: menyediakan pokok antara muka, susun atur, gaya dan penghalaan input secara terurus sepenuhnya, dengan jambatan natif diutamakan dan lukisan kendiri sebagai sandaran. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Pustaka pemahaman visual untuk .NET: menukar piksel menjadi hasil teks, kod bar, objek dan wajah yang boleh dicari serta digunakan untuk membuat keputusan; enjin pengecaman boleh diganti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Pustaka pembelajaran mesin untuk data berjadual dan data aliran .NET: menggunakan empat langkah iaitu pengambilan data, latihan, penyimpanan dan ramalan untuk menjadikan jadual perniagaan sebagai model yang sedia untuk digunakan, serta menggunakan ONNX untuk menggunakan semula hasil latihan luaran. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Perindustrian & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka standard IoT: mentakrifkan antara muka pemacu, model objek dan kontrak pengangkutan yang bersatu, memisahkan platform IoT daripada pemacu perkakasan, serta menyediakan pemacu umum seperti port bersiri, TCP dan HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Pustaka protokol Modbus untuk industri: menyediakan kedua-dua hujung induk dan hamba, merangkumi 19 kod fungsi dan pengangkutan TCP/UDP/RTU/ASCII, serta menyokong pengumpulan kelompok dengan menggabungkan alamat berturutan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Pustaka protokol S7 Siemens: akses terurus sepenuhnya kepada siri S7-200 hingga S7-1500 dan lain-lain, menyokong baca tulis zon DB dan kawasan input/output, dengan simulator PLC terbina dalam serta boleh digunakan sebagai pemacu standard IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Pustaka protokol PLC Omron: menggunakan FINS/TCP, FINS/UDP dan HostLink untuk merangkumi model antara muka rangkaian dan port bersiri, dengan sifar kebergantungan pihak ketiga untuk baca tulis kawasan memori dan pemantauan peranti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Pustaka komunikasi PLC Mitsubishi: menggunakan FxLinks port bersiri serta bingkai Ethernet MC dan SLMP untuk merangkumi siri FX, Q, iQ-R dan lain-lain; terurus sepenuhnya dan tidak bergantung pada pustaka lesen komersial. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pemacu komunikasi PLC Schneider: menghuraikan alamat asli seperti %MW, %M, %I dan %QW berdasarkan Modbus TCP, dengan baca tulis gaya tag dan penukaran jenis automatik yang menyembunyikan butiran protokol. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Pemacu protokol OPC UA dan OPC DA: menyatukan kedua-dua jenis pelayan OPC ke dalam antara muka baca tulis titik IoT, mengembalikan hasil dengan kod kualiti dan cap masa, untuk kawalan proses serta pengumpulan data pembuatan. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Timbunan protokol pengautomatan bangunan BACnet/IP: melaksanakan penemuan peranti, baca tulis sifat, langganan perubahan COV dan pengendalian penggera secara terurus sepenuhnya; menyediakan klien dan pelayan, serta boleh digunakan sebagai pemacu platform IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Timbunan penuh pelayan rangkaian dan aplikasi LoRaWAN: dilaksanakan dalam C# tulen, menyambung gerbang Semtech serta melengkapkan penyertaan rangkaian OTAA/ABP, penjadualan pautan bawah Class A/C dan penyimpanan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT ringan dan gerbang tepi: mengumpul data peranti di arah selatan menggunakan pemacu NewLife.IoT, melaporkan dan menghantar arahan kawalan di arah utara melalui HTTP/MQTT, serta boleh dijadikan perancah untuk platform tersuai. | — |
| **Telematik Kenderaan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Rantaian penuh lokasi dan pemantauan kenderaan JT/T 808: merangkumi tiga versi protokol 2011/2013/2019 dan lebih 70 badan mesej, disertakan gerbang TCP, pengurusan Web dan perkhidmatan penggunaan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol interkoneksi platform standard JT/T 809: menyediakan klien dan pelayan untuk platform pengawalseliaan pengangkutan peringkat atasan dan bawahan, menyokong penyulitan pautan, serta merangkumi tiga versi mesej perniagaan 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protokol video dalam kenderaan JT/T 1078: menghuraikan RTP dan menukar pembungkusan kepada FLV/fMP4, menyediakan capaian TCP/UDP, siaran langsung dan main semula rakaman melalui HTTP/WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Pustaka dokumen pejabat sumber terbuka untuk .NET: membaca dan menulis format Excel, Word, PPT dan PDF secara bersatu dengan sifar kebergantungan luaran, serta menyediakan snapshot struktur dan tampalan berlabuh untuk penyuntingan AI. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Pustaka pemprosesan audio rentas platform untuk .NET: mengutamakan pelaksanaan terurus sepenuhnya untuk pengekodan dan penyahkodan, DSP, prapemprosesan pertuturan serta baca tulis kontena, dengan rantaian isyarat yang boleh digabungkan secara bebas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Pustaka video .NET untuk pemantauan IoT dan media penstriman masa nyata: menyusun pengekodan dan penyahkodan, kontena serta penghantaran strim melalui API peringkat bingkai, merangkumi senario video seperti ONVIF dan GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Menyatukan perkhidmatan geografi Baidu, AMap, Tencent, Tianditu dan lain-lain melalui satu set antara muka IMap, dengan penukaran koordinat dan pemutus litar berbilang kunci terbina dalam; pihak perniagaan boleh menukar pembekal tanpa mengubah kod. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Pustaka geolokasi IPv4 untuk pelayan: mod luar talian menggunakan carian binari memori terpeta untuk mengelakkan pemuatan keseluruhan jadual, mod dalam talian adalah pilihan dan disertai cache, fail data dikemas kini secara automatik. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka cuti China luar talian untuk kehadiran, jadual syif dan pengebilan: carta cuti dan hari bekerja ganti bagi tahun-tahun lepas terbina dalam, boleh mengunjur tahun hadapan, serta disertakan kalendar lunar dan 24 tempoh suria. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Alat & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat luar talian rentas platform untuk pembangun dan operasi: mengintegrasikan penjanaan kod, penyahpepijatan rangkaian dan peranti industri, penyulitan serta penyahsulitan, regex dan pemprosesan teks, dan keupayaan biasa yang lain. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Pustaka kawalan susunan pelaksanaan ujian xUnit: menyokong pelaksanaan mengikut susunan kod sumber dan penetapan keutamaan melalui atribut TestOrder, supaya kes ujian yang mempunyai kebergantungan urutan berjalan seperti dijangka. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Hos pelayan proksi: menghoskan pemajuan port NAT serta proksi hadapan dan belakang HTTP secara serentak dalam satu proses; boleh dipasang sebagai perkhidmatan sistem, menyokong kemas kini panas konfigurasi dan NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Platform Git terhos sendiri sedia guna: menyokong repositori awam dan persendirian serta kebenaran dua peringkat iaitu pasukan dan individu, dengan pelayaran kod, semakan Blame dan audit operasi terbina dalam. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Pemasang runtime .NET yang boleh dilancarkan daripada hos versi lama: memilih versi LTS/STS secara automatik mengikut sistem dan memasangnya secara senyap, merangkumi Windows dan Linux yang lebih lama. | — |

> Lencana mengambil pakej NuGet utama setiap projek; OPC memaparkan pakej UA dan DA secara selari, manakala pakej tema, pakej sambungan dan pakej satelit lain boleh dilihat pada halaman NuGet masing-masing. Komponen lain yang tidak tersenarai dalam jadual (sambungan Office, pelbagai pemacu protokol, kulit dan sebagainya) boleh didapati di [organisasi NewLifeX](https://github.com/NewLifeX) dan [newlifex.com](https://newlifex.com).

## Pasukan

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Pasukan NewLife ditubuhkan pada 2002 dan telah lebih dua puluh tahun menumpukan perhatian kepada ekosistem teknologi .NET, IoT dan AI. Pasukan ini menerajui hampir 100 projek sumber terbuka (48 projek utama disenaraikan dalam peta ekosistem) serta menjadikan “ilmu tiada peringkat, yang menguasai menjadi guru” sebagai pegangan.

Projek sumber terbuka merangkumi industri seperti tenaga elektrik, logistik dan penghantaran, penjagaan kesihatan, elektronik automotif, kawalan industri, pendidikan, e-dagang rentas sempadan, pengurusan perusahaan, internet, data besar dan inovasi teknologi domestik, serta menyediakan penyelesaian bersepadu perkakasan dan perisian untuk industri-industri tersebut.

Komponen sumber terbuka telah dimuat turun secara kumulatif <!--nuget-total:start-->6.97M<!--nuget-total:end--> kali daripada NuGet (skop seluruh ekosistem, setakat 2026-12).

Laman web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Akaun Rasmi WeChat: 智能大石头 (imbas untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lesen

MIT © NewLife. Penggunaan komersial dan pembangunan semula dialu-alukan.
