using OPNX.Lib.Streaming.RTSP.Sys;

namespace OPNX.Lib.Streaming.RTSP.RTP
{

    public class RTPHeaderExtensionUri
    {
        public enum Type
        {
            Unknown,
            AbsCaptureTime
        }

        private static Dictionary<string, Type> Types { get; } = new Dictionary<string, Type>() { { "http://www.webrtc.org/experiments/rtp-hdrext/abs-capture-time", Type.AbsCaptureTime } };

        public static Type? GetType(string uri)
        {
            return Types.TryGetValue(uri, out var type)
                ? type
                : Type.Unknown;
        }
    }
}
