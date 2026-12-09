using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{

    public class StreamStoppedEventArgs(RTSPClientStopReason stopReason) : EventArgs
    {
        public RTSPClientStopReason StopReason { get; } = stopReason;
    }
}
