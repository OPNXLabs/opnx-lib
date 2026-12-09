using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{


    public class NalUnitDataEventArgs(ChannelTypes channelType, string payloadName, bool isKeyFrame, IEnumerable<ReadOnlyMemory<byte>> data, uint timeStamp) : EventArgs
    {
        public ChannelTypes ChannelType { get; } = channelType;
        public uint TimeStamp { get; } = timeStamp;
        public IEnumerable<ReadOnlyMemory<byte>> Data { get; } = data;
        public bool IsKeyFrame { get; } = isKeyFrame;
        public string PayloadName { get; } = payloadName;
    }
}
