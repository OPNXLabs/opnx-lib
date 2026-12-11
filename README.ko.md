# OPNX.Lib

[English](https://github.com/OPNXLabs/opnx-lib/blob/master/README.md)

**실시간 영상 및 영상 보안 시스템을 구축하기 위한 C#/.NET SDK입니다.**

RTSP · RTP/RTCP · ONVIF · FFmpeg · H.264/H.265/H.266 · WebRTC · VMS · NVR

[NuGet](https://www.nuget.org/packages/OPNX.Lib) · [RTSP 샘플 실행](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#rtsp-viewer-실행) · [전체 샘플 보기](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md) · [상용 라이선스 및 개발 문의](#라이선스-및-지원)

## OPNX 활용 방식

공개 SDK와 실행 가능한 샘플로 기술을 평가한 뒤, 개발팀의 역량과 프로젝트 범위에 맞는 활용 방식을 선택할 수 있습니다.

| 활용 방식 | 적합한 경우 |
| --- | --- |
| 기술 평가·PoC | SDK 기능, 장비 호환성과 연동 가능성을 먼저 확인 |
| 상용 SDK 라이선스 | 자체 개발팀이 직접 애플리케이션을 개발 |
| 기술 지원·공동 개발 | 필요한 모듈, 장비 연동 또는 제품 개발 지원을 협의 |
| OEM 개발·공급 | 고객 요구에 맞는 제품 개발과 공급을 협의 |
| OPNX.V 제품 도입 | 제품 정보와 공급 방식 공개 후 별도 VMS 제품 도입을 검토 |

상용 사용과 재배포에는 사전 서면 허가가 필요합니다. 라이선스, 개발 범위와 지원 조건은 별도 계약으로 정하며, 공개 평가 라이선스가 운영 환경 사용 권한을 부여하지는 않습니다.

![OPNX.Lib와 OPNX.UI로 개발 중인 OPNX.V 다채널 라이브 모니터링](https://raw.githubusercontent.com/OPNXLabs/opnx-lib/master/docs/images/opnx-v-live-monitoring.png)

## OPNX.V를 구성하는 기반 기술

[OPNX.V](https://www.opnx.kr/)는 OPNX.Lib와 OPNX.UI를 기반으로 개발 중인 VMS/NVR 애플리케이션입니다. 다채널 라이브 모니터링, RTSP 및 ONVIF 카메라 연동, 스케줄·이벤트 녹화, Recorder 장애 복구, 녹화 보관기간 관리, 저장영상 검색·동기 재생, 영상 반출, RTSP/WebRTC 송출, 사용자·권한 관리, 레이아웃·투어, 로그 및 알람을 실제 제품 구조 안에서 통합하고 검증합니다.

OPNX.V는 WPF 클라이언트, 애플리케이션 및 서비스 로직, 장치 연동, 네트워크, 녹화·재생 오케스트레이션, 데이터 동기화와 서버 인프라를 C#/.NET 중심의 통합된 애플리케이션 스택으로 구성합니다. FFmpeg 같은 전문 네이티브 라이브러리는 미디어 처리에 적합한 영역에서 연동합니다.

OPNX.V는 OPNX.Lib와 OPNX.UI를 기반으로 개발하는 별도의 VMS 제품입니다. 애플리케이션 소스 코드는 공개하지 않으며, 제품 정보와 공급 방식은 별도로 안내할 예정입니다. 공개 SDK와 샘플은 OPNX.V 없이 사용할 수 있습니다.

## 여기서 시작하세요

Preview 패키지를 설치합니다.

```powershell
dotnet add package OPNX.Lib --prerelease
```

패키지 설치 후 영상을 가장 빠르게 확인하려면 [`OPNX.Samples.RtspViewer`](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.RtspViewer)부터 시작하세요. 공개된 OPNX 패키지로 RTSP 입력, FFmpeg 디코딩, WPF 영상 표시, 카메라 탐색과 구성 가능한 MultiView를 실행할 수 있습니다. 브라우저 기반 H.264 재생은 [`WebRtcViewer`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#webrtc-viewer-실행)에서 확인할 수 있습니다.

> **라이선스:** OPNX.Lib는 오픈 소스가 아닌 source-available 소프트웨어입니다. [License.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.txt)에 따라 학습, 연구, 테스트 및 비상업적 평가에 사용할 수 있습니다. 상업적 사용, 운영 환경 사용, 재배포 및 OEM 통합에는 OPNX의 사전 서면 허가가 필요합니다.
> 기업 내부의 비운영 평가·PoC·기술 검토도 허용됩니다. 상세 범위는 아래 평가 안내와 영문 라이선스를 확인하세요.

OPNX.Lib는 VMS, NVR, 스트리밍 서버, 장치 게이트웨이, 미디어 처리 서비스 및 모니터링 애플리케이션을 위한 모듈형 .NET 인프라 SDK입니다.

## 실시간 영상 시스템을 위한 통합 기반

OPNX.Lib는 일반적으로 여러 라이브러리와 많은 제품별 통합 코드가 필요한 기능을 하나의 일관된 기반으로 제공합니다.

- **완성도 높은 미디어 파이프라인** — FFmpeg 기반 오디오·비디오 디코딩과 인코딩, Pixel·Sample 변환, 필터링, Frame 처리 및 파일 Muxing을 제공합니다. Runtime과 Hardware가 지원하면 CUDA, DXVA2, D3D11VA 같은 Hardware Decode 경로도 사용할 수 있습니다.
- **Transport가 달라도 하나의 Protocol 모델** — TCP, Named Pipe, Shared Memory에서 동일한 Connection, Packet, Request/Response, Serialization, Timeout, Cancellation 및 수명주기 개념을 사용합니다. 메시지 계약을 다시 설계하지 않고 Network IPC, Local IPC 또는 고속 Memory 전송을 선택할 수 있습니다.
- **검색을 넘어 실제 제어까지 이어지는 영상 장치 연동** — ONVIF Discovery와 Service 초기화에서 Media Profile, RTSP URI, PTZ, Preset, Imaging, Relay 및 PullPoint Event까지 연결됩니다.
- **검증된 기반을 확장한 Streaming 구성요소** — SharpRTSP에서 파생된 RTSP/RTP 기반을 OPNX 환경에 맞게 수정·통합하고, Media Packet 처리와 WebRTC·DataChannel Adapter를 조합하여 Live, Recording 및 Playback 서비스를 구성할 수 있습니다.
- **상태를 가진 서버를 위한 인프라** — Entity 저장, EntityStore 동기화, Cascade, Transaction, Batch/Bulk 쓰기와 시스템 자원 모니터링이 장기 실행 서비스 안에서 함께 동작하도록 설계되어 있습니다.

## 주요 기능

- 수명주기, 직렬화, 압축, 리플렉션 및 공통 유틸리티
- TCP, Named Pipe, Shared Memory, 패킷 프레이밍 및 소유권 기반 바이너리 페이로드 전송
- FFmpeg, OpenCV, SkiaSharp 기반 미디어 처리
- SharpRTSP 기반을 수정·확장한 RTSP/RTP와 Preview WebRTC·DataChannel 인프라
- ONVIF 검색, Media, PTZ, Preset, Imaging, Relay 및 PullPoint Event
- PostgreSQL/MySQL 엔티티 저장, 트랜잭션, Cascade, Batch 및 Multi-row Bulk Insert
- Windows/Linux 시스템 자원 모니터링

## 프로젝트 모듈

| 모듈 | 역할 |
| --- | --- |
| `OPNX.Lib.Common` | 공통 자료형, 수명주기, 직렬화, 리플렉션 및 유틸리티 |
| `OPNX.Lib.Network` | TCP, Named Pipe, Shared Memory, 패킷과 연결 관리 |
| `OPNX.Lib.Maps` | UI 독립 지도 계약, 좌표·도형·마커 스타일 및 상호작용 이벤트 |
| `OPNX.Lib.Media` | 인코딩, 디코딩, 변환, 필터링, Muxing 및 미디어 데이터 처리 |
| `OPNX.Lib.Streaming` | SharpRTSP 파생 RTSP/RTP와 WebRTC·DataChannel 전송 구성요소 |
| `OPNX.Lib.Onvif` | ONVIF 검색과 네트워크 영상 장치 SOAP 클라이언트 |
| `OPNX.Lib.Data` | PostgreSQL/MySQL용 EntityStore 및 경량 ORM |
| `OPNX.Lib.SystemMonitoring` | 시스템 자원 수집, 상태 모델 및 저장소 |
| `OPNX.Lib` | 주요 모듈을 포함하는 통합 SDK 패키지 |

## 지도 공통 계약 및 HTTP 프록시

`OPNX.Lib.Maps`는 UI와 독립적인 `IMapView`, 지리·이미지 좌표, 범위, 마커·도형·스타일, 상호작용 이벤트, 아이템 추적 및 마커 깜빡임 계약을 제공합니다. 지도 렌더러·공급자 SDK·지도 데이터는 포함하지 않습니다. 통합 SDK 소스 프로젝트에 포함되며 별도 NuGet 패키지는 아닙니다. 최신 API가 필요한 경우 선택한 게시 패키지에 실제로 포함되어 있는지 확인하십시오.

`OPNX.Lib.Network.Protocol.HttpProxy`는 HTTPS CONNECT, 요청 허가 및 동시 연결 제한을 포함하는 범용 HTTP 프록시 서버·세션 기반입니다. 공급자·도메인 정책과 장치 등록은 애플리케이션에서 담당합니다. OPNX.V의 MapServer가 WPF 지도 어댑터에 이 경로를 제공하며 공급자의 인증과 이용 조건은 그대로 적용됩니다. HTTP 프록시는 오프라인 타일 생성기나 기본 무제한 인터넷 게이트웨이가 아닙니다.

## 미디어 처리

`OPNX.Lib.Media`는 특정 Player나 Recorder에 묶인 기능이 아니라 재사용 가능한 FFmpeg 기반 구성요소를 제공합니다.

| 영역 | 제공 구성요소 |
| --- | --- |
| Video | Decode, Encode, Pixel Format·크기 변환, Filtering, Frame Pooling 및 Muxing |
| Audio | Decode, Encode, Sample Format·Rate·Channel 변환 및 Frame 처리 |
| Hardware 경로 | 지원 환경에서 CUDA, DXVA2 및 D3D11VA 선택과 Fallback |
| Image 처리 | 변환 및 이미지 작업을 위한 OpenCV·SkiaSharp 연동 |
| Runtime 통합 | 명시적인 FFmpeg Native Library 초기화와 결정적인 자원 해제 |

따라서 제품 역할을 라이브러리에 고정하지 않으면서 Live Viewer, Transcoder, Recorder, Thumbnail 생성기, 영상 분석 전처리 및 Streaming Gateway의 미디어 계층으로 사용할 수 있습니다.

`FFmpegVideoDecoder.Initialize(codecID, extraData)`로 디코딩 전에 SPS/PPS/VPS 등의 코덱 초기 정보를 적용할 수 있으며 Boolean 반환값으로 성공 여부를 확인합니다. 디코더 소유 스레드에서 호출하고 `Decode`·`Dispose`와 동시에 실행하지 마십시오. 독립적인 디코딩 흐름마다 별도 디코더 인스턴스를 사용하며 초기 정보는 여러 인스턴스에 전달할 수 있습니다.

### Remux와 자막

`FFmpegVideoMuxer`는 Encode 모드와 `FFmpegVideoMuxerMode.Remux` 모드를 제공합니다. Remux는 압축된 영상 Packet과 입력 Time Base를 받아 디코딩·재인코딩 없이 컨테이너에 기록합니다. `EnableSubtitles`와 `TryMuxingSubtitle`을 통해 시간 정보를 가진 자막을 추가할 수 있습니다. 출력 컨테이너와 코덱의 호환성 및 필요한 FFmpeg 구성은 호출자가 선택합니다.

현재 소스는 `FFmpeg.AutoGen 9.0.1.1`을 사용합니다. 네이티브 FFmpeg는 별도 준비하고 바인딩이 요구하는 ABI와 프로세스 아키텍처를 맞춰야 합니다. 예전 패키지용 FFmpeg DLL을 최신 소스에 그대로 사용하는 것으로 가정하지 마세요.

## 통합 Network 및 IPC Protocol

`OPNX.Lib.Network`는 애플리케이션 Protocol과 실제 Transport를 분리합니다.

| Transport | 대표 용도 |
| --- | --- |
| TCP | 서로 다른 장비 또는 독립 배포 서비스 간 통신 |
| Named Pipe | 운영체제 IPC 특성을 사용하는 로컬 프로세스 간 통신 |
| Shared Memory | 불필요한 복사와 Socket 비용을 줄여야 하는 대용량 로컬 전송 |

각 Transport는 공통 Packet Framing과 Protocol 동작을 공유합니다. Typed Serialization, Request/Response 연결, 비동기 송수신, Cancellation, Timeout, Connection 수명주기 및 Payload 제한을 같은 방식으로 다룰 수 있으므로 배포 경계가 바뀌어도 메시지 모델을 유지할 수 있습니다.

### 파일 전송과 버퍼 소유권

`Protocol.FileTransfer`의 `FileTransferServer`, `FileTransferClient`와 Session은 파일 준비, 다운로드, 진행 상태 및 취소를 제공합니다. 독립 TCP 연결 또는 기존 OPNX TCP 연결에 Session을 구성할 수 있으며 파일 접근 범위는 서버의 옵션·요청 처리 정책으로 정합니다.

TCP와 SharedMemory의 `SendOwnedDataAsync`는 `IMemoryOwner<byte>` 버퍼를 전달받습니다. 호출 후 성공·실패 여부와 관계없이 소유권은 송신 경로로 이전되므로 호출자가 반환된 버퍼를 재사용하거나 다시 Dispose하면 안 됩니다. SharedMemory의 원본 바이트 경로는 직렬화·재압축을 생략하고 기존 Packet Framing을 유지합니다.

### HTTP 프록시

`Protocol.HttpProxy.HttpProxyServer`는 HTTP 요청 전달과 HTTPS `CONNECT` 터널을 제공합니다. `HttpProxyOptions`로 선택적 인증, 목적지 접근 정책, 동시 연결·요청 크기 제한과 Header·연결·유휴 시간제한을 설정합니다. 외부 HTTP 연결을 재사용하며 서버 종료 시 활성 연결과 비동기 작업을 정리합니다.

기본 수신 주소는 Loopback입니다. `AuthorizeRequestAsync`를 지정하지 않으면 요청을 거부하므로 애플리케이션에서 허용할 목적지를 정의해야 합니다. `AuthenticateAsync`로 프록시 자격 증명을 추가 검증할 수 있습니다. HTTPS `CONNECT`는 TLS 트래픽을 복호화하지 않고 터널로 전달합니다. OPNX Packet Protocol의 Transport와는 별도의 HTTP 프록시 API입니다.

Windows 공통 API에는 작업표시줄 Application ID와 창 알림을 위한 `Win32` Helper도 포함됩니다.

## 실시간 Streaming

`OPNX.Lib.Streaming`은 RTSP/RTP 기반 영상 전송과 WebRTC Adapter를 위한 구성요소를 제공합니다. 완성된 VMS 제품 동작을 강제하지 않고 Client, Server, Session, Transport와 Payload 처리 요소를 조합해 Live, Recording 및 Playback 경로를 구성하는 방식입니다.

| 영역 | 제공 구성요소 |
| --- | --- |
| RTSP | Client·Server, 요청·응답 Message, Basic·Digest 인증과 Session 처리 |
| RTP/RTCP | UDP·Interleaved Transport, Packet 처리, Timestamp 및 Control 흐름 |
| Media Payload | H.264, H.265/HEVC, H.266/VVC, JPEG, AAC 및 G.711 계열 처리 |
| SDP | Session Description Parsing과 Media 정보 연결 |
| WebRTC | DataChannelDotnet Peer Connection 및 Kestrel·.NET 기본 WebSocket 시그널링 |

WebRTC 시그널링은 ASP.NET Core 10 공유 프레임워크를 사용합니다. 설치 프로그램에 ASP.NET Core 10 런타임을 포함하거나 자체 포함 방식으로 게시하세요.

RTSP, RTP/RTCP, SDP 및 Client·Server 처리 코드의 일부는 [SharpRTSP](https://github.com/ngraziano/SharpRTSP)에서 파생되었습니다. SharpRTSP는 MIT License로 제공되며 OPNX는 이를 프로젝트 Namespace와 Runtime 구조에 통합하고, Nullable·Logging 추상화, Media Payload 처리와 안정성 관련 코드를 수정·확장했습니다. 원본에서 파생된 부분에는 SharpRTSP의 저작권과 MIT License가 계속 적용되며, 자세한 출처와 고지는 [THIRD-PARTY-NOTICES.md](https://github.com/OPNXLabs/opnx-lib/blob/master/THIRD-PARTY-NOTICES.md)와 [SharpRTSP MIT License](https://github.com/OPNXLabs/opnx-lib/blob/master/third_party_licenses/SharpRTSP-MIT.txt)에서 확인할 수 있습니다.

WebRTC 구성요소는 OPNX.V StreamingServer에 통합되어 사용되며 공개 API는 Preview 상태입니다. 현재 미디어 Track은 H.264 영상과 PCMU 오디오를 RTP로 전달합니다. RTSP의 H.265/H.266 등 Payload 지원이 WebRTC에서도 동일하게 제공된다는 의미는 아닙니다. 현재 README의 RTSP 지원 설명은 독립적인 모든 프로토콜 코드를 OPNX가 처음부터 작성했다는 의미가 아니며, OPNX.Lib의 source-available 정책이 SharpRTSP 원저작물의 MIT License를 대체하지 않습니다.

## ONVIF 장치 연동

`OPNX.Lib.Onvif`는 다음 기능을 제공합니다.

- 취소, 중복 제거 및 제한된 재시도를 지원하는 WS-Discovery
- Device Service 초기화와 장치가 제공하는 서비스 주소 확인
- Media Profile 및 RTSP Stream URI 조회
- PTZ 이동·정지 및 Preset 제어
- Focus와 Iris 제어
- Relay 출력 및 PullPoint Event 구독
- 통합 테스트용 모의 카메라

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

항상 `InitializeAsync`가 확인한 서비스 주소를 사용해야 합니다. 장치가 광고하지 않는 선택 서비스는 `null`로 제공됩니다. 자세한 내용은 [ONVIF 모듈 문서](https://github.com/OPNXLabs/opnx-lib/blob/master/src/OPNX.Lib.Onvif/README.md)를 참고하십시오.

ONVIF는 ONVIF, Inc.의 상표입니다. 이 프로젝트는 ONVIF와 제휴하거나 보증받은 프로젝트가 아닙니다.

## 데이터베이스 및 엔티티 저장소

`OPNX.Lib.Data`는 Attribute 기반 Mapping, Typed Query, 동기·비동기 CRUD, 부분 Update, EntityStore 동기화, Foreign Key와 Cascade 정책, 취소 및 Callback 기반 Transaction을 제공하는 경량 데이터 계층입니다. PostgreSQL과 MySQL은 동일한 엔티티·쿼리 계약을 사용하고 SQL Generator가 Database별 SQL과 Parameter를 생성합니다.

### 범용 엔티티 계약

데이터 계약은 역할에 따라 분리되어 있으므로 기존의 int 키 엔티티뿐 아니라 다른 프로젝트의 다양한 Schema에도 적용할 수 있습니다.

| 계약 | 용도 |
| --- | --- |
| `IDatabaseEntity` | 모든 Database Mapping 모델의 최소 Marker 계약 |
| `IKeylessEntity` | Primary Key가 필요 없는 조회 전용 모델 |
| `IEntity<TKey>` | `int`, `long`, `Guid`, `string` 등 명시적인 키를 가진 엔티티 |
| `IEntity` | int 키를 사용하는 기존 프로젝트를 위한 편의 계약 |
| `IAuditableEntity` | 생성·수정 시각 같은 감사 정보 |
| `ISoftDeletableEntity` | 논리 삭제 정책 |

감사와 논리 삭제는 독립 계약이므로 모든 테이블에 강제되지 않습니다. Append-only 로그나 외부 Schema처럼 UpdateTime 또는 IsDeleted가 필요 없는 데이터도 별도 우회 없이 표현할 수 있습니다.

### Typed Query와 SQL Generator

`SelectQuery<T>`는 문자열 SQL을 애플리케이션에 흩뿌리지 않고 조건, 범위, 집합, 정렬 및 페이지를 타입으로 구성합니다.

일반·그룹 조건에 직접 매핑된 엔티티 속성을 사용할 수 있습니다. PostgreSQL 시간대 포함 컬럼은 동기·비동기 조회에서 UTC 시각을 유지하며, 결과의 중복 컬럼명은 고유한 이름으로 구분합니다.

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

동일한 Query 모델로 `Select`, `Count`, `First`, `FirstOrDefault`, `Any`, 다중 정렬과 안정적인 페이징을 수행할 수 있습니다. 값은 Parameter로 전달되며 PostgreSQL과 MySQL Generator가 식별자와 SQL 문법 차이를 처리합니다.

### CRUD, 부분 Update 및 EntityStore

전체 Update와 함께 지정한 Property만 변경하는 부분 Update를 지원합니다.

```csharp
await databaseService.UpdateEntityAsync<UserSettings, int>(
    settings,
    cancellationToken,
    entity => entity.Theme,
    entity => entity.Language);
```

Database 작업이 성공하면 설정된 `EntityStore`가 Insert, Update, Delete 결과와 변경 이벤트를 동기화합니다. EntityStore는 단순 Cache가 아니라 키 기반 검색, 상태 공유 및 서버·클라이언트 같은 장기 실행 구성요소의 후속 변경 흐름을 위한 메모리 상태 저장소로 사용할 수 있습니다.

EntityStore는 Entity Type과 Key별로 하나의 원본 Instance를 유지합니다. 조회와 UI Binding에는 이 원본을 사용하고, 신규 저장은 `EntityStore`가 연결되지 않은 새 Entity로, 수정은 새 Entity 또는 `Clone()`으로 만든 편집본으로 요청합니다. Aggregate 저장은 필요한 Child Collection을 완성한 Parent를 한 번 전달하며, Child를 미리 EntityStore에 추가하지 않습니다. Database Service의 Cascade가 FK를 설정하고 각 Row를 순서대로 저장합니다.

`EntityChanged`는 엔티티 종류·키·변경 종류·변경 전후 값·변경된 속성 이름을 제공합니다. 현재 객체가 필요한 소비자는 아래 예시처럼 EntityStore에서 조회합니다.

외래 키 변경 후에는 연결된 엔티티의 탐색 속성도 갱신됩니다. 이 동작은 추가 데이터베이스 행을 수정하지 않습니다.

```csharp
databaseService.EntityChanged += (_, change) =>
{
    if (change.Is<Device>() && change.IsChanged(nameof(Device.ConnectionState)))
    {
        Device? current = change.FindCurrent<Device, int>(databaseService.EntityStore);
    }
};
```

DB 저장 성공 후 EntityStore 동기화에 실패하면 `EntityStoreSynchronizationFailed`가 발생합니다. 애플리케이션에서 재조회·복구를 처리해야 하며, 재접속한 클라이언트는 연결 중 놓친 변경을 재조회할 수 있습니다.

```csharp
await databaseService.ExecuteInTransactionAsync(async (service, cancellationToken) =>
{
    await service.InsertEntityAsync<User, int>(user, cancellationToken);
    await service.InsertEntityAsync<UserPermission, int>(permission, cancellationToken);
    await service.UpdateEntityAsync<UserSettings, int>(setting, cancellationToken);
});
```

Callback이 성공하면 Commit하고 실패하면 Rollback합니다. 하나의 Transaction 내부 명령은 동일 Connection을 공유하므로 순차적으로 `await`해야 하며 `Task.WhenAll` 같은 병렬 실행은 지원하지 않습니다. 일반 CRUD는 기존처럼 생성 ID, EntityStore, Cascade 및 변경 이벤트 흐름을 유지합니다.

### Batch와 Bulk Insert

Batch 작업은 일반 엔티티 작업을 하나의 Transaction에서 순차 실행합니다. 생성 ID, EntityStore 동기화 및 Cascade 처리를 유지합니다.

Bulk Insert는 생성 ID, EntityStore 또는 Cascade가 필요 없는 Append-only 메타데이터·Telemetry·대용량 기록을 위한 명시적 허용 경로입니다. PostgreSQL과 MySQL에서 Parameter 기반 Multi-row `INSERT`를 제한된 Chunk로 나누어 실행하며 전체 입력은 하나의 Transaction으로 처리합니다.

```csharp
[EntityTable("analysis_metadata", SupportsBulkInsert = true)]
public sealed class AnalysisMetadata : Entity
{
}

await databaseService.BulkInsertAsync(metadataItems);
```

| 기능 | Batch Insert | Bulk Insert |
| --- | --- | --- |
| SQL 실행 | 엔티티별 Insert | Multi-row Insert |
| Transaction | 전체 입력당 1개 | 전체 입력당 1개 |
| 생성 ID | 엔티티에 반영 | 반환·반영하지 않음 |
| EntityStore | 동기화 | 갱신하지 않음 |
| Cascade | 지원 | 미지원 |
| 용도 | 상태를 가진 업무 엔티티 | Append-only 대용량 데이터 |

### 의도적인 범위

OPNX.Lib.Data는 EF Core 전체를 대체하기보다 상태 기반 서비스에 필요한 예측 가능한 데이터 작업을 작은 표면적으로 제공하는 것을 목표로 합니다. Attribute Mapping, Typed CRUD, Query Generator, Transaction, Cascade, EntityStore, 부분 Update, Batch 및 Bulk에 집중하며 LINQ 전체 번역, Lazy Loading, Migration, 복잡한 관계 Graph 추적은 범위에 포함하지 않습니다. 이런 기능이 중심인 애플리케이션에는 EF Core 같은 범용 ORM이 더 적합합니다.

## 시스템 모니터링

`OPNX.Lib.SystemMonitoring`은 Platform Provider를 통해 CPU, 메모리, Process, 네트워크 Interface, 디스크 Volume 및 플랫폼별 GPU 자원을 주기적으로 수집합니다. 수집 시점의 `SystemResourceSnapshot`과 운영 상태인 `SystemResourceState<TKey>`를 분리하고, `SystemResourceStore<TKey>`를 통해 여러 서버·장치의 최신 상태를 Key 기준으로 공유할 수 있습니다. Windows와 Linux Provider가 있으며 세부 Metric 지원 범위는 플랫폼에 따라 다릅니다.

GPU 지표의 제공 여부는 운영체제와 드라이버에 따라 달라집니다.

## 설계 방향

- 제품 고유 로직과 재사용 가능한 인프라를 분리합니다.
- 공개 서비스는 특정 Logging Framework 대신 Logging 추상화에 의존합니다.
- FFmpeg 같은 Native Runtime은 라이선스와 배포 책임을 OPNX 코드와 분리합니다.
- 소스 프로젝트는 모듈별로 참조할 수 있으며 현재 NuGet 배포 단위는 통합 `OPNX.Lib` 패키지입니다.

## 현재 상태

OPNX.Lib는 활발히 개발 중이며 공개 API를 안정화하고 있습니다. 현재 패키지는 평가, 통합 테스트, 연구 및 초기 피드백을 위한 Preview SDK로 보아야 합니다.

## NuGet 패키지 및 빌드

```powershell
dotnet add package OPNX.Lib --prerelease
dotnet build OPNX.Lib.slnx -c Debug
```

요구 사항은 .NET 10 SDK입니다.

배포 패키지는 Release 구성으로 생성합니다.

```powershell
dotnet pack .\src\OPNX.Lib\OPNX.Lib.csproj -c Release -p:Platform=x64 -p:PreviewDate=20261106 -p:PreviewRevision=1
```

위 예시는 `OPNX.Lib.0.1.0-preview.20261106.1.nupkg`를 생성합니다. Release는 빌드 최적화를 위한 구성이며 버전의 `-preview` 접미사는 NuGet 패키지를 사전 릴리스로 유지합니다. 날짜 기본값은 로컬 빌드 날짜입니다. 패키징과 검증에 같은 버전을 사용하도록 날짜와 Revision을 명시하고, 같은 날짜에 다른 패키지를 게시할 때는 Revision을 올립니다.

게시 전에는 출력 디렉터리를 로컬 NuGet Source로 추가하고 소비 애플리케이션이 해당 패키지의 정확한 버전을 사용하도록 Restore·Build합니다. OPNX.UI.WPF는 PackageReference 모드로 검증해야 하며, Lib 소스를 직접 참조하는 Dev 솔루션만으로는 패키지를 검증할 수 없습니다. Media·WebRTC 기능 실행 시에는 네이티브 런타임 요구사항도 확인합니다. 패키지에 포함되는 문서를 수정했다면 변경된 파일이 반영되도록 패키지를 다시 생성해야 합니다.

## 소스와 배포 패키지의 기능 범위

이 README의 기능 설명은 현재 저장소 소스를 기준으로 합니다. 이미 게시된 Preview NuGet 패키지는 이전 API와 의존성을 포함할 수 있습니다. 패키지 설치 시 선택한 버전의 릴리스와 의존성을 확인하세요. 공개 Samples는 재현 가능한 실행을 위해 OPNX.Lib `0.1.0-preview.20261119.1`과 OPNX.UI.WPF `0.1.0-preview.20261201.5`을 사용합니다. `2DMap`처럼 개별 프로젝트에서 패키지 버전을 재정의할 수 있습니다. 현재 기준 버전은 Samples의 [Directory.Build.props](https://github.com/OPNXLabs/opnx-samples/blob/master/Directory.Build.props)를 확인하세요. 최신 소스 기능 전체를 보여주는 샘플 모음은 아닙니다.

## 샘플 및 문서

공개 NuGet을 사용하는 8개 실행 예제와 현재 UI 캡처는 [OPNX Samples](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md)에서 확인할 수 있습니다. 비공개 OPNX.V 프로젝트는 필요하지 않습니다.

| 샘플 | 확인할 기능 |
| --- | --- |
| [`RtspViewer`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#rtsp-viewer-실행) | RTSP 수신·FFmpeg 디코딩·MultiView 배치·줌·캡처·영상 창 분리 |
| [`WebRtcViewer`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#webrtc-viewer-실행) | H.264 RTSP→WebRTC 중계·WebView2/브라우저 재생·수신 통계 |
| [`PlaybackTimeline`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#playback-timeline-실행) | 모의 다채널 녹화·이벤트·시간 탐색·선택·표시 설정 |
| [`ControlGallery`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#control-gallery-실행) | WPF 입력·선택·날짜/시간·트리/목록 검색·페이징·알림·트레이 |
| [`SystemMonitoring`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#system-monitoring-실행) | 실시간 CPU·메모리·현재 프로세스·네트워크·디스크 용량·지원 GPU 지표 |
| [`2DMap`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#2dmap-실행) | 도면 편집·도형·이미지·문자·폴리라인·JSON·Undo/Redo·깜빡임 |
| [`ProtocolChat`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#protocol-chat-실행) | TCP·Named Pipe·SharedMemory 공통 채팅·요청응답·시간 초과·취소 |
| [`EntityStore`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#entitystore-실행) | 인메모리 CRUD·불변 변경 정보·속성 알림·추적 객체 동일성 |

기존 다섯 WPF 샘플은 OPNX.UI 공통 스타일과 OPNX.V Dark / Graphite / Light 테마, Blue / Teal / Amber 강조색을 사용합니다. WebRtcViewer의 영상 재생은 WebView2의 HTML `<video>`가 담당하며, ProtocolChat과 EntityStore는 콘솔 예제입니다. RtspViewer는 호환되는 FFmpeg 네이티브 DLL이 필요하고 WebRtcViewer는 WebView2 Runtime과 H.264 소스가 필요합니다. PlaybackTimeline은 모의 데이터 UI이며 실제 녹화 영상은 재생하지 않습니다.

- [ONVIF 클라이언트 서비스](https://github.com/OPNXLabs/opnx-lib/blob/master/src/OPNX.Lib.Onvif/README.md)

## 평가와 코드 활용 범위

- 개인 학습, 연구, 테스트와 비상업적 평가에 사용할 수 있습니다.
- 기업 내부의 비운영 평가, PoC와 기술 검토도 라이선스에 따라 별도 서면 허가 없이 가능합니다.
- 실제 운영, 고객 대상 서비스, 상용 제품·OEM 통합과 재배포에는 사전 서면 허가가 필요합니다.
- 평가용 코드 수정 권한이 상용 제품에 코드를 포함하거나 수정본을 재배포할 권한까지 부여하지는 않습니다.
- OPNX 소유 코드와 의존성의 라이선스는 각각 적용됩니다. 최종 조건은 저장소의 영문 라이선스를 확인하세요.

## 라이선스 및 지원

자체 제품 개발을 위한 SDK 라이선스, 기술 지원, 장비 연동, 공동 개발 및 OEM 공급을 상담할 수 있습니다. 사용·배포 권한과 개발 결과물, 지원 범위는 별도 계약으로 정합니다. OEM 프로젝트의 소스 제공과 수정 권한도 개별 계약으로 정하며, OPNX.V 제품 정보와 공급 방식은 별도로 안내할 예정입니다.

OPNX.Lib는 source-available이지만 permissive 오픈 소스 라이선스가 아닙니다. 상업적 사용, 재배포, OEM 통합 또는 상용 제품 포함에는 OPNX의 사전 서면 허가가 필요합니다. [License.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.txt), [License.ko.txt](https://github.com/OPNXLabs/opnx-lib/blob/master/License.ko.txt), [THIRD-PARTY-NOTICES.md](https://github.com/OPNXLabs/opnx-lib/blob/master/THIRD-PARTY-NOTICES.md)를 확인하십시오.

- 웹사이트: [https://www.opnx.kr/](https://www.opnx.kr/)
- 문의: `opnx@opnx.kr`
- 보안: [SECURITY.ko.md](https://github.com/OPNXLabs/opnx-lib/blob/master/SECURITY.ko.md)
- 기여: [CONTRIBUTING.ko.md](https://github.com/OPNXLabs/opnx-lib/blob/master/CONTRIBUTING.ko.md)

## 관련 프로젝트

- [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) — 실행 가능한 예제
- `OPNX.UI` — 영상 클라이언트용 재사용 UI 구성요소
- `OPNX.V` — OPNX.Lib와 OPNX.UI 기반 영상 플랫폼 애플리케이션 제품군

---

> **“강하고 담대하라. 두려워하지 말며 놀라지 말라.”**
>
> — 여호수아 1:9
