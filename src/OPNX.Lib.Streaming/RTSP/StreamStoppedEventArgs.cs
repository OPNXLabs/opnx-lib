using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;

namespace OPNX.Lib.Streaming.RTSP
{

    public class StreamStoppedEventArgs(RTSPClientStopReason stopReason) : EventArgs
    {
        public RTSPClientStopReason StopReason { get; } = stopReason;
    }
}
