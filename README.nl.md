# NewLife.Remoting — Uniform raamwerk voor remoting (RPC + HTTP + WebSocket + SRMP)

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

NewLife.Remoting is de uniforme remoting-infrastructuur van de NewLife-stack en wordt geleverd als twee NuGet-pakketten:

| Pakket | Rol | Omvang |
|:---|:-----|:------|
| **NewLife.Remoting** | Kerncommunicatiebibliotheek | RPC-client/server, protocol-codecs, verbindingsbeheer, streaming-aanroepen, client-basisklassen, commandodispatch-pijplijn, automatische updates |
| **NewLife.Remoting.Extensions** | Uitbreidingsbibliotheek | Controller-basisklassen voor de server, minimal-API-host, apparaatbeheerdiensten, tokenauthenticatie, commando-responsbus |

Bron: https://github.com/NewLifeX/NewLife.Remoting  
> NuGet: `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ Deze vertaling kan verouderd zijn; het [Engelse README](README.md) is leidend.

## Documentatie-index

| Document | Beschrijving |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | Vereisten: visie, kerndoelen, functionele vereisten (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | Architectuur: gelaagdheid, ontwerp van kernmodules, geheugenbeheer, teststrategie, ontwerpbeslissingen |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | Serverarchitectuur: servicelaag, kernprocessen (login/registreren/logout/heartbeat/upgrade/uploaden van gebeurtenissen/pushen van commando's), levenscyclus van online sessies, clusterimplementatie |
| [Doc/功能清单.md](Doc/功能清单.md) | Functieoverzicht: status, lopende punten en backlog (release-TODO's / openstaande fixes) |
| [Doc/竞品分析.md](Doc/竞品分析.md) | Concurrentieanalyse: vergelijking van RPC-frameworks + matrix voor IoT-commandopush |
| [Doc/SRMP.MD](Doc/SRMP.MD) | Specificatie van het SRMP-protocol |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | Zero-copy-geheugenbeheer |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | End-to-end ontwerp van automatische updates |
| [Doc/重试策略.md](Doc/重试策略.md) | Herhaalbeleid: `IRetryPolicy` en voorbeelden van exponentiële backoff |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | Bereik van NativeAOT-ondersteuning, <!--aot-scenarios:start-->23<!--aot-scenarios:end--> geverifieerde scenario's (smoke <!--aot-smoke:start-->23/23<!--aot-smoke:end-->), richtlijnen voor downstream en bekende beperkingen |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | Engelse runtimemeldingen, `Locales/*.yml`-tabellen en integratiehandleiding voor `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | Sorteerregels, generatorscripts en CI-gate voor de 11 README-talen |

---

## Hoogtepunten

| Mogelijkheid | Beschrijving |
|:---------|------|
| **RPC-kern** | SRMP-protocol, JSON-/binaire codecs, request-pijplijn, client/server, verbindingsbeheer voor clusters, doorgeven van metadata, herhaalbeleid, volledig asynchroon serverpad, TraceId-tracing van de aanroepketen |
| **STRM-streaming** | Serverstreaming: `IAsyncEnumerable<T>` wordt item voor item gepusht via SRMP en SSE |
| **CLNT-clientbasis** | Login/heartbeat/upgrade/commando/gebeurtenis op één plek, automatische omschakeling tussen WS- en SSE-kanalen |
| **UPGD-auto-update** | Detecteren → downloaden → verifiëren → uitpakken → overschrijven → herstarten |
| **SRV-serverbasis** | ApiController/BaseController/BaseDeviceController, TokenService, IDeviceService; hetzelfde endpointprotocol heeft zowel een MVC- als een minimal-API-host (spiegelbeeldige implementaties, door tests geborgd) |
| **CMD-commandopush** | SessionManager + broadcast via de eventbus + WS/SSE/Ping-kanalen |
| **L10N-lokalisatie** | Runtimemeldingen gebruiken Engels als brontekst; `Locales/*.yml` bevat 31 ingebouwde talen (waaronder Vereenvoudigd en Traditioneel Chinees), ontbrekende vermeldingen vallen terug op Engels; geen ResourceManager of satellietassemblies |
| **AOT-ondersteuning** | Permanente AOT-analyse vanaf net8.0 (0 waarschuwingen in de kernbibliotheek en Extensions) + eigen source-generator (dispatchtabel voor acties, streampompen, behoud van signatuurtypen); NativeAOT geverifieerd voor <!--aot-scenarios:start-->23<!--aot-scenarios:end--> kernscenario's, 11 scenario's van de minimal-API-host en 6 XCode-apparaatscenario's (zie AOT-document §8) |

## Snelstart

**Vijf regels op de server, vijf op de client en RPC werkt:**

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

## Prestaties

| Kenmerk | Typerend | Piek in het laboratorium |
|:----|:------:|:--------:|
| Langdurige TCP-verbindingen | 10.000 | 4.000.000 |
| RPC-doorvoer | 100.000 TPS | 455.000 msg/s |
| Latentie per RPC | ~41 μs | — |
| Ondersteunde frameworks | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (afgestemd op NewLife.Core v12; NativeAOT vanaf net8.0) |

## Upgraden naar v4

v4 is afgestemd op NewLife.Core v12 en wijzigt de netwerklaag. Vóór de upgrade:

- **Dubbele poorten**: de hoofdpoort bedient alleen SRMP; stel `HttpPort` expliciet in om HTTP in te schakelen (standaard uitgeschakeld).
- **Geen SRMP over WebSocket**: adressen met `ws://`/`wss://` werpen nu `NotSupportedException` op; gebruik `tcp://`/`udp://` voor SRMP en `http(s)://` voor HTTP-aanroepen.
- **Codectypen verwijderd**: `WsClient`, `HttpCodec`, `WebSocketClientCodec`, `WebSocketServerCodec` en de frame-methoden van `HttpMessage` zijn verdwenen; HTTP wordt afgehandeld door de Core-`HttpServer`, en aangepaste framing implementeert `IMessageCodec`.
- **Engelse berichtsleutels**: runtimemeldingen gebruiken de Engelse brontekst als sleutels; vergelijk op `ApiCode` of foutcodes in plaats van op gelokaliseerde tekst.
- **Doelframeworks**: net5.0/net7.0/net9.0-assets worden niet meer geleverd; NuGet valt automatisch terug op het dichtstbijzijnde ondersteunde framework.

Zie [ChangeLog.md](ChangeLog.md) voor de volledige lijst.

---
## Samenwerking met andere NewLife-componenten

| Component | Toegevoegde waarde |
| ---- | -------- |
| NewLife.Core | Logboekregistratie, configuratie, serialisatie, lokalisatie, objectpooling, TimerX, performancetracing |
| NewLife.Net | Hoogperformante netwerkstack, WebSocket/codecs, hergebruik van poorten |
| NewLife.Redis | Gedistribueerde cache / berichtenwachtrij voor gedeelde sessies of fan-out van pushes |
| Stardust | Knooppuntregistratie, configuratiecentrum, APM, releasecentrum; kan ApiServer-knooppunten hosten |
| AntJob | Taakplanning en gedistribueerd rekenen via ClientBase |
| NewLife.MQTT / Modbus / IoT | Apparaatprotocollen verzamelen en via Remoting upstream rapporteren |

## Bijdragen en feedback

Bijdragen zijn welkom: bugmeldingen, performance-PR's, nieuwe protocol-codecs, controllervoorbeelden, documentatie en nieuwe vertalingen.
Vermeld bij het openen van een issue: runtimeomgeving, doelframework, minimale reproductie en een fragment uit de logboeken.

---
## Ecosysteemkaart

NewLife is een gelaagd ecosysteem van onafhankelijk geversioneerde open-sourceprojecten. De onderstaande kaart wordt woordelijk gedeeld door elke NewLife-repository; elk project linkt naar zijn repository en zijn primaire NuGet-pakket.

| Project | Wat het doet | Downloads |
| --- | --- | --- |
| **Fundament** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logboekregistratie, configuratie, caching, netwerken, serialisatie, planning en APM-tracing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Data-middleware: enkele tabellen op de schaal van tientallen miljarden rijen, automatische sharding, lees-/schrijfsplitsing, meer dan 10 databases. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Hoogperformante netwerkbibliotheek: 1,77 miljoen pps / 14,5 Gbps op één machine (TCP 1KB, 2026-10), 4 miljoen langdurige TCP-verbindingen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Protocolcommunicatie en RPC-framework voor client/server-toepassingen en IoT-apparaten. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Installeert .NET-toepassingen als OS-daemons: Windows-services en Linux-systemd. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | `dotnet new`-projectsjablonen voor console-, web-, API-, service-, data- en IoT-projecten. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data en messaging** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Redis-client met latentie in microseconden, miljoenen bewerkingen per seconde en ingebouwde berichtenwachtrijen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Volledig beheerde RocketMQ-client voor Apache RocketMQ en Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT-client en -server, inclusief connectiviteit met Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Hybride database in C#: ingebed of via het netwerk, relationeel, tijdreeksen, berichtenwachtrij en KV in één. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | MySql-stuurprogramma en hulplaag bovenop de NewLife-gegevensstack. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Volledig beheerd TDengine ADO.NET-stuurprogramma met REST-, WebSocket- en native RPC-transport, zonder native afhankelijkheden. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Zuiver C# ADO.NET-stuurprogramma voor Presto/Trino zonder afhankelijkheden van derden, met XCode-ORM-integratie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web en gedistribueerd** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Snel framework voor beheerplatforms: machtigingen, SSO, OAuth-server en CRUD-scaffolding. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Ontkoppeld front-endvoorbeeld voor Cube: WebAPI-backend met Swagger plus React-, Vue- en Blazor-clients. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Gedistribueerd serviceplatform: knooppuntbeheer, APM, configuratiecentrum, registry en releasecentrum. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform voor gedistribueerde taken en realtime gegevensplanning met sharding, herhalingen en backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI en vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Uniforme client voor 46 LLM-aanbieders plus ChatAI, een direct bruikbare webchattoepassing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Volledig beheerde imaging-basis: pixelmodel, codec-contracten, tekenen en metadata zonder native afhankelijkheden. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Vision-algoritmen: OCR, barcodes, objectdetectie en gezichtsherkenning bovenop NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Tabelgebaseerd machine learning voor .NET: zet databasetabellen en Excel-bladen om in inzetbare voorspellings- en classificatiemodellen. | — |
| **Industrie en IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT-standaardbibliotheek met protocolcontracten en apparaatabstracties. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Modbus TCP/RTU/ASCII-implementatie bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Siemens-PLC-protocol bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Omron-PLC-protocol bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Mitsubishi Melsec-PLC-protocol bovenop NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Communicatiestuurprogramma voor Schneider-PLC's, gebouwd op Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC-client voor industriële gegevenstoegang. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet-protocolstack voor gebouwautomatisering. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | LoRaWAN-protocol met laag energieverbruik voor IoT-verbindingen over lange afstand. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Lichtgewicht open-source-IoT-platform met gateway- en apparaatbeheer. | — |
| **Voertuigtelemetrie** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808-protocol voor voertuigpositionering: meer dan 70 berichtlichamen, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809-platform-naar-platformprotocol voor vervoersautoriteiten. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078-voertuigvideo: RTP-parsing, FLV/fMP4-remuxing en live streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Domeincomponenten** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Eén pakket voor Excel, Word, PPT, PDF en meer dan 15 documentindelingen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Platformonafhankelijke audio: codecs, apparaat-I/O, DSP, containers en streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Videocodecs, containerindelingen, frameverwerking en streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Uniforme interface voor Baidu, AMap, Tencent en Tianditu met geocodering en coördinatenconversie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | IPv4-geolocatie met een offline memory-mapped database en een online-API als terugvaloptie. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Bibliotheek voor het herkennen van Chinese feestdagen en compensatiewerkdagen, met ingebouwde jaarlijkse gegevens en ondersteuning voor maanfeesten, volledig offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Hulpmiddelen en producten** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Ontwikkelaarstoolbox: netwerk, seriële poort, crypto, regex, Modbus en MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Uitbreidingen voor unit-tests: testbasisklassen, datagestuurde tests en hulpmiddelen voor dependency injection. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Zelf gehost Git-systeem voor broncodebeheer. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installeert automatisch de juiste .NET-runtime wanneer het vanuit een oudere host wordt gestart. | — |

> Badges tonen het primaire pakket van elk project; thema-, extensie- en satellietpakketten staan op de bijbehorende NuGet-pagina's. De meer dan 30 pakketten die hier niet zijn vermeld (FTP, Office-extensies, protocolstuurprogramma's en meer) zijn beschikbaar binnen de [NewLifeX-organisatie](https://github.com/NewLifeX) en op [newlifex.com](https://newlifex.com).

---
## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Het NewLife-team is opgericht in 2002 en werkt al meer dan twee decennia aan het .NET- en IoT-ecosysteem. Het onderhoudt bijna 100 open-sourceprojecten (waarvan 44 kernprojecten in deze kaart) en levert geïntegreerde software- en hardwareoplossingen voor de energie-, logistiek-, gezondheidszorg-, industriële automatiserings- en internetsector. Ons motto is “leren kent geen anciënniteit — beheersing verdient respect”.

De open-sourcecomponenten zijn <!--nuget-total:start-->6.48M<!--nuget-total:end--> keer gedownload van NuGet (ecosysteembreed, stand 2026-10).

Website: https://newlifex.com · Open-sourceorganisatie: https://github.com/NewLifeX

<details>
<summary>WeChat-officieel account: 智能大石头 (scan om te volgen)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

---
## Licentie

MIT © NewLife. Commercieel gebruik en secundaire ontwikkeling zijn van harte welkom.
