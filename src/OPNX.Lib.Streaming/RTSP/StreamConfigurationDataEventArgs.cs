using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{
    public class StreamConfigurationDataEventArgs(ChannelTypes channelType, string payloadName, IStreamConfigurationData? streamConfigurationData) : EventArgs
    {
        public ChannelTypes ChannelType { get; } = channelType;
        public string PayloadName { get; } = payloadName;
        public IStreamConfigurationData? StreamConfigurationData { get; } = streamConfigurationData;
    }
}
