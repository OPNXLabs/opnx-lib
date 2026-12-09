using OPNX.Lib.Common.Primitives.Media;
using System.Runtime.Serialization;

namespace OPNX.Lib.Streaming.RTSP.Commons
{

    [DataContract]
    public class VideoTrack
    {
        [DataMember(Order = 1)]
        public CodecId Codec { get; set; } = CodecId.H264;

        public int PayloadType => Codec switch
        {
            CodecId.H264 => (int)VideoPayloadType.H264,
            CodecId.H265 => (int)VideoPayloadType.H265,
            CodecId.MJPEG => (int)VideoPayloadType.MJPEG,
            CodecId.AV1 => (int)VideoPayloadType.AV1,
            _ => throw new NotSupportedException($"Unsupported video codec: {Codec}")
        };
    }
}
