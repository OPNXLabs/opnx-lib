using OPNX.Lib.Streaming.RTSP.Sys;

namespace OPNX.Lib.Streaming.RTSP.RTP
{
    public record class RTPHeaderExtension(int Id, string Uri)
    {
        public RTPHeaderExtensionUri.Type? Type => RTPHeaderExtensionUri.GetType(Uri);
    }
}
