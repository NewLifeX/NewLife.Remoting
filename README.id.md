# NewLife.Remoting — Kerangka Remoting Terpadu (RPC + HTTP + WebSocket + SRMP)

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

NewLife.Remoting adalah infrastruktur remoting terpadu dari tumpukan NewLife, diterbitkan sebagai dua paket NuGet:

| Paket | Peran | Cakupan |
|:---|:-----|:------|
| **NewLife.Remoting** | Pustaka komunikasi inti | Klien/server RPC, codec protokol, manajemen koneksi, panggilan streaming, kelas dasar klien, pipeline pengiriman perintah, pembaruan otomatis |
| **NewLife.Remoting.Extensions** | Pustaka ekstensi | Kelas dasar controller server, host minimal API, layanan manajemen perangkat, autentikasi token, bus respons perintah |

Sumber: https://github.com/NewLifeX/NewLife.Remoting  
> NuGet: `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ Terjemahan ini mungkin sudah usang; versi acuannya adalah [English README](README.md).

## Indeks Dokumentasi

| Dokumen | Deskripsi |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | Kebutuhan: visi, tujuan inti, kebutuhan fungsional (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | Arsitektur: pelapisan, desain modul inti, manajemen memori, strategi pengujian, keputusan desain |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | Arsitektur server: lapisan layanan, alur inti (login/registrasi/logout/heartbeat/pembaruan/unggah peristiwa/push perintah), siklus hidup sesi online, penyebaran klaster |
| [Doc/功能清单.md](Doc/功能清单.md) | Pelacakan fitur: status, item yang sedang dikerjakan, dan backlog (TODO rilis / perbaikan tertunda) |
| [Doc/竞品分析.md](Doc/竞品分析.md) | Analisis pesaing: perbandingan kerangka RPC + matriks push perintah IoT |
| [Doc/SRMP.MD](Doc/SRMP.MD) | Spesifikasi protokol SRMP |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | Manajemen memori zero-copy |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | Desain pembaruan otomatis menyeluruh |
| [Doc/重试策略.md](Doc/重试策略.md) | Kebijakan percobaan ulang: `IRetryPolicy` dan contoh backoff eksponensial |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | Cakupan NativeAOT, <!--aot-scenarios:start-->23<!--aot-scenarios:end--> skenario terverifikasi (smoke <!--aot-smoke:start-->23/23<!--aot-smoke:end-->), panduan penerapan di hilir, dan batasan yang diketahui |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | Pesan runtime berbahasa Inggris, tabel `Locales/*.yml`, dan panduan integrasi `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | Aturan pengurutan, skrip generator, dan gerbang CI untuk 11 bahasa README |

---

## Sorotan

| Kemampuan | Deskripsi |
|:---------|------|
| **Inti RPC** | Protokol SRMP, codec JSON/biner, pipeline permintaan, klien/server, manajemen koneksi klaster, propagasi metadata, kebijakan pengulangan, jalur server sepenuhnya asinkron, tracing rantai panggilan TraceId |
| **Streaming STRM** | Streaming server: `IAsyncEnumerable<T>` dikirim item demi item melalui SRMP dan SSE |
| **Basis klien CLNT** | Login/heartbeat/pembaruan/perintah/peristiwa dalam satu tempat, peralihan saluran WS/SSE otomatis |
| **Pembaruan otomatis UPGD** | Deteksi → unduh → verifikasi → ekstrak → timpa → mulai ulang |
| **Basis server SRV** | ApiController/BaseController/BaseDeviceController, TokenService, IDeviceService; protokol endpoint yang sama tersedia sebagai host MVC dan minimal API (implementasi kembar yang dikunci oleh pengujian) |
| **Push perintah CMD** | SessionManager + broadcast bus peristiwa + saluran WS/SSE/Ping |
| **Lokalisasi L10N** | Pesan runtime memakai bahasa Inggris sebagai teks sumber; `Locales/*.yml` menyertakan 31 bahasa bawaan (termasuk Tionghoa Sederhana dan Tradisional), entri yang tidak ditemukan akan kembali ke bahasa Inggris; tanpa ResourceManager atau assembly satelit |
| **Dukungan AOT** | Analisis AOT selalu aktif untuk net8.0+ (0 peringatan di pustaka inti dan Extensions) + source generator internal (tabel dispatch aksi, stream pump, pelestarian tipe tanda tangan); NativeAOT terverifikasi untuk <!--aot-scenarios:start-->23<!--aot-scenarios:end--> skenario inti, 11 skenario host minimal API, dan 6 skenario layanan perangkat XCode (lihat dokumen AOT §8) |

## Mulai Cepat

**Lima baris di server, lima baris di klien — RPC langsung berjalan:**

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

## Performa

| Metrik | Tipikal | Puncak di lab |
|:----|:------:|:--------:|
| Koneksi TCP berumur panjang | 10.000 | 4.000.000 |
| Throughput RPC | 100.000 TPS | 455.000 msg/s |
| Latensi per RPC | ~41 μs | — |
| Dukungan target framework | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (selaras dengan NewLife.Core v12; NativeAOT pada net8.0+) |

## Peningkatan ke v4

v4 selaras dengan NewLife.Core v12 dan mengubah pelapisan jaringan. Sebelum meningkatkan:

- **Dua port**: port utama hanya melayani SRMP; setel `HttpPort` secara eksplisit untuk mengaktifkan HTTP (nonaktif secara bawaan).
- **Tanpa SRMP melalui WebSocket**: alamat `ws://`/`wss://` kini memunculkan `NotSupportedException`; gunakan `tcp://`/`udp://` untuk SRMP dan `http(s)://` untuk panggilan HTTP.
- **Tipe codec dihapus**: `WsClient`, `HttpCodec`, `WebSocketClientCodec`, `WebSocketServerCodec`, dan metode frame `HttpMessage` sudah tidak ada; HTTP ditangani oleh `HttpServer` di Core, sedangkan framing kustom harus mengimplementasikan `IMessageCodec`.
- **Kunci pesan berbahasa Inggris**: pesan runtime memakai teks sumber bahasa Inggris sebagai kunci lokal; cocokkan `ApiCode` atau kode kesalahan, bukan teks yang sudah dilokalkan.
- **Target framework**: aset net5.0/net7.0/net9.0 tidak lagi disertakan; NuGet otomatis beralih ke framework terdekat yang didukung.

Lihat [ChangeLog.md](ChangeLog.md) untuk daftar lengkapnya.

---

## Integrasi dengan Komponen NewLife Lain

| Komponen | Manfaat |
| ---- | -------- |
| NewLife.Core | Logging, konfigurasi, serialisasi, lokalisasi, object pool, TimerX, tracing performa |
| NewLife.Net | Tumpukan jaringan berperforma tinggi, WebSocket/codec, penggunaan ulang port |
| NewLife.Redis | Cache terdistribusi / antrean pesan untuk sesi bersama atau fan-out push |
| Stardust | Registrasi node, pusat konfigurasi, APM, pusat rilis; dapat menjalankan node ApiServer |
| AntJob | Penjadwalan tugas dan komputasi terdistribusi melalui ClientBase |
| NewLife.MQTT / Modbus / IoT | Mengumpulkan protokol perangkat dan melaporkannya ke hulu melalui Remoting |

## Kontribusi dan Umpan Balik

Kontribusi sangat diterima: laporan bug, PR performa, codec protokol baru, contoh controller, dokumentasi, dan terjemahan baru.
Saat membuka issue, sertakan: lingkungan runtime, target framework, reproduksi minimal, dan kutipan log.

---

## Peta Ekosistem

Ekosistem NewLife disusun berlapis berdasarkan dependensi; setiap proyek memiliki versi dan jadwal rilis yang independen. Peta di bawah ini sama persis di semua repositori NewLife; setiap proyek menautkan ke repositori kode dan paket NuGet yang sesuai.

| Proyek | Fungsinya | Unduhan |
| --- | --- | --- |
| **Fondasi** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Pustaka inti fondasi ekosistem NewLife: menyatukan logging, konfigurasi, caching, jaringan, serialisasi, penjadwalan, dan tracing APM, dengan performa tinggi serta alokasi rendah. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data .NET berperforma tinggi: mendukung tabel tunggal berskala puluhan miliar baris melalui cache bertingkat, sharding tabel dan basis data otomatis, serta kueri bertipe kuat; kompatibel dengan puluhan basis data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka komunikasi jaringan .NET berperforma tinggi yang mendukung protokol TCP/UDP dan SRMP, dengan hasil pengukuran pada satu mesin sebesar 1,77 juta pps dan 4 juta koneksi berumur panjang. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Kerangka komunikasi jarak jauh .NET yang terpadu: menangani RPC, push streaming, pengiriman perintah perangkat, dan pembaruan otomatis melalui SRMP, HTTP, dan WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Kerangka layanan lintas platform untuk aplikasi .NET yang berjalan lama: memasang program sebagai layanan sistem serta menyediakan operasi mulai dan berhenti, pemantauan, restart, dan pemulihan mandiri secara terpadu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Kumpulan templat dotnet new untuk proyek NewLife: mencakup panel admin, WebApi, lapisan data, tugas latar belakang, daemon sistem, dan layanan jaringan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Penyimpanan Data & Pesan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis .NET berperforma tinggi: latensi mikrodetik, connection pool dan antrean pesan bawaan, serta mendukung Redis di Alibaba Cloud, Tencent Cloud, dan Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ .NET yang sepenuhnya managed: mendukung akses melalui protokol Remoting dan gRPC, tanpa dependensi pihak ketiga, serta kompatibel dengan Apache RocketMQ dan berbagai layanan antrean pesan cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implementasi protokol MQTT tanpa dependensi pihak ketiga: satu paket menyediakan klien dan broker, mencakup versi 3.1 hingga 5.0, dengan klaster, bridge, dan mesin aturan bawaan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Basis data hibrida berbasis C# murni: berjalan dalam mode tertanam atau jaringan, dengan satu mesin yang menyatukan penyimpanan relasional, deret waktu, antrean pesan, dan key-value; backup serta migrasi cukup dengan menyalin folder. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver MySQL ADO.NET berbasis C# murni tanpa dependensi pihak ketiga: meningkatkan throughput melalui penulisan batch berpipeline dan asinkron menyeluruh, serta mendukung XCode dan EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver TDengine ADO.NET berbasis C# murni: memilih REST, WebSocket, atau RPC native secara otomatis berdasarkan alamat; dua protokol pertama tidak memerlukan pustaka dinamis lokal. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET berbasis C# murni tanpa dependensi pihak ketiga: satu paket kompatibel dengan PrestoDB dan Trino, mengutamakan XCode, serta mendukung EF Core/EF6 mode baca-saja. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Terdistribusi** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infrastruktur dasar pengembangan panel admin cepat untuk .NET: cukup mendefinisikan entitas untuk memperoleh panel admin dengan izin pengguna dan API standar, lengkap dengan SSO, server OAuth, dan kemampuan multi-tenant bawaan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Skin front-end Cube berbasis Vue 3 + Element Plus: setelah backend mendefinisikan controller dan metadata bidang, halaman CRUD siap pakai langsung tersedia; mendukung override parsial dan perakitan micro-frontend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Skin front-end Cube berbasis React 19 + Ant Design 6: menghasilkan daftar dan formulir dari metadata bidang backend; cukup mereferensikan paket bersama NewLife.Cube untuk mendapatkan panel admin lengkap. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Menyatukan registrasi dan penemuan layanan, konfigurasi, pemantauan, rilis, dan gateway aplikasi terdistribusi dalam satu platform; aplikasi cukup menambahkan dua baris kode dan memasang satu agen di setiap node untuk terhubung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadwalan tugas terdistribusi dan komputasi data real-time berbasis .NET murni: memecah tugas besar menjadi shard paralel, otomatis mencoba ulang saat gagal, dan bisnis cukup menulis satu Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI, Antarmuka & Visi** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Pustaka dasar AI sumber terbuka untuk .NET: terhubung ke 47 penyedia layanan model melalui antarmuka IChatClient yang terpadu, serta menyediakan pemanggilan fungsi, MCP, multimodal, dan kemampuan multi-agen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Sistem percakapan Web standar sumber terbuka dan gateway AI yang dibangun di atas NewLife.AI: menyediakan percakapan multimodel, pengelolaan skill dan penggunaan, serta dapat diterapkan secara mandiri atau disematkan ke ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Pustaka dasar pencitraan .NET yang sepenuhnya managed: dapat melakukan encode/decode berbagai format, pemrosesan piksel, dan rendering 2D tanpa komponen grafis sistem, serta mendukung NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Kerangka antarmuka lintas platform untuk HMI kontrol industri, panel pemantauan, dan perkantoran berbasis inovasi teknologi informasi domestik: menyediakan pohon antarmuka, tata letak, gaya, dan perutean input dalam implementasi managed sepenuhnya, mengutamakan jembatan native dan menggunakan penggambaran sendiri sebagai cadangan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Pustaka pemahaman visual untuk .NET: mengubah piksel menjadi hasil teks, kode batang, objek, dan wajah yang dapat dicari serta dijadikan dasar keputusan, dengan mesin pengenalan yang dapat diganti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Pustaka pembelajaran mesin untuk data tabular dan data streaming di .NET: mengubah tabel bisnis menjadi model siap diterapkan melalui empat langkah, yaitu ambil data, latih, simpan, dan prediksi, serta menggunakan kembali hasil pelatihan eksternal melalui ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industri & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka standar IoT: mendefinisikan antarmuka driver, model perangkat, dan kontrak transport yang terpadu, memisahkan platform IoT dari driver perangkat keras, serta menyediakan driver umum seperti serial, TCP, dan HTTP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Pustaka protokol Modbus untuk lapangan industri: menyediakan sisi master dan slave, mencakup 19 kode fungsi dan transport TCP/UDP/RTU/ASCII, serta mendukung akuisisi batch dengan menggabungkan alamat berurutan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Pustaka protokol Siemens S7: mengakses seri S7-200 hingga S7-1500 dan lainnya secara sepenuhnya managed, mendukung baca/tulis DB dan area input/output, dengan simulator PLC bawaan, serta dapat digunakan sebagai driver standar IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Pustaka protokol PLC Omron: mendukung FINS/TCP, FINS/UDP, dan HostLink untuk model jaringan maupun serial; tanpa dependensi pihak ketiga, menyediakan baca/tulis area memori dan pemantauan perangkat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Pustaka komunikasi PLC Mitsubishi: menggunakan FxLinks serial serta frame Ethernet MC dan SLMP untuk mencakup seri FX, Q, iQ-R, dan lainnya; sepenuhnya managed dan tidak bergantung pada pustaka berlisensi komersial. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver komunikasi PLC Schneider: berbasis Modbus TCP, mengurai alamat native seperti %MW, %M, %I, dan %QW; baca/tulis bergaya tag dan konversi tipe otomatis menyembunyikan detail protokol. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Driver protokol OPC UA dan OPC DA: menyatukan kedua jenis server OPC ke dalam antarmuka baca/tulis tag IoT yang terpadu, mengembalikan hasil dengan kode kualitas dan stempel waktu untuk kontrol proses dan akuisisi data manufaktur. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Tumpukan protokol otomasi gedung BACnet/IP: implementasi sepenuhnya managed untuk penemuan perangkat, baca/tulis properti, langganan perubahan COV, dan penanganan alarm; tersedia klien dan server serta dapat digunakan sebagai driver platform IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Tumpukan lengkap server jaringan dan aplikasi LoRaWAN: diimplementasikan dalam C# murni, terhubung ke gateway Semtech, serta menangani join jaringan OTAA/ABP, penjadwalan downlink Class A/C, dan persistensi data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT ringan dan gateway edge: sisi southbound mengumpulkan data perangkat melalui driver NewLife.IoT, sedangkan sisi northbound melaporkan data dan mengirimkan kontrol melalui HTTP/MQTT; dapat dijadikan kerangka untuk platform kustom. | — |
| **Telematika Kendaraan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Rantai lengkap penentuan posisi dan pemantauan kendaraan JT/T 808: mencakup protokol versi 2011/2013/2019 dan 70+ badan pesan, dilengkapi gateway TCP, manajemen Web, serta layanan konsumsi data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol interkoneksi platform standar JT/T 809: menyediakan klien dan server untuk platform pengawasan transportasi tingkat atas dan bawah, mendukung enkripsi tautan, serta mencakup pesan bisnis versi 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protokol video dalam kendaraan JT/T 1078: mengurai RTP dan melakukan remuxing ke FLV/fMP4, menyediakan akses TCP/UDP, siaran langsung HTTP/WebSocket, dan pemutaran ulang rekaman. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Pustaka dokumen kantor sumber terbuka untuk .NET: membaca dan menulis format Excel, Word, PPT, PDF, dan lainnya secara terpadu tanpa dependensi eksternal, serta menyediakan snapshot struktur dan patch anchor untuk penyuntingan oleh AI. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Pustaka pemrosesan audio lintas platform untuk .NET: mengutamakan implementasi sepenuhnya managed untuk codec, DSP, pemrosesan awal suara, serta baca/tulis kontainer, dengan rantai sinyal yang dapat dikombinasikan secara bebas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Pustaka video .NET untuk pemantauan IoT dan media streaming real-time: menyusun codec, kontainer, dan pengiriman stream melalui API tingkat frame, mencakup skenario video seperti ONVIF dan GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Menyatukan layanan geografis seperti Baidu, AMap, Tencent, dan Tianditu melalui satu antarmuka IMap, dengan konversi koordinat timbal balik dan pemutus sirkuit multi-key bawaan; bisnis dapat berganti vendor tanpa mengubah kode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Pustaka geolokasi IPv4 untuk sisi server: mode offline menggunakan pencarian biner atas data memory-mapped agar seluruh tabel tidak perlu dimuat, mode online tersedia sebagai opsi dengan cache, dan berkas data diperbarui secara otomatis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka hari libur Tiongkok offline untuk absensi, penjadwalan kerja, dan perhitungan biaya: memuat jadwal libur dan hari kerja pengganti untuk berbagai tahun, dapat digunakan untuk memperkirakan tahun-tahun mendatang, serta dilengkapi kalender lunar dan 24 solar terms. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Perkakas & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak perangkat lintas platform offline untuk pengembang dan operasi: mengintegrasikan pembuatan kode, debugging jaringan dan perangkat industri, enkripsi/dekripsi, regex, pemrosesan teks, dan kemampuan umum lainnya. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Pustaka pengendali urutan eksekusi pengujian xUnit: mendukung eksekusi sesuai urutan kode sumber atau penentuan prioritas melalui atribut TestOrder, sehingga kasus uji yang memiliki ketergantungan urutan berjalan sesuai harapan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host server proxy: satu proses menghosting penerusan port NAT serta proxy HTTP maju dan balik secara bersamaan; dapat dipasang sebagai layanan sistem, mendukung hot reload konfigurasi dan NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Platform Git yang dihosting sendiri dan siap pakai: mendukung repositori publik dan privat dengan izin dua tingkat untuk tim dan perorangan, serta dilengkapi penelusuran kode, peninjauan Blame, dan audit operasi bawaan. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Penginstal runtime .NET yang dapat dijalankan dari host versi lama: memilih versi LTS/STS secara otomatis sesuai sistem dan memasangnya secara senyap, mencakup Windows dan Linux versi lama. | — |

> Lencana menampilkan paket NuGet utama setiap proyek; OPC menampilkan paket UA dan DA secara berdampingan, sedangkan paket tema, ekstensi, dan satelit lainnya tersedia di halaman NuGet masing-masing. Komponen lain yang tidak tercantum dalam tabel (ekstensi Office, berbagai driver protokol, skin, dan lainnya) tersedia di [Organisasi NewLifeX](https://github.com/NewLifeX) dan [newlifex.com](https://newlifex.com).

## Tim

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Tim NewLife didirikan pada tahun 2002 dan selama lebih dari dua dekade berfokus pada ekosistem teknologi .NET, IoT, dan AI. Tim ini memimpin hampir 100 proyek sumber terbuka (peta ekosistem mencakup 48 proyek utama) dan menjunjung semboyan "belajar tidak mengenal senioritas — penguasaan yang mendatangkan rasa hormat".

Proyek sumber terbuka mencakup sektor ketenagalistrikan, logistik dan pengiriman ekspres, kesehatan, elektronik otomotif, kontrol industri, pendidikan, e-commerce lintas negara, manajemen perusahaan, internet, data besar, dan inovasi teknologi informasi domestik, serta menyediakan solusi terpadu perangkat lunak dan perangkat keras bagi sektor-sektor tersebut.

Komponen sumber terbuka telah diunduh <!--nuget-total:start-->6.97M<!--nuget-total:end--> kali dari NuGet (seluruh ekosistem, per 2026-12).

Situs web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Akun Resmi WeChat: 智能大石头 (pindai untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lisensi

MIT © NewLife. Penggunaan komersial dan pengembangan lebih lanjut dipersilakan.
