# NewLife.Remoting — Framework di remoting unificato (RPC + HTTP + WebSocket + SRMP)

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

NewLife.Remoting è l'infrastruttura di remoting unificata dello stack NewLife, distribuita come due pacchetti NuGet:

| Pacchetto | Ruolo | Copertura |
|:---|:-----|:------|
| **NewLife.Remoting** | Libreria di comunicazione principale | RPC client/server, codec di protocollo, gestione delle connessioni, chiamate in streaming, classi base client, pipeline di dispatch dei comandi, aggiornamento automatico |
| **NewLife.Remoting.Extensions** | Libreria di estensione | Classi base per i controller server, host minimal API, servizi di gestione dei dispositivi, autenticazione tramite token, bus delle risposte ai comandi |

Codice sorgente: https://github.com/NewLifeX/NewLife.Remoting  
> NuGet: `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ Questa traduzione potrebbe essere obsoleta; la versione di riferimento è il [README inglese](README.md).

## Indice della documentazione

| Documento | Descrizione |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | Requisiti: visione, obiettivi principali, requisiti funzionali (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | Architettura: stratificazione, progettazione dei moduli principali, gestione della memoria, strategia di test, decisioni di progetto |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | Architettura del servizio lato server: livello dei servizi, flussi principali (login/registrazione/logout/heartbeat/aggiornamento/caricamento eventi/push dei comandi), ciclo di vita delle sessioni online, distribuzione in cluster |
| [Doc/功能清单.md](Doc/功能清单.md) | Tracciamento delle funzionalità: stato, attività in corso e backlog (TODO di rilascio / correzioni in sospeso) |
| [Doc/竞品分析.md](Doc/竞品分析.md) | Analisi competitiva: confronto tra framework RPC + matrice del push dei comandi IoT |
| [Doc/SRMP.MD](Doc/SRMP.MD) | Specifica del protocollo SRMP |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | Gestione della memoria zero-copy |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | Progettazione end-to-end dell'aggiornamento automatico |
| [Doc/重试策略.md](Doc/重试策略.md) | Policy di retry: `IRetryPolicy` ed esempi di backoff esponenziale |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | Ambito di supporto NativeAOT, <!--aot-scenarios:start-->23<!--aot-scenarios:end--> scenari verificati (smoke <!--aot-smoke:start-->23/23<!--aot-smoke:end-->), linee guida per i downstream e limiti noti |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | Messaggi a runtime in inglese, tabelle `Locales/*.yml` e guida all'integrazione di `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | Regole di ordinamento, script generatori e gate CI per le 11 lingue del README |

---

## Punti di forza

| Funzionalità | Descrizione |
|:---------|------|
| **Nucleo RPC** | Protocollo SRMP, codec JSON/binari, pipeline delle richieste, client/server, gestione delle connessioni in cluster, propagazione dei metadati, policy di retry, percorso server completamente asincrono, tracciamento della catena di chiamate con TraceId |
| **Streaming STRM** | Streaming lato server: `IAsyncEnumerable<T>` inviato elemento per elemento tramite SRMP e SSE |
| **CLNT classi base client** | Login/heartbeat/aggiornamento/comandi/eventi in un unico punto, cambio automatico dei canali WS/SSE |
| **UPGD aggiornamento automatico** | Rileva → scarica → verifica → estrae → sovrascrive → riavvia |
| **SRV classi base server** | ApiController/BaseController/BaseDeviceController, TokenService, IDeviceService; lo stesso protocollo di endpoint dispone di host sia MVC sia minimal API (implementazioni speculari garantite dai test) |
| **CMD push dei comandi** | SessionManager + broadcast sull'event bus + canali WS/SSE/Ping |
| **Localizzazione L10N** | I messaggi a runtime usano l'inglese come testo di origine; `Locales/*.yml` include 31 lingue predefinite (tra cui cinese semplificato e tradizionale), le voci mancanti ricadono sull'inglese; nessun ResourceManager né assembly satellite |
| **Supporto AOT** | Analisi AOT sempre attiva per net8.0+ (0 avvisi nella libreria principale e in Extensions) + source generator interno (tabella di dispatch delle azioni, pump degli stream, preservazione dei tipi nelle firme); NativeAOT verificato per <!--aot-scenarios:start-->23<!--aot-scenarios:end--> scenari principali, 11 scenari di host minimal API e 6 scenari del servizio dispositivi XCode (vedi documento AOT §8) |

## Avvio rapido

**Cinque righe sul server, cinque sul client: l'RPC funziona.**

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

## Prestazioni

| Metrica | Tipico | Picco in laboratorio |
|:----|:------:|:--------:|
| Connessioni TCP persistenti | 10.000 | 4.000.000 |
| Throughput RPC | 100.000 TPS | 455.000 msg/s |
| Latenza di una singola RPC | ~41 μs | — |
| Framework supportati | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (allineati a NewLife.Core v12; NativeAOT da net8.0) |

## Aggiornamento alla v4

La v4 si allinea a NewLife.Core v12 e modifica la stratificazione di rete. Prima di aggiornare:

- **Doppia porta**: la porta principale serve solo SRMP; imposta `HttpPort` esplicitamente per abilitare HTTP (disabilitato per impostazione predefinita).
- **Nessun SRMP su WebSocket**: gli indirizzi `ws://`/`wss://` ora generano `NotSupportedException`; usa `tcp://`/`udp://` per SRMP e `http(s)://` per le chiamate HTTP.
- **Tipi di codec rimossi**: `WsClient`, `HttpCodec`, `WebSocketClientCodec`, `WebSocketServerCodec` e i metodi frame di `HttpMessage` non esistono più; HTTP è gestito da `HttpServer` di Core e il framing personalizzato deve implementare `IMessageCodec`.
- **Chiavi dei messaggi in inglese**: i messaggi a runtime usano il testo inglese come chiave di localizzazione; confronta `ApiCode` o i codici di errore anziché il testo localizzato.
- **Framework di destinazione**: gli asset net5.0/net7.0/net9.0 non vengono più distribuiti; NuGet ripiega automaticamente sul framework supportato più vicino.

L'elenco completo è disponibile in [ChangeLog.md](ChangeLog.md).

---

## Integrazione con altri componenti NewLife

| Componente | Valore |
| ---- | -------- |
| NewLife.Core | Logging, configurazione, serializzazione, localizzazione, pooling degli oggetti, TimerX, tracciamento delle prestazioni |
| NewLife.Net | Stack di rete ad alte prestazioni, WebSocket/codec, riutilizzo delle porte |
| NewLife.Redis | Cache distribuita / coda di messaggi per sessioni condivise o fan-out dei push |
| Stardust | Registrazione dei nodi, centro di configurazione, APM, centro di rilascio; può ospitare nodi ApiServer |
| AntJob | Scheduling dei job e calcolo distribuito tramite ClientBase |
| NewLife.MQTT / Modbus / IoT | Raccoglie i protocolli dei dispositivi e li inoltra a monte tramite Remoting |

## Contributi e feedback

I contributi sono benvenuti: segnalazioni di bug, PR sulle prestazioni, nuovi codec di protocollo, esempi di controller, documentazione e nuove traduzioni.
Quando apri una issue, indica: ambiente di runtime, framework di destinazione, riproduzione minima ed estratto dei log.

---

## Mappa dell'ecosistema

NewLife è un ecosistema organizzato per livelli di dipendenza: ogni progetto ha una versione e un rilascio indipendenti. La mappa seguente è riportata in modo identico in tutti i repository NewLife; ogni progetto rimanda al proprio repository e al pacchetto NuGet corrispondente.

| Progetto | Cosa fa | Download |
| --- | --- | --- |
| **Fondamenta** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Libreria principale dell'ecosistema NewLife: offre in modo unificato logging, configurazione, caching, rete, serializzazione, pianificazione temporizzata e tracciamento APM, coniugando alte prestazioni e allocazioni ridotte. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dati .NET ad alte prestazioni: grazie a cache a più livelli, sharding automatico di tabelle e database e query fortemente tipizzate, supporta tabelle singole da decine di miliardi di righe ed è compatibile con decine di database. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Libreria .NET ad alte prestazioni per la comunicazione di rete: supporta TCP/UDP e il protocollo SRMP; misurata su una singola macchina a 1,77 milioni di pps con 4 milioni di connessioni TCP persistenti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unificato .NET per la comunicazione remota: trasporta RPC, push in streaming, invio di comandi ai dispositivi e aggiornamenti automatici su SRMP, HTTP e WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework di servizi multipiattaforma per applicazioni .NET a esecuzione prolungata: installa il programma come servizio di sistema e offre in modo uniforme avvio, arresto, monitoraggio, riavvio e autoripristino. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Insieme di modelli dotnet new per progetti NewLife: copre pannelli di amministrazione, WebApi, livello dati, attività in background, daemon di sistema e servizi di rete. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Archiviazione dati e messaggistica** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis .NET ad alte prestazioni: latenza nell'ordine dei microsecondi, pool di connessioni e code di messaggi integrati, con adattamento a Redis di Alibaba Cloud, Tencent Cloud e Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ .NET interamente gestito: supporta l'accesso con i protocolli Remoting e gRPC, ha zero dipendenze di terze parti ed è compatibile con Apache RocketMQ e diversi servizi di messaggistica cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implementazione del protocollo MQTT senza dipendenze di terze parti: lo stesso pacchetto fornisce client e broker, copre le versioni dalla 3.1 alla 5.0 e include clustering, bridging e motore di regole. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Database ibrido in puro C#: funziona sia in modalità embedded sia in rete e unisce in un unico motore dati relazionali, serie temporali, code di messaggi e archiviazione chiave-valore; per il backup e la migrazione basta copiare la cartella. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver ADO.NET MySQL in puro C#, senza dipendenze di terze parti: aumenta il throughput con scritture batch pipeline e asincronia end-to-end, e supporta XCode ed EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine in puro C#: sceglie automaticamente REST, WebSocket o RPC nativo in base all'indirizzo e i primi due non richiedono librerie dinamiche locali. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET in puro C#, senza dipendenze di terze parti: un unico pacchetto è compatibile con PrestoDB e Trino, privilegia l'integrazione con XCode e supporta EF Core/EF6 in sola lettura. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web e sistemi distribuiti** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infrastruttura per lo sviluppo rapido di pannelli di amministrazione .NET: basta definire un'entità per ottenere un back-office con autorizzazioni utente e API standard, con SSO, server OAuth e supporto multi-tenant integrati. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Skin frontend Vue 3 + Element Plus per Cube: dopo aver definito controller e metadati dei campi nel backend si ottengono pagine CRUD subito utilizzabili, con supporto a override parziali e composizione micro-frontend. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Skin frontend React 19 + Ant Design 6 per Cube: genera elenchi e form dai metadati dei campi del backend e, insieme a NewLife.Cube, basta aggiungere il pacchetto per ottenere un pannello di amministrazione completo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Piattaforma unica che raccoglie registrazione e discovery dei servizi, configurazione, monitoraggio, rilascio e gateway per applicazioni distribuite: per collegarsi bastano due righe di codice nell'applicazione e un agente installato su ogni nodo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Piattaforma di pianificazione distribuita di attività e calcolo dati in tempo reale in puro .NET: divide le attività grandi in shard paralleli e ritenta automaticamente in caso di errore; al business basta scrivere un Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfacce e visione** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Libreria AI open source per .NET: connette 47 fornitori di servizi di modelli tramite l'interfaccia unificata IChatClient e offre chiamate a funzioni, MCP, multimodalità e capacità multi-agente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Sistema di chat web standard open source e gateway AI basato su NewLife.AI: offre conversazioni con più modelli, gestione delle competenze e dell'utilizzo, e può essere distribuito in autonomia o incorporato in ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Libreria di imaging .NET interamente gestita: esegue decodifica e codifica in più formati, elaborazione dei pixel e rendering 2D senza componenti grafiche di sistema e supporta NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework di interfaccia multipiattaforma per HMI industriali, pannelli di monitoraggio e ambienti di ufficio basati su tecnologie informatiche domestiche cinesi: fornisce in modalità interamente gestita albero dell'interfaccia, layout, stili e routing degli input, con bridge nativi privilegiati e disegno personalizzato come fallback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Libreria di comprensione visiva per .NET: trasforma i pixel in testo, codici a barre, oggetti e volti, risultati ricercabili e utili alle decisioni, con motori di riconoscimento sostituibili. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Libreria di machine learning per dati tabellari e di flusso per .NET: con quattro passaggi (acquisizione, addestramento, salvataggio e previsione) trasforma le tabelle aziendali in modelli distribuibili e riutilizza tramite ONNX i risultati di addestramenti esterni. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industriale e IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Libreria standard per l'IoT: definisce interfacce dei driver, modelli dei dispositivi e contratti di trasporto uniformi, separa la piattaforma IoT dai driver hardware e fornisce driver comuni per seriale, TCP, HTTP e altro. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Libreria del protocollo Modbus per l'industria: offre sia master sia slave, copre 19 codici funzione e i trasporti TCP/UDP/RTU/ASCII e supporta l'acquisizione in batch con fusione degli indirizzi contigui. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Libreria per il protocollo Siemens S7: accede in modalità interamente gestita alle serie da S7-200 a S7-1500, legge e scrive aree DB e ingressi/uscite, include un simulatore PLC e può essere usata come driver standard per IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Libreria per i protocolli PLC Omron: copre i modelli Ethernet e seriali con FINS/TCP, FINS/UDP e HostLink e, senza dipendenze di terze parti, legge e scrive aree di memoria e monitora i dispositivi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Libreria di comunicazione per PLC Mitsubishi: copre le serie FX, Q, iQ-R e altre con FxLinks seriale e frame Ethernet MC e SLMP; è interamente gestita e non dipende da librerie con licenza commerciale. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver di comunicazione per PLC Schneider: basato su Modbus TCP, interpreta indirizzi nativi come %MW, %M, %I e %QW e nasconde i dettagli del protocollo dietro letture e scritture per tag e conversioni automatiche di tipo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Driver per i protocolli OPC UA e OPC DA: unifica i due tipi di server OPC in un'interfaccia IoT di lettura e scrittura per punti, restituisce risultati con codice di qualità e timestamp ed è pensato per il controllo di processo e l'acquisizione in ambito manifatturiero. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Stack del protocollo BACnet/IP per l'automazione degli edifici: implementa in modalità interamente gestita individuazione dei dispositivi, lettura e scrittura di proprietà, sottoscrizioni COV e gestione degli allarmi; dispone di client e server e può funzionare come driver per piattaforme IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Stack completo di network server e application server LoRaWAN: in puro C# si collega ai gateway Semtech e gestisce l'ingresso in rete OTAA/ABP, la pianificazione downlink Class A/C e la persistenza dei dati. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Piattaforma IoT leggera e gateway di edge: sul lato sud raccoglie i dati dai dispositivi tramite i driver NewLife.IoT, mentre sul lato nord li inoltra via HTTP/MQTT e distribuisce i comandi; può servire da base per piattaforme personalizzate. | — |
| **Telematica veicolare** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Catena completa per la localizzazione e il monitoraggio dei veicoli con JT/T 808: copre le tre edizioni 2011/2013/2019 del protocollo e oltre 70 corpi di messaggio, con gateway TCP, gestione Web e servizi di consumo dei dati. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocollo di interconnessione tra piattaforme JT/T 809: fornisce client e server per le piattaforme di vigilanza dei trasporti di livello superiore e subordinato, supporta la cifratura del collegamento e copre i messaggi delle tre edizioni 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocollo per il video a bordo veicolo JT/T 1078: analizza RTP e lo rimultiplexa in FLV/fMP4, offre accesso TCP/UDP, streaming live e riproduzione delle registrazioni via HTTP/WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componenti di dominio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Libreria open source per documenti d'ufficio .NET: legge e scrive in modo unificato Excel, Word, PPT, PDF e altri formati senza alcuna dipendenza esterna e, per l'editing assistito dall'IA, offre snapshot strutturali e patch basate su punti di ancoraggio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Libreria di elaborazione audio multipiattaforma per .NET: privilegia implementazioni interamente gestite per codec, DSP, pre-elaborazione vocale e lettura/scrittura di contenitori, con catene di segnale liberamente componibili. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Libreria video .NET per il monitoraggio IoT e lo streaming in tempo reale: organizza codec, contenitori e pubblicazione di flussi tramite API a livello di frame, coprendo scenari come ONVIF e GB/T 28181. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Unifica con un'unica interfaccia IMap i servizi geografici di Baidu, AMap, Tencent e Tianditu: include conversione bidirezionale delle coordinate e protezione tramite circuit breaker su più chiavi, così cambiare fornitore non richiede modifiche al codice. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Libreria server di geolocalizzazione IPv4: offline esegue ricerche binarie su una mappa in memoria senza caricare l'intera tabella; online è opzionale e prevede una cache; i file dei dati si aggiornano automaticamente. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Libreria offline di festività cinesi per presenze, pianificazione dei turni e fatturazione: include i calendari storici di festività e giornate lavorative compensate, può calcolare quelli degli anni futuri e comprende il calendario lunare e i ventiquattro termini solari. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Strumenti e prodotti** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Cassetta degli attrezzi offline multipiattaforma per sviluppatori e operatori: riunisce generazione di codice, debug di rete e dispositivi industriali, cifratura e decifratura, espressioni regolari ed elaborazione di testo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Libreria per il controllo dell'ordine di esecuzione dei test xUnit: consente di eseguirli nell'ordine del codice sorgente o di assegnare priorità con l'attributo TestOrder, così i casi che dipendono da un ordine preciso vengono eseguiti come previsto. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Host di server proxy: in un unico processo ospita port forwarding NAT, proxy HTTP forward e reverse, può essere installato come servizio di sistema e supporta l'aggiornamento a caldo della configurazione e NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Piattaforma Git self-hosted pronta all'uso: supporta repository pubblici e privati e autorizzazioni a due livelli, per team e singoli utenti; include navigazione del codice, revisione Blame e audit delle operazioni. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Programma di installazione del runtime .NET avviabile da host meno recenti: sceglie automaticamente la versione LTS/STS in base al sistema e la installa in modo silenzioso, coprendo sistemi Windows e Linux obsoleti. | — |

> I badge mostrano il pacchetto NuGet principale di ciascun progetto; per OPC sono mostrati affiancati i pacchetti UA e DA, mentre gli altri pacchetti di tema, estensione e satellite sono elencati nelle rispettive pagine NuGet. Gli altri componenti non elencati nella tabella (estensioni Office, driver di protocollo, skin e altro) sono disponibili nell'[organizzazione NewLifeX](https://github.com/NewLifeX) e su [newlifex.com](https://newlifex.com).

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Fondato nel 2002, il team NewLife si concentra da oltre due decenni sull'ecosistema tecnologico .NET, IoT e AI, guida quasi 100 progetti open source (48 dei quali sono i progetti principali raccolti nella mappa dell'ecosistema) e ha come motto «l'apprendimento non ha anzianità — la padronanza conquista il rispetto».

I progetti open source coprono energia, logistica e consegne, sanità, elettronica automobilistica, controllo industriale, istruzione, commercio elettronico transfrontaliero, gestione aziendale, internet, big data e tecnologie informatiche domestiche cinesi, offrendo a questi settori soluzioni integrate di hardware e software.

I componenti open source sono stati scaricati <!--nuget-total:start-->6.97M<!--nuget-total:end--> volte da NuGet (a livello di intero ecosistema, al 2026-12).

Sito web: https://newlifex.com · Organizzazione open source: https://github.com/NewLifeX · NuGet: https://www.nuget.org/profiles/newlife

<details>
<summary>Account ufficiale WeChat: 智能大石头 (scansiona per seguire)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licenza

MIT © NewLife. L'uso commerciale e lo sviluppo secondario sono benvenuti.
