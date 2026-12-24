# OPNX.Lib

[한국어](https://github.com/OPNXLabs/opnx-lib/blob/master/README.ko.md)

**A C#/.NET video and communication SDK for VMS and custom monitoring solutions.**

Build on RTSP/ONVIF device integration, media decoding and encoding, RTSP/WebRTC streaming, networking and IPC, data management, and system monitoring. Use these foundations to develop your own VMS, video gateway, or video integration for an existing system.

**Build on OPNX. Focus on your domain.**

Build video solutions for your industry with your C#/.NET skills, even with limited video experience. Use public source code, NuGet packages and runnable samples with your preferred coding AI to build on reusable OPNX foundations and focus on your business logic.

Use the external coding AI tools you prefer; OPNX does not include an AI coding assistant.

[Developer quick start](#start-here) · [Discuss a project](#video-integration-and-custom-development)

![OPNX.V multi-channel monitoring built on the OPNX SDKs](https://raw.githubusercontent.com/OPNXLabs/opnx-lib/master/docs/images/opnx-v-live-monitoring.png)

Representative multi-channel OPNX.V screen built on OPNX.Lib and OPNX.UI. The product GIF below demonstrates one channel's live, recording and playback workflow.

## What You Can Build

| Foundation | What you can build |
| --- | --- |
| RTSP/ONVIF device integration | Camera connectivity and device control |
| Media decoding, encoding, conversion and remux | Video presentation, conversion and file-output pipelines |
| RTSP/WebRTC streaming | Video relays and browser delivery |
| Networking, IPC and data management | Distributed-service communication and device/configuration data handling |
| System monitoring | Resource collection and operational dashboard integration |

### Application Scenarios

| Domain | Features you can develop |
| --- | --- |
| VMS/NVR | Camera connectivity and control, multi-channel live views, recording/event navigation and video review workflows |
| AI video security | Frame-to-inference pipelines, object overlays, detection-event views and alarm workflows |
| Parking and access | Lane and entrance video, recognition-event displays and device-linked entry/exit workflows |
| Traffic and road safety | Road-camera views, sensor/weather event displays and location-based video review |
| Smart factories and machine vision | Frame conversion, inspection/inference integration and equipment-status video dashboards |
| RTSP–WebRTC | RTSP video relays and browser viewing interfaces |
| IoT monitoring and maps | Floor-plan device placement, sensor/status displays and event-linked video views |

These are development possibilities, not completed SDK products or built-in AI capabilities. Each project supplies the required backends, business logic, external device/AI model integrations and field validation; check generated code against the selected package APIs. OPNX.UI provides presentation and interaction, while OPNX.Lib supplies video, communication and data foundations. OPNX.V's private product implementation and operational technology are not included.

## Components And Project Scope

| Component | Role |
| --- | --- |
| [OPNX.Lib](https://github.com/OPNXLabs/opnx-lib) | C#/.NET video pipelines, streaming, networking and data infrastructure |
| [OPNX.UI](https://github.com/OPNXLabs/opnx-ui) | Windows WPF controls for monitoring and video review |
| [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) | Runnable entry points for evaluating individual SDK capabilities |
| OPNX.V | A closed-source distributed VMS/NVR product with its core v1.0 functionality implemented, demonstrating the practical application of OPNX SDK |

The core functionality of OPNX.V 1.0 has been implemented. License management, installation packaging, deployment, and field validation are currently being prepared. Initial product configurations and commercialization plans will be refined based on customer requirements and deployment environments. Its source remains private; public availability, pricing, advertising model and release dates are not committed here.

## OPNX.V Product Demonstration

OPNX.V demonstrates how the same foundations are composed into actual live-monitoring, recording, search and alarm workflows.

![Actual OPNX.V live monitoring and recorded playback with synthetic road footage](https://raw.githubusercontent.com/OPNXLabs/opnx-lib/master/docs/images/opnx-v-live-record-playback.gif)

Synthetic road footage travels over local RTSP into actual OPNX.V live monitoring, recording files and timeline playback. A separate demo database, account and storage were used. The 12-second clip cuts from live to recorded playback and omits the recording wait. It was captured from the app visual tree and video-capture API, without the desktop. This is a product demonstration, separate from the SDK samples and not an installer or a public release.

## Start Here

Install the preview package:

```powershell
dotnet add package OPNX.Lib --prerelease
```

Start with [`OPNX.Samples.RtspViewer`](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.RtspViewer) for RTSP input, FFmpeg decoding, WPF video presentation, camera navigation, and configurable MultiView. For H.264 browser playback, see [`WebRtcViewer`](https://github.com/OPNXLabs/opnx-samples#run-webrtc-viewer). Follow the sample instructions for runtime dependencies and tested SDK/package versions.


OPNX.Lib is a modular .NET infrastructure SDK for stateful video systems such as VMS, NVR, streaming servers, device gateways, media-processing services, and monitoring applications.

## Built For Real-Time Video Systems

OPNX.Lib brings together capabilities that usually require several unrelated libraries and a large amount of product-specific integration code:

- **A complete media pipeline** — FFmpeg-backed audio/video decoding and encoding, pixel and sample conversion, filtering, frame handling, and file muxing. Video decoding includes hardware-device paths such as CUDA, DXVA2, and D3D11VA when the runtime and hardware support them.
- **One protocol model across transports** — the same connection, packet, request/response, serialization, timeout, cancellation, and lifecycle concepts are available over TCP, Named Pipe, and Shared Memory. Applications can choose network IPC, local IPC, or high-throughput memory transport without redesigning their message contract.
- **Video-device integration beyond basic discovery** — ONVIF discovery and service initialization lead directly into media profiles, RTSP URIs, PTZ, presets, imaging, relay outputs, and PullPoint events.
- **Streaming primitives extended from a proven base** — RTSP/RTP code derived from SharpRTSP is adapted for the OPNX runtime and combined with media-payload handling plus WebRTC/DataChannel adapters for live, recording, and playback services.
- **Stateful server infrastructure** — entity persistence, EntityStore synchronization, cascades, transactions, batch/bulk write paths, and system-resource monitoring are designed to coexist in long-running services.

## Main Capabilities

- Common lifecycle, serialization, compression, reflection, and utility infrastructure
- TCP, named pipes, shared memory, packet framing, and ownership-aware binary payload transport
- FFmpeg, OpenCV, and SkiaSharp-based media processing
- Adapted SharpRTSP-derived RTSP/RTP plus preview WebRTC and DataChannel infrastructure
- ONVIF discovery, media, PTZ, presets, imaging, relays, and PullPoint events
- PostgreSQL/MySQL entity persistence, transactions, cascades, batch operations, and multi-row bulk insert
- Windows/Linux system-resource monitoring

## Project Modules

| Module | Purpose |
| --- | --- |
| `OPNX.Lib.Common` | Shared primitives, lifecycle management, serialization, reflection, and utilities |
| `OPNX.Lib.Network` | TCP, named pipes, shared memory, framing, packets, and connection management |
| `OPNX.Lib.Maps` | UI-independent map contracts, coordinates, shapes, marker styles and interaction events |
| `OPNX.Lib.Media` | Encoding, decoding, conversion, filtering, muxing, and media data handling |
| `OPNX.Lib.Streaming` | SharpRTSP-derived RTSP/RTP plus WebRTC and DataChannel transport components |
| `OPNX.Lib.Onvif` | ONVIF discovery and SOAP client services for network video devices |
| `OPNX.Lib.Data` | EntityStore and ORM-style persistence for PostgreSQL and MySQL |
| `OPNX.Lib.SystemMonitoring` | System-resource collection, state models, and stores |
| `OPNX.Lib` | Aggregated SDK package containing the primary modules |

## Map Contracts And HTTP Proxy

`OPNX.Lib.Maps` provides UI-independent `IMapView` contracts, geographic/image coordinates, bounds, markers, shapes, styles, interaction events, item tracking and marker blinking. It does not render maps or bundle a provider SDK or map dataset. It is included by the aggregate SDK source project and is not a standalone NuGet package. Check the selected published package before assuming these newer APIs are present.

`OPNX.Lib.Network.Protocol.HttpProxy` provides reusable HTTP proxy server/session support, including HTTPS CONNECT, request authorization and concurrent-connection limits. Provider/domain policy and device registration belong to the application. In OPNX.V, MapServer supplies this route to the WPF map adapter; provider authentication and usage terms still apply. An HTTP proxy is not an offline tile generator or an unrestricted Internet gateway by default.

## Media Processing

`OPNX.Lib.Media` exposes reusable FFmpeg-based building blocks rather than limiting media processing to one player or recorder implementation.

| Area | Available building blocks |
| --- | --- |
| Video | Decode, encode, pixel-format/size conversion, filtering, frame pooling, and muxing |
| Audio | Decode, encode, sample-format/rate/channel conversion, and frame handling |
| Hardware paths | CUDA, DXVA2, and D3D11VA selection and fallback where supported |
| Image processing | OpenCV and SkiaSharp interoperability for conversion and image workflows |
| Runtime integration | Explicit FFmpeg native-library initialization and deterministic resource disposal |

This makes the media layer useful for live viewers, transcoders, recorders, thumbnail generators, analytics preprocessing, and streaming gateways without embedding those product roles into the library itself.

`FFmpegVideoDecoder.Initialize(codecID, extraData)` can prepare a decoder with codec initialization data such as SPS/PPS/VPS before decoding. Check its Boolean result. Invoke it on the decoder's owning thread and do not run it concurrently with `Decode` or `Dispose`. Each independent decoding flow needs its own decoder instance; initialization data can be supplied to multiple instances.

### Remux And Subtitles

`FFmpegVideoMuxer` provides Encode and `FFmpegVideoMuxerMode.Remux` modes. Remux writes compressed video packets with their input time base to a container without decoding and re-encoding. `EnableSubtitles` and `TryMuxingSubtitle` add timed subtitles. The caller selects compatible output containers, codecs, and FFmpeg components.

Current source references `FFmpeg.AutoGen 9.0.1.1`. Obtain native FFmpeg libraries separately and match the binding's ABI and process architecture. Native DLLs prepared for an older package must not be assumed compatible with current source.

## Unified Network And IPC Protocol

`OPNX.Lib.Network` separates the application protocol from the underlying transport.

| Transport | Typical use |
| --- | --- |
| TCP | Communication between machines or independently deployed services |
| Named Pipe | Local process-to-process communication with operating-system IPC semantics |
| Shared Memory | High-volume local transfer where avoiding unnecessary copies and socket overhead matters |

The transports share common packet framing and protocol behavior, including typed serialization, request/response correlation, asynchronous send and receive, cancellation, timeout handling, connection lifecycle, and bounded payload rules. A service can therefore keep its message model while selecting the transport that fits its deployment boundary.

### File Transfer And Buffer Ownership

`Protocol.FileTransfer` provides `FileTransferServer`, `FileTransferClient`, and sessions for preparation, download, progress, and cancellation. Sessions can use a dedicated TCP connection or an existing OPNX TCP connection. Server options and request-handling policies determine file-access scope.

TCP and SharedMemory `SendOwnedDataAsync` accept `IMemoryOwner<byte>` buffers. Ownership transfers to the send path on every outcome; callers must not reuse or dispose the transferred buffer again. SharedMemory raw-byte transport skips serialization and recompression while retaining packet framing.

### HTTP Proxy

`Protocol.HttpProxy.HttpProxyServer` provides HTTP request forwarding and HTTPS `CONNECT` tunnels. `HttpProxyOptions` configures optional authentication, destination access policies, concurrent-connection and request-size limits, and header, connection, and idle timeouts. The server reuses outbound HTTP connections and closes active connections and asynchronous work on shutdown.

The default listen address is loopback. Requests are denied unless `AuthorizeRequestAsync` is supplied; applications define the destinations they allow. `AuthenticateAsync` can additionally validate proxy credentials. HTTPS `CONNECT` relays a tunnel rather than decrypting TLS traffic. This is a separate HTTP proxy API, not a transport for the OPNX packet protocol.

Windows common APIs also provide `Win32` helpers for taskbar application IDs and window notifications.

## Real-Time Streaming

### Running Samples: RTSP To Browser And WPF

![WebRTC sample playing synthetic video in embedded WPF and a separate browser](https://raw.githubusercontent.com/OPNXLabs/opnx-lib/master/docs/images/webrtc-open-default-browser.gif)

Synthetic road footage → local RTSP → actual WebRTC playback, shown in embedded WebView2 and a separate Chrome window on the same PC. [WebRTC sample source](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.WebRtcViewer).

<details>
<summary>Show RTSP → FFmpeg → WPF sample</summary>

![RTSP sample decoding synthetic road footage into WPF](https://raw.githubusercontent.com/OPNXLabs/opnx-lib/master/docs/images/rtsp-viewer.gif)

[RTSP sample source](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.RtspViewer). Synthetic input passes through real local RTSP and decoding.

</details>

These clips were verified with current local SDK/sample sources. Public revisions and selected NuGet APIs may differ; see the [sample build guide](https://github.com/OPNXLabs/opnx-samples). They do not guarantee identical execution from currently published packages.

`OPNX.Lib.Streaming` provides components for RTSP/RTP video transport and WebRTC adapters. It does not impose one complete VMS product workflow; applications compose clients, servers, sessions, transports, and payload processors into live, recording, and playback paths.

| Area | Available components |
| --- | --- |
| RTSP | Client/server infrastructure, request/response messages, Basic/Digest authentication, and sessions |
| RTP/RTCP | UDP and interleaved transports, packet processing, timestamps, and control flow |
| Media payloads | H.264, H.265/HEVC, H.266/VVC, JPEG, AAC, and G.711-family processing |
| SDP | Session-description parsing and media-information handling |
| WebRTC | DataChannelDotnet peer connections with Kestrel and built-in .NET WebSocket signaling |

WebRTC signaling uses the ASP.NET Core 10 shared framework. Install the ASP.NET Core 10 runtime with the application, or publish self-contained.

Portions of the RTSP, RTP/RTCP, SDP, and client/server handling code are derived from [SharpRTSP](https://github.com/ngraziano/SharpRTSP). SharpRTSP is distributed under the MIT License. OPNX has integrated the code into its namespaces and runtime structure and modified or extended areas including nullable annotations, logging abstractions, media-payload handling, and stability behavior. SharpRTSP copyright and MIT terms continue to apply to the upstream-derived portions; see [THIRD-PARTY-NOTICES.md](https://github.com/OPNXLabs/opnx-lib/blob/master/THIRD-PARTY-NOTICES.md) and the [SharpRTSP MIT License](https://github.com/OPNXLabs/opnx-lib/blob/master/third_party_licenses/SharpRTSP-MIT.txt).

WebRTC components are integrated into OPNX.V StreamingServer while their public APIs remain preview quality. Current media tracks carry H.264 video and PCMU audio over RTP. RTSP payload support such as H.265/H.266 does not imply equivalent WebRTC support. RTSP support in this README does not imply that all protocol code was authored independently by OPNX, and the OPNX.Lib source-available terms do not replace the MIT terms that apply to SharpRTSP-derived code.

## ONVIF Device Integration

`OPNX.Lib.Onvif` currently provides:

- WS-Discovery with cancellation, duplicate filtering, and bounded retry behavior
- Device-service initialization and advertised service-address resolution
- Media profiles and RTSP stream URI lookup
- PTZ movement, stop, and preset operations
- Focus and iris controls
- Relay output and PullPoint event subscriptions
- A simulated camera for integration testing

```csharp
await using var client = new OnvifClient(new OnvifClientOptions
{
    DeviceServiceUri = new Uri("http://192.168.0.10/onvif/device_service"),
    UserName = "admin",
    Password = "password"
});

await client.InitializeAsync();
var profile = (await client.Media!.GetProfilesAsync()).First();
await client.Ptz!.ContinuousMoveAsync(profile.Token, 0.5f, 0, 0);
await client.Ptz.StopAsync(profile.Token);
```

Use the service addresses resolved by `InitializeAsync`. Optional services are `null` when a device does not advertise them. See the [ONVIF module documentation](https://github.com/OPNXLabs/opnx-lib/blob/master/src/OPNX.Lib.Onvif/README.md).

ONVIF is a trademark of ONVIF, Inc. This project is not affiliated with or endorsed by ONVIF.

## Database And Entity Storage

`OPNX.Lib.Data` is a lightweight data layer with attribute-based mapping, typed queries, synchronous and asynchronous CRUD, partial updates, EntityStore synchronization, foreign-key and cascade policies, cancellation, and callback-based transactions. PostgreSQL and MySQL share the same entity and query contracts, while database-specific SQL generators produce parameterized commands.

### Generic Entity Contracts

The contracts are separated by role so the data layer can support more than the original int-key entity model.

| Contract | Purpose |
| --- | --- |
| `IDatabaseEntity` | Minimum marker contract for all database-mapped models |
| `IKeylessEntity` | Query-only models that do not require a primary key |
| `IEntity<TKey>` | Entities with explicit `int`, `long`, `Guid`, `string`, or other key types |
| `IEntity` | Convenience contract for existing int-key applications |
| `IAuditableEntity` | Creation and modification audit data |
| `ISoftDeletableEntity` | Soft-delete policy |

Auditing and soft deletion are optional contracts rather than requirements on every table. Append-only logs and external schemas can therefore omit UpdateTime or IsDeleted without special bypasses.

### Typed Queries And SQL Generators

`SelectQuery<T>` builds conditions, ranges, sets, ordering, and pages without scattering handwritten SQL through application code.

Directly mapped entity properties are supported in ordinary and grouped predicates. PostgreSQL timestamp-with-time-zone results retain UTC semantics in synchronous and asynchronous reads; duplicate result column names are assigned unique names.

```csharp
SelectQuery<UserLog> query = SelectQuery<UserLog>.Create()
    .WhereBetween(log => log.EventTimeUtc, fromTimeUtc, toTimeUtc)
    .WhereIn(log => log.Severity, severities)
    .OrderByDescending(log => log.EventTimeUtc)
    .OrderByDescending(log => log.ID)
    .Page(1, 20);

IReadOnlyList<UserLog> logs = await databaseService.SelectAsync(query);
long totalCount = await databaseService.CountAsync(query);
```

The same query model supports `Select`, `Count`, `First`, `FirstOrDefault`, `Any`, multiple ordering clauses, and stable pagination. Values remain parameters, while the PostgreSQL and MySQL generators handle identifier and SQL-dialect differences.

### CRUD, Partial Updates, And EntityStore

In addition to complete entity updates, callers can update only selected properties.

```csharp
await databaseService.UpdateEntityAsync<UserSettings, int>(
    settings,
    cancellationToken,
    entity => entity.Theme,
    entity => entity.Language);
```

After a successful database operation, the configured `EntityStore` synchronizes insert, update, and delete results and publishes change events. EntityStore is more than a cache: it provides key-based lookup, shared state, and downstream change flow for long-running components such as servers and clients.

EntityStore maintains one authoritative instance per entity type and key. Use that instance for reads and UI binding. Submit inserts with a new entity that is not attached to an EntityStore, and submit updates with a new entity or an editing copy created by `Clone()`. To persist an aggregate, populate the required child collections and submit the parent once; do not add the children to EntityStore first. The database service cascade assigns foreign keys and persists each row in order.

`EntityChanged` provides the entity type, key, operation, original/current values and changed property names. Consumers that need the current object look it up in EntityStore, as shown below.

Related navigation properties are refreshed after foreign-key changes. This does not modify additional database rows.

```csharp
databaseService.EntityChanged += (_, change) =>
{
    if (change.Is<Device>() && change.IsChanged(nameof(Device.ConnectionState)))
    {
        Device? current = change.FindCurrent<Device, int>(databaseService.EntityStore);
    }
};
```

`EntityStoreSynchronizationFailed` is raised when store synchronization fails after a successful database write. Applications must handle reload or recovery; reconnecting clients can reload changes missed while disconnected.

```csharp
await databaseService.ExecuteInTransactionAsync(async (service, cancellationToken) =>
{
    await service.InsertEntityAsync<User, int>(user, cancellationToken);
    await service.InsertEntityAsync<UserPermission, int>(permission, cancellationToken);
    await service.UpdateEntityAsync<UserSettings, int>(setting, cancellationToken);
});
```

A transaction commits when its callback succeeds and rolls back on failure. Commands inside one transaction share one connection and must be awaited sequentially; parallel execution such as `Task.WhenAll` is not supported inside the transaction. Ordinary CRUD retains generated-ID handling, EntityStore synchronization, cascades, and change events.

### Batch And Bulk Insert

Batch operations run ordinary entity operations sequentially in one transaction. They preserve generated-ID handling, EntityStore synchronization, and cascades.

Bulk insert is an opt-in path for append-only metadata, telemetry, and high-volume records that do not require generated IDs, EntityStore synchronization, or cascades. PostgreSQL and MySQL use parameterized multi-row `INSERT` statements split into bounded chunks while the complete input remains one transaction.

```csharp
[EntityTable("analysis_metadata", SupportsBulkInsert = true)]
public sealed class AnalysisMetadata : Entity
{
}

await databaseService.BulkInsertAsync(metadataItems);
```

| Capability | Batch insert | Bulk insert |
| --- | --- | --- |
| SQL execution | One insert command per entity | Multi-row insert commands |
| Transaction | One for the complete input | One for the complete input |
| Generated IDs | Applied | Not returned or applied |
| EntityStore | Synchronized | Not updated |
| Cascades | Supported | Not supported |
| Intended use | Stateful application entities | Append-only high-volume data |

### Deliberate Scope

OPNX.Lib.Data is not intended to reproduce the complete surface area of EF Core. It focuses on predictable operations for stateful services: attribute mapping, typed CRUD, query generation, transactions, cascades, EntityStore, partial updates, batch operations, and bulk insert. Full LINQ translation, lazy loading, migrations, and complex relationship-graph tracking are intentionally outside its scope; applications centered on those features are better served by a general-purpose ORM such as EF Core.

## System Monitoring

`OPNX.Lib.SystemMonitoring` periodically collects CPU, memory, process, network-interface, disk-volume, and platform-specific GPU data. It separates point-in-time `SystemResourceSnapshot` data from operational `SystemResourceState<TKey>`, while `SystemResourceStore<TKey>` shares the latest state for multiple servers or devices by key. Windows and Linux providers are available; individual metrics depend on platform support.

GPU metric availability depends on operating-system and driver support.

## Design Direction

- Product-specific logic stays outside the reusable infrastructure layer.
- Public services depend on logging abstractions rather than a concrete logging framework.
- Native runtimes such as FFmpeg remain separate in licensing and distribution responsibility.
- Source projects can be referenced individually; the current NuGet distribution is the aggregated `OPNX.Lib` package.

## Current Status

OPNX.Lib is under active development. Its public API is still being stabilized and the current package should be treated as a preview SDK for evaluation, integration testing, research, and early feedback.

## NuGet Package And Build

```powershell
dotnet add package OPNX.Lib --prerelease
dotnet build OPNX.Lib.slnx -c Debug
```

Requirements: .NET 10 SDK.

To create a distribution package, use the Release configuration:

```powershell
dotnet pack .\src\OPNX.Lib\OPNX.Lib.csproj -c Release -p:Platform=x64 -p:PreviewDate=20261106 -p:PreviewRevision=1
```

This example creates `OPNX.Lib.0.1.0-preview.20261106.1.nupkg`. Release controls build optimization; the `-preview` version suffix keeps the NuGet package a prerelease. By default, the date follows the local build date. Set the date and revision explicitly to keep the version consistent across packaging and validation, and choose a new revision for another published package on the same date.

Before publishing, add the output directory as a local NuGet source and restore/build a consuming application with that exact package version. Validate OPNX.UI.WPF in package-reference mode; Dev solutions referencing Lib source projects do not validate the package. Check native runtime requirements when running media and WebRTC features. After changing packaged documentation, rebuild the package so it includes the updated files.

README images use public absolute GitHub URLs so the same document can be included in the NuGet package. Commit and push the referenced assets together with this README, verify each public image URL, then check the packaged README in the NuGet Gallery preview before publishing. Newly added assets are not available at those URLs until pushed; Gallery rendering has not yet been verified.

## Source And Published Package Scope

Capabilities here describe current repository source; published NuGet APIs and dependencies may differ by version. Check the sample [Directory.Build.props](https://github.com/OPNXLabs/opnx-samples/blob/master/Directory.Build.props) for default pins. A default pin is not proof of public-feed restore or execution of current features. Current source mode and actual published-package mode require separate validation; samples do not cover every SDK capability.

## Samples And Documentation

Find eight runnable examples and current UI screenshots in [OPNX Samples](https://github.com/OPNXLabs/opnx-samples). They consume published NuGet packages and do not require private OPNX.V projects.

| Sample | What to evaluate |
| --- | --- |
| [`RtspViewer`](https://github.com/OPNXLabs/opnx-samples#run-rtsp-viewer) | RTSP input, FFmpeg decoding, MultiView layout, zoom, capture and detached video windows |
| [`WebRtcViewer`](https://github.com/OPNXLabs/opnx-samples#run-webrtc-viewer) | H.264 RTSP-to-WebRTC bridge, embedded WebView2/browser playback and receive statistics |
| [`PlaybackTimeline`](https://github.com/OPNXLabs/opnx-samples#run-playback-timeline) | Simulated multi-channel recordings/events, time navigation, selection and appearance settings |
| [`ControlGallery`](https://github.com/OPNXLabs/opnx-samples#run-control-gallery) | WPF input, selection, dates/time, tree/list search, paging, notifications and tray integration |
| [`SystemMonitoring`](https://github.com/OPNXLabs/opnx-samples#run-system-monitoring) | Live CPU, memory, current-process, network, disk-capacity and supported GPU metrics |
| [`2DMap`](https://github.com/OPNXLabs/opnx-samples#run-2d-map) | Floor-plan editing, shapes/images/text, polylines, JSON, undo/redo and blinking |
| [`ProtocolChat`](https://github.com/OPNXLabs/opnx-samples#run-protocol-chat) | TCP / Named Pipe / SharedMemory chat, shared request/response, timeout and cancellation logic |
| [`EntityStore`](https://github.com/OPNXLabs/opnx-samples#run-entitystore) | In-memory CRUD, immutable row changes, property notifications and tracked-instance identity |

The original five WPF samples share OPNX.UI styles, OPNX.V Dark / Graphite / Light themes and Blue / Teal / Amber accents. WebRtcViewer uses an HTML `<video>` player in WebView2; ProtocolChat and EntityStore are console examples. RtspViewer requires compatible FFmpeg native DLLs; WebRtcViewer requires the WebView2 Runtime and an H.264 source. PlaybackTimeline uses simulated data and does not play recorded media.

- [ONVIF client services](https://github.com/OPNXLabs/opnx-lib/blob/master/src/OPNX.Lib.Onvif/README.md)

## Evaluation And Code Reuse

- Personal learning, research, testing, and non-commercial evaluation are permitted.
- Internal non-production evaluation, proof of concept, and technical review by a commercial organization are also permitted under the license without separate written permission.
- Production use, customer-facing services, commercial/OEM integration, and redistribution require prior written permission.
- Permission to modify evaluation code does not grant permission to include it in a commercial product or redistribute modified copies.
- OPNX-owned code and dependencies have separate licenses. The repository's English license controls the final terms.

## Video Integration And Custom Development

OPNX works with customers to connect video to their existing systems and operator workflows. Start with a scoped paid proof of concept (PoC), then agree the development, integration, OEM supply or joint-development scope that the results support.

| Project need | Scope to discuss |
| --- | --- |
| VMS/NVR or an existing monitoring system | Camera connectivity, live viewing, recording/search and operator UI integration |
| RTSP/WebRTC streaming | Desktop or browser delivery, signaling and deployment constraints |
| AI or sensor events | Mapping external events to devices and timestamps, then connecting alarms and video review |
| Weather data and road-risk events | Data-source integration, event mapping and development/validation collaboration |

Object detection, black-ice detection and weather-linked road-risk handling are examples of potential project or validation work. They are not claims of completed field deployments, certification, validated safety performance or generally available OPNX features.

### From A Paid PoC To Delivery

1. Share the existing system, video/data interfaces, operator scenario and deployment constraints.
2. Agree a narrow paid PoC, inputs, deliverables and acceptance criteria before work begins.
3. Use the results to agree the implementation, delivery, source-code rights, support and commercial permissions in writing.

For a project discussion, contact **opnx@opnx.kr** or visit [OPNX](https://www.opnx.kr/). A useful first brief names the system to integrate, the expected input/output and one workflow to demonstrate. Do not send credentials or private footage in the initial inquiry.

Public SDK code and samples provide a technical evaluation entry point. Internal non-production evaluation is distinct from paid customer work; the public license does not authorize production, customer-facing use, commercial integration or redistribution. SDK-only licensing can also be discussed where it fits the project.

## License And Support

Discuss video integration, scoped paid PoCs, custom development, OEM delivery or joint development for your existing system. Development deliverables, permitted use/distribution, source-code delivery and modification rights, and support are agreed separately in writing. A project inquiry or PoC discussion does not itself grant these rights.

- Website: [OPNX](https://www.opnx.kr/)
- Project inquiries: **opnx@opnx.kr**

Source-available OPNX code is not open-source software. The public license permits learning, evaluation, research, testing and non-commercial use within its terms, including internal non-production evaluation, proof-of-concept work and technical review by commercial organizations. It does not permit production, customer-facing or revenue-generating use, redistribution, sublicensing or inclusion in a commercial product or service. Commercial use and redistribution require prior written permission. The English license controls; dependencies and third-party notices remain separate.

[License.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.txt) · [License.ko.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.ko.txt) · [THIRD-PARTY-NOTICES.md](https://github.com/OPNXLabs/opnx-lib/blob/master/THIRD-PARTY-NOTICES.md)

- Security: [SECURITY.md](https://github.com/OPNXLabs/opnx-lib/blob/master/SECURITY.md)
- Contributions: [CONTRIBUTING.md](https://github.com/OPNXLabs/opnx-lib/blob/master/CONTRIBUTING.md)

## Related Projects

- [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) — runnable examples
- `OPNX.UI` — reusable UI components for video clients
- `OPNX.V` — a video-platform application suite built on OPNX.Lib and OPNX.UI

---

> **“Have not I commanded thee? Be strong and of a good courage; be not afraid, neither be thou dismayed: for the LORD thy God is with thee whithersoever thou goest.”**
>
> — Joshua 1:9, King James Version (KJV)
