using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{

    public record AacStreamConfigurationData : IStreamConfigurationData
    {
        public uint ObjectType { get; init; }
        public uint FrequencyIndex { get; init; }
        public uint SamplingFrequency { get; init; }
        public uint ChannelConfiguration { get; init; }
    }
}
