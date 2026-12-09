using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{

    public class SimpleDataEventArgs(List<ReadOnlyMemory<byte>> data, DateTime clockTimeStamp, ulong rtpTimeStamp, int baseClock, int payloadType) : EventArgs
    {
        public int PayloadType { get; } = payloadType;
        public int BaseClock { get; } = baseClock;
        public ulong RtpTimestamp { get; } = rtpTimeStamp;
        public DateTime ClockTimeStamp { get; } = clockTimeStamp;
        public List<ReadOnlyMemory<byte>> Data { get; } = data;
    }
}
