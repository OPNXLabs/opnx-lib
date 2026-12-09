using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{

    public record H265StreamConfigurationData : IStreamConfigurationData
    {
        public List<byte[]>? OutOfBandNal { get; init; }
    }
}
