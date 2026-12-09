using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{

    public class RTPDataEventArgs(ChannelTypes channelType, Memory<byte> data) : EventArgs
    {
        public ChannelTypes ChannelType { get; } = channelType;
        public Memory<byte> Data { get; } = data;
    }
}
