namespace OPNX.Lib.Streaming.RTSP.Commons.Interfaces
{

    public interface IRTSPClient
    {
        int EntityID { get; }

        string? URL { get; }

        double FPS { get; }
        double BitRate { get; }

        void Start();

        bool Stop(RTSPClientStopReason reason = RTSPClientStopReason.COMMAND);
    }
}
