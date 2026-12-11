# OPNX.Lib

[한국어](https://github.com/OPNXLabs/opnx-lib/blob/master/README.ko.md)

**A C#/.NET SDK for building real-time video and video-surveillance systems.**

RTSP · RTP/RTCP · ONVIF · FFmpeg · H.264/H.265/H.266 · WebRTC · VMS · NVR

[NuGet](https://www.nuget.org/packages/OPNX.Lib) · [Run the RTSP sample](https://github.com/OPNXLabs/opnx-samples#run-rtsp-viewer) · [Explore all samples](https://github.com/OPNXLabs/opnx-samples) · [Commercial licensing and development inquiries](#license-and-support)

## Build With OPNX

Start with the public SDKs and runnable samples to evaluate the technology, then choose an approach that fits your team and project.

| Approach | When to choose it |
| --- | --- |
| Evaluation and proof of concept | Check SDK capabilities, device compatibility and integration feasibility |
| Commercial SDK licensing | Develop your own application with your own team |
| Technical support and joint development | Discuss help with selected modules, device integrations or product development |
| OEM development and supply | Discuss a product built and supplied to your requirements |
| OPNX.V product adoption | Consider the separate VMS product once product information and availability are announced |

Commercial use and redistribution require prior written permission. Licensing, development scope and support terms are agreed separately; the public evaluation license does not grant production rights.

![OPNX.V multi-channel live monitoring built with OPNX.Lib and OPNX.UI](https://raw.githubusercontent.com/OPNXLabs/opnx-lib/master/docs/images/opnx-v-live-monitoring.png)

## Powering OPNX.V

[OPNX.V](https://www.opnx.kr/) is a VMS/NVR application under active development on OPNX.Lib and OPNX.UI. It is the integration proving ground for multi-channel live monitoring, RTSP/ONVIF camera connectivity, scheduled/event recording, recorder recovery, recording retention, recorded-video search and synchronized playback, video export, RTSP/WebRTC distribution, user/permission management, layouts/tours, logs, and alarms.

OPNX.V uses a unified C#/.NET application stack across its WPF clients, application and service logic, device integration, networking, recording and playback orchestration, data synchronization, and server infrastructure. Specialized native libraries such as FFmpeg are integrated where appropriate for media processing.

OPNX.V is a separate VMS product built on OPNX.Lib and OPNX.UI. Its application source code will remain private. Product information and availability will be announced separately; the public SDKs and samples can be used without OPNX.V.

## Start Here

Install the preview package:

```powershell
dotnet add package OPNX.Lib --prerelease
```

For the shortest path from package to working video, start with [`OPNX.Samples.RtspViewer`](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.RtspViewer). It demonstrates RTSP input, FFmpeg decoding, WPF video presentation, camera navigation, and a configurable multi-view using published OPNX packages. For H.264 browser playback, try [`WebRtcViewer`](https://github.com/OPNXLabs/opnx-samples#run-webrtc-viewer).

> **License:** OPNX.Lib is source-available, not open-source. Learning, research, testing, and non-commercial evaluation are permitted under [License.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.txt). Commercial use, production use, redistribution, and OEM integration require prior written permission from OPNX.
> Internal non-production evaluation, proof of concept, and technical review by commercial organizations are also permitted. See the evaluation guidance below and the English license for scope.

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

## Source And Published Package Scope

Capabilities in this README describe current repository source. Previously published preview NuGet packages may contain earlier APIs and dependencies; check the selected version and its dependency graph. Public Samples use OPNX.Lib `0.1.0-preview.20261119.1` and OPNX.UI.WPF `0.1.0-preview.20261201.5` for reproducible execution. Individual projects such as `2DMap` can override these pins. Check the Samples [Directory.Build.props](https://github.com/OPNXLabs/opnx-samples/blob/master/Directory.Build.props) for the current pins; the samples do not demonstrate every capability in current source.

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

## License And Support

Discuss commercial SDK licensing, technical support, device integration, joint development or OEM supply with OPNX. Usage and distribution rights, deliverables and support scope are defined by a separate agreement. Source-code delivery and modification rights for OEM projects are also agreed separately. OPNX.V product information and availability will be announced separately.

OPNX.Lib is source-available but is not permissively licensed open-source software. Commercial use, redistribution, OEM integration, or inclusion in commercial products requires prior written permission from OPNX. See [License.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.txt), [License.ko.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.ko.txt), and [THIRD-PARTY-NOTICES.md](https://github.com/OPNXLabs/opnx-lib/blob/master/THIRD-PARTY-NOTICES.md).

- Website: [https://www.opnx.kr/](https://www.opnx.kr/)
- Contact: `opnx@opnx.kr`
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
