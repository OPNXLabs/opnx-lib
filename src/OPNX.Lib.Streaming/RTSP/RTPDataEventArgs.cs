namespace OPNX.Lib.Streaming.RTSP
{

    public class RTPDataEventArgs(ChannelTypes channelType, Memory<byte> data) : EventArgs
    {
        public ChannelTypes ChannelType { get; } = channelType;
        public Memory<byte> Data { get; } = data;
    }
}
