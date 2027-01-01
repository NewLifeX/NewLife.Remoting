# NewLife.Remoting — Framework de communication distante unifié (RPC + HTTP + WebSocket + SRMP)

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

NewLife.Remoting est l'infrastructure de communication distante unifiée de la pile NewLife, distribuée en deux packages NuGet :

| Package | Rôle | Périmètre |
|:---|:-----|:------|
| **NewLife.Remoting** | Bibliothèque de communication principale | Client/serveur RPC, codecs de protocole, gestion des connexions, appels en streaming, classes de base client, pipeline de commandes, mise à jour automatique |
| **NewLife.Remoting.Extensions** | Bibliothèque d'extensions | Classes de base de contrôleurs serveur, hôte Minimal API, services de gestion d'appareils, authentification par jeton, bus de réponses aux commandes |

Code source : https://github.com/NewLifeX/NewLife.Remoting  
> NuGet : `NewLife.Remoting` / `NewLife.Remoting.Extensions`

> ⚠️ Cette traduction peut être en retard ; la version de référence est le [README anglais](README.md).

## Index de la documentation

| Document | Description |
|------|------|
| [Doc/需求文档.md](Doc/需求文档.md) | Exigences : vision, objectifs, exigences fonctionnelles (RPC/STRM/CLNT/UPGD/SRV/CMD/AOT/L10N/EXT) |
| [Doc/架构设计.md](Doc/架构设计.md) | Architecture : couches, modules clés, gestion mémoire, stratégie de test, décisions de conception |
| [Doc/SRV-服务端架构.md](Doc/SRV-服务端架构.md) | Architecture serveur : couche service, flux principaux (connexion/enregistrement/déconnexion/heartbeat/mise à jour/événements/commandes), cycle de vie des sessions, déploiement en cluster |
| [Doc/功能清单.md](Doc/功能清单.md) | Suivi des fonctionnalités : état, éléments en cours et backlog |
| [Doc/竞品分析.md](Doc/竞品分析.md) | Analyse concurrentielle : frameworks RPC et diffusion de commandes IoT |
| [Doc/SRMP.MD](Doc/SRMP.MD) | Spécification du protocole SRMP |
| [Doc/RPC内存管理设计.md](Doc/RPC内存管理设计.md) | Gestion mémoire sans copie |
| [Doc/自动更新机制.md](Doc/自动更新机制.md) | Conception complète de la mise à jour automatique |
| [Doc/重试策略.md](Doc/重试策略.md) | Stratégie de nouvelle tentative : `IRetryPolicy` et backoff exponentiel |
| [Doc/AOT兼容性分析.md](Doc/AOT兼容性分析.md) | Périmètre NativeAOT, <!--aot-scenarios:start-->23<!--aot-scenarios:end--> scénarios vérifiés (smoke <!--aot-smoke:start-->23/23<!--aot-smoke:end-->), guide et limites connues |
| [Doc/多语言本地化接入.md](Doc/多语言本地化接入.md) | Messages d'exécution en anglais, tables `Locales/*.yml` et guide `L.T` |
| [Doc/README多语言规范.md](Doc/README多语言规范.md) | Règles d'ordre, scripts et contrôle CI pour les 11 langues du README |

---

## Points forts

| Capacité | Description |
|:---------|------|
| **Cœur RPC** | Protocole SRMP, codecs JSON/binaire, pipeline de requêtes, client/serveur, gestion de cluster, métadonnées, politique de nouvelle tentative, serveur entièrement asynchrone, traçage TraceId |
| **STRM streaming** | Server-Streaming : `IAsyncEnumerable<T>` poussé élément par élément via SRMP et SSE |
| **CLNT client de base** | Connexion/heartbeat/mise à jour/commandes/événements au même endroit, bascule automatique WS/SSE |
| **UPGD mise à jour** | Détecter → télécharger → vérifier → extraire → remplacer → redémarrer |
| **SRV base serveur** | ApiController/BaseController/BaseDeviceController, TokenService, IDeviceService ; le même protocole d'endpoint est exposé en MVC et en Minimal API (implémentations miroir verrouillées par tests) |
| **CMD commandes** | SessionManager + diffusion par bus d'événements + canaux WS/SSE/Ping |
| **L10N localisation** | Les messages d'exécution ont l'anglais pour texte source ; `Locales/*.yml` fournissent 31 langues intégrées (dont le chinois simplifié et traditionnel), avec repli sur l'anglais ; sans ResourceManager ni assemblys satellites |
| **Support AOT** | Analyse AOT permanente à partir de net8.0 (0 avertissement sur la bibliothèque principale et Extensions) + générateur de source interne (table de dispatch, pompes de streaming, conservation des signatures) ; NativeAOT validé sur <!--aot-scenarios:start-->23<!--aot-scenarios:end--> scénarios, 11 scénarios Minimal API et 6 scénarios d'appareils XCode (voir doc AOT §8) |

## Démarrage rapide

**Cinq lignes côté serveur, cinq côté client, et le RPC fonctionne :**

```csharp
// === Serveur ===
var server = new ApiServer(12345);
server.Register<MyController>();
server.Start();

public class MyController : ApiController
{
    public String Ping(String name) => $"Hello {name}, {DateTime.Now:HH:mm:ss}";
    // Streaming : retourner IAsyncEnumerable<T> pousse les éléments un par un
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

// Appel classique
var rs = await client.InvokeAsync<String>("My/Ping", new { name = "dev" });

// Appel en streaming — réception des pushes serveur
await foreach (var log in client.InvokeStreamAsync<String>("My/StreamLogs", new { count = 10 }))
    Console.WriteLine(log);

// Métadonnées (TraceId injecté automatiquement)
client.Headers["TenantId"] = "tenant-01";
```

## Performances

| Indicateur | Typique | Pic en laboratoire |
|:----|:------:|:--------:|
| Connexions TCP longues | 10 000 | 4 000 000 |
| Débit RPC | 100 000 TPS | 455 000 msg/s |
| Latence par RPC | ~41 μs | — |
| Frameworks | net45 / net461 / netstandard2.0 / netstandard2.1 / net6.0 / net8.0 / net10.0 / net11.0 (aligné sur NewLife.Core v12 ; NativeAOT à partir de net8.0) |

## Mise à niveau vers v4

v4 s'aligne sur NewLife.Core v12 et modifie la couche réseau. Avant de mettre à niveau :

- **Deux ports** : le port principal ne sert que SRMP ; définissez `HttpPort` explicitement pour activer HTTP (désactivé par défaut).
- **Plus de SRMP sur WebSocket** : les adresses `ws://`/`wss://` lèvent désormais `NotSupportedException` ; utilisez `tcp://`/`udp://` pour SRMP et `http(s)://` pour les appels HTTP.
- **Types de codec supprimés** : `WsClient`, `HttpCodec`, `WebSocketClientCodec`, `WebSocketServerCodec` et les méthodes de trame de `HttpMessage` disparaissent ; HTTP est géré par le `HttpServer` de Core, et un framing personnalisé doit implémenter `IMessageCodec`.
- **Clés de messages en anglais** : les messages d'exécution utilisent le texte anglais comme clé ; comparez `ApiCode` ou les codes d'erreur au lieu du texte localisé.
- **Frameworks cibles** : les assets net5.0/net7.0/net9.0 ne sont plus fournis ; NuGet bascule automatiquement vers le framework compatible le plus proche.

Voir [ChangeLog.md](ChangeLog.md) pour la liste complète.

---

## Coopération avec les autres composants NewLife

| Composant | Apport |
| ---- | -------- |
| NewLife.Core | Journalisation, configuration, sérialisation, localisation, pool d'objets, TimerX, traçage |
| NewLife.Net | Pile réseau haute performance, WebSocket/codecs, réutilisation de ports |
| NewLife.Redis | Cache distribué / file de messages pour sessions partagées ou fan-out |
| Stardust | Enregistrement de nœuds, centre de configuration, APM, centre de publication |
| AntJob | Ordonnancement de tâches et calcul distribué via ClientBase |
| NewLife.MQTT / Modbus / IoT | Collecte des protocoles d'appareils puis remontée via Remoting |

## Contributions et retours

Bienvenus : rapports de bugs, PR de performance, nouveaux codecs, exemples de contrôleurs, documentation et nouvelles traductions.
Dans une issue, précisez : environnement, framework cible, reproduction minimale et extrait de journaux.

---

## Carte de l'écosystème

L'écosystème NewLife est organisé en couches selon les dépendances ; chaque projet est versionné et publié indépendamment. La carte ci-dessous est reprise à l'identique dans tous les dépôts NewLife ; chaque projet renvoie à son dépôt de code et au paquet NuGet correspondant.

| Projet | Rôle | Téléchargements |
| --- | --- | --- |
| **Fondation** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Bibliothèque centrale de l'écosystème NewLife : fournit de manière unifiée journalisation, configuration, cache, réseau, sérialisation, ordonnancement et traçage APM, avec de hautes performances et des allocations réduites. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Intergiciel de données .NET hautes performances : compatible avec des dizaines de bases de données, il gère des tables uniques de dizaines de milliards de lignes grâce à ses caches multiniveaux, à son partitionnement automatique des tables et des bases et à ses requêtes fortement typées. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Bibliothèque de communication réseau .NET hautes performances : prend en charge les protocoles TCP/UDP et SRMP, avec des mesures sur une seule machine de 1,77 million de paquets par seconde (pps) et de 4 millions de connexions persistantes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Framework unifié de communication à distance pour .NET : transporte RPC, diffusion en flux continu, transmission de commandes aux appareils et mises à jour automatiques via SRMP, HTTP et WebSocket. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Framework de services multiplateforme pour applications .NET de longue durée : installe un programme comme service système et gère de manière unifiée son démarrage, son arrêt, sa supervision, son redémarrage et sa récupération automatique. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Collection de modèles dotnet new pour les projets NewLife : couvre les back-offices d'administration, WebApi, la couche de données, les tâches en arrière-plan, les démons système et les services réseau. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Stockage de données et messagerie** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis .NET hautes performances : latence de l'ordre de la microseconde, pool de connexions et files de messages intégrés ; compatible avec les services Redis d'Alibaba Cloud, de Tencent Cloud et de Huawei Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ .NET entièrement managé : prend en charge les protocoles Remoting et gRPC, sans aucune dépendance tierce, et est compatible avec Apache RocketMQ ainsi qu'avec plusieurs services de messagerie cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Implémentation du protocole MQTT sans dépendance tierce : le même paquet fournit client et broker, couvre les versions 3.1 à 5.0 et intègre clustering, pontage et moteur de règles. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Base de données hybride en C# pur : fonctionne en mode embarqué ou en réseau ; un même moteur réunit données relationnelles, séries temporelles, files de messages et stockage clé-valeur, et la copie du dossier suffit pour la sauvegarde et la migration. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pilote ADO.NET MySQL en C# pur et sans dépendance tierce : les écritures groupées en pipeline et l'asynchronisme de bout en bout améliorent le débit ; compatible avec XCode et EF. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pilote ADO.NET TDengine en C# pur : choisit automatiquement REST, WebSocket ou RPC natif selon l'adresse ; les deux premiers ne nécessitent aucune bibliothèque native locale. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pilote ADO.NET en C# pur et sans dépendance tierce : un seul paquet compatible avec PrestoDB et Trino, adapté en priorité à XCode et prenant en charge EF Core/EF6 en lecture seule. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web et systèmes distribués** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Infrastructure de développement rapide de back-offices pour .NET : il suffit de définir une entité pour obtenir un back-office doté de permissions utilisateurs et d'une API standard, avec SSO, serveur OAuth et gestion multi-locataires intégrés. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | Habillage front-end Vue 3 + Element Plus pour Cube : une fois les contrôleurs et les métadonnées de champs définis côté backend, les pages CRUD sont directement utilisables ; prend en charge les surcharges locales et l'assemblage en micro-frontends. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Habillage front-end React 19 + Ant Design 6 pour Cube : génère listes et formulaires à partir des métadonnées de champs du backend ; associé à NewLife.Cube, il suffit d'ajouter les paquets pour obtenir un back-office complet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Réunit en une seule plateforme l'enregistrement et la découverte de services, la configuration, la supervision, la publication et la passerelle pour applications distribuées ; deux lignes de code dans l'application et un agent installé sur chaque nœud suffisent pour l'intégrer. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Plateforme de planification de tâches distribuées et de calcul de données en temps réel, 100 % .NET : découpe les tâches volumineuses en partitions parallèles et réessaie automatiquement en cas d'échec ; côté métier, il suffit d'écrire un seul Handler. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA, interfaces et vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Bibliothèque de base d'IA open source pour .NET : l'interface unifiée IChatClient connecte 47 fournisseurs de modèles et fournit appels de fonctions, MCP, multimodalité et capacités multi-agents. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | Système de chat Web standard open source et passerelle d'IA basés sur NewLife.AI : ils gèrent les dialogues multi-modèles ainsi que les compétences et la consommation, et peuvent être déployés de façon autonome ou intégrés à ASP.NET Core. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Bibliothèque fondamentale d'imagerie .NET entièrement managée : encodage et décodage de nombreux formats, traitement des pixels et rendu 2D sans composants graphiques système ; prend en charge NativeAOT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Framework d'interface multiplateforme pour les HMI industriels, les tableaux de bord de supervision et la bureautique souveraine : entièrement managé, il fournit un arbre d'interface, la disposition, les styles et le routage des entrées, en privilégiant les ponts natifs et en se rabattant sur son propre rendu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Bibliothèque de compréhension visuelle pour .NET : convertit les pixels en résultats de texte, de codes-barres, d'objets et de visages, consultables et exploitables pour la décision, avec des moteurs de reconnaissance interchangeables. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Bibliothèque d'apprentissage automatique pour .NET dédiée aux données tabulaires et aux flux : transforme une table métier en modèle déployable en quatre étapes (extraction, entraînement, sauvegarde et prédiction) et réutilise des modèles entraînés ailleurs grâce à ONNX. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **Industrie et IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Bibliothèque standard pour l'IoT : définit des interfaces de pilotes, un modèle d'appareils et des contrats de transport unifiés, découple les plateformes IoT des pilotes matériels et fournit des pilotes génériques pour le port série, TCP, HTTP, etc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Bibliothèque du protocole Modbus pour les environnements industriels : rôles maître et esclave, 19 codes de fonction et transports TCP/UDP/RTU/ASCII pris en charge, avec fusion des adresses contiguës pour des acquisitions par lots. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Bibliothèque du protocole Siemens S7 : accès entièrement managé aux séries S7-200 à S7-1500, lecture et écriture des blocs DB et des zones d'entrées/sorties, simulateur d'automate programmable (PLC) intégré et utilisation possible comme pilote IoT standard. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Bibliothèque de protocoles pour les automates programmables Omron : FINS/TCP, FINS/UDP et HostLink couvrent les modèles Ethernet et série ; lecture et écriture des zones mémoire et supervision des équipements sans aucune dépendance tierce. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Bibliothèque de communication pour les automates programmables Mitsubishi : FxLinks en série et trames Ethernet MC et SLMP couvrent les séries FX, Q, iQ-R, etc. ; entièrement managée et sans dépendance à une bibliothèque à licence commerciale. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pilote de communication pour automates programmables Schneider : s'appuie sur Modbus TCP pour interpréter les adresses natives %MW, %M, %I, %QW, etc. ; la lecture et l'écriture par tags ainsi que la conversion automatique des types masquent les détails du protocole. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Pilotes pour les protocoles OPC UA et OPC DA : unifient les deux types de serveurs OPC derrière une interface de lecture et d'écriture de points IoT, avec un code de qualité et un horodatage dans les résultats ; destinés au contrôle des procédés et à la collecte dans l'industrie manufacturière. | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Pile de protocoles BACnet/IP pour l'automatisation des bâtiments : implémentation entièrement managée de la découverte d'équipements, de la lecture et de l'écriture de propriétés, de l'abonnement aux changements de valeur (COV) et du traitement des alarmes ; rôles client et serveur disponibles, utilisable comme pilote de plateforme IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pile LoRaWAN complète, du serveur réseau au serveur applicatif : implémentée en C# pur, elle se connecte aux passerelles Semtech et assure l'activation OTAA/ABP, l'ordonnancement descendant de classe A/C et la persistance des données. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Plateforme IoT légère et passerelle de périphérie : collecte les données des équipements côté sud via les pilotes NewLife.IoT, les remonte et envoie les commandes côté nord via HTTP/MQTT ; peut servir de base à une plateforme personnalisée. | — |
| **Télématique embarquée** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Chaîne complète de localisation et de supervision de véhicules JT/T 808 : couvre les trois versions 2011/2013/2019 du protocole et plus de 70 corps de messages, avec passerelle TCP, administration Web et services de consommation des messages. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocole d'interconnexion des plateformes JT/T 809 : fournit les rôles client et serveur pour les plateformes de supervision des transports de niveaux supérieur et inférieur, avec chiffrement des liaisons et prise en charge des messages métier des versions 2011, 2013 et 2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocole de vidéo embarquée JT/T 1078 : analyse les flux RTP et les réencapsule en FLV/fMP4 ; fournit l'accès TCP/UDP, la diffusion en direct via HTTP/WebSocket et la lecture des enregistrements vidéo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Composants métier** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Bibliothèque open source de documents bureautiques pour .NET : lit et écrit de manière unifiée les formats Excel, Word, PPT, PDF, etc., sans aucune dépendance externe ; fournit à l'édition assistée par IA des instantanés de structure et des correctifs par points d'ancrage. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Bibliothèque de traitement audio multiplateforme pour .NET : privilégie une implémentation entièrement managée pour l'encodage et le décodage, le DSP, le prétraitement vocal, ainsi que la lecture et l'écriture de conteneurs ; la chaîne de signal est librement composable. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Bibliothèque vidéo .NET pour la surveillance IoT et la diffusion multimédia en temps réel : organise l'encodage et le décodage, les conteneurs et la diffusion de flux via une API au niveau des images ; couvre des scénarios vidéo comme ONVIF, GB/T 28181, etc. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | L'interface IMap unifie les services géographiques Baidu, AMap, Tencent, Tianditu, etc., avec conversion des coordonnées et disjoncteur multi-clés intégrés ; changer de fournisseur ne nécessite aucune modification du code métier. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Base de localisation d'adresses IPv4 côté serveur : la recherche dichotomique hors ligne sur un fichier mappé en mémoire évite de charger toute la table ; recherche en ligne optionnelle avec cache et mise à jour automatique du fichier de données. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Bibliothèque hors ligne des jours fériés chinois pour le suivi des présences, la planification des équipes et la facturation : intègre les congés et les jours de compensation des années écoulées, peut calculer les années futures et inclut le calendrier lunaire ainsi que les vingt-quatre termes solaires. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Outils et produits** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Boîte à outils hors ligne multiplateforme pour les développeurs et les équipes d'exploitation : génération de code, débogage des réseaux et des équipements industriels, chiffrement et déchiffrement, expressions régulières et traitement de texte, entre autres. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Bibliothèque de contrôle de l'ordre d'exécution des tests xUnit : permet de suivre l'ordre du code source ou de définir une priorité avec l'attribut TestOrder, afin que les tests qui dépendent les uns des autres s'exécutent dans l'ordre prévu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | Hôte de serveurs proxy : héberge dans un seul processus la redirection de ports NAT ainsi que les proxies HTTP direct et inverse ; installable comme service système, avec rechargement à chaud de la configuration et prise en charge de NativeAOT. | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Plateforme Git auto-hébergée prête à l'emploi : dépôts publics et privés, permissions à deux niveaux (équipe et individu), navigation dans le code, revue Blame et audit des opérations intégrés. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Programme d'installation du runtime .NET capable de démarrer depuis un hôte plus ancien : choisit automatiquement la version LTS ou STS adaptée au système et l'installe en mode silencieux, y compris sur les anciennes versions de Windows et sous Linux. | — |

> Les badges correspondent au paquet NuGet principal de chaque projet ; pour OPC, les deux paquets UA et DA sont affichés côte à côte. Les autres paquets de thèmes, d'extensions et satellites sont répertoriés sur leurs pages NuGet. Les autres composants absents du tableau (extensions Office, pilotes de protocoles, habillages, etc.) sont disponibles dans l'[organisation NewLifeX](https://github.com/NewLifeX) et sur [newlifex.com](https://newlifex.com).

## Équipe

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

NewLife a été fondée en 2002. Depuis plus de vingt ans, l'équipe se consacre à l'écosystème technologique .NET, à l'IoT et à l'IA, et pilote près d'une centaine de projets open source, dont 48 projets principaux recensés dans la carte de l'écosystème. Sa devise : « l'apprentissage ne connaît pas l'ancienneté ; celui qui maîtrise devient maître ».

Les projets open source couvrent l'énergie, la logistique et la livraison express, la santé, l'électronique automobile, le contrôle industriel, l'éducation, le commerce électronique transfrontalier, la gestion d'entreprise, l'Internet, le big data et l'informatique souveraine, entre autres secteurs. Ils fournissent à ces industries des solutions matérielles et logicielles intégrées.

Les composants open source cumulent <!--nuget-total:start-->6.97M<!--nuget-total:end--> téléchargements sur NuGet (ensemble de l'écosystème, chiffres arrêtés en 2026-12).

Site web : https://newlifex.com · Organisation open source : https://github.com/NewLifeX · NuGet : https://www.nuget.org/profiles/newlife

<details>
<summary>Compte officiel WeChat : 智能大石头 (scannez pour suivre)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licence

MIT © NewLife. L'usage commercial et le développement dérivé sont les bienvenus.
