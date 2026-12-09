using OPNX.Lib.Common.Primitives.Media;
using System.Runtime.Serialization;

namespace OPNX.Lib.Streaming.RTSP.Commons
{

    [DataContract]
    public class AudioTrack
    {
        [DataMember(Order = 1)]
        public CodecId Codec { get; set; } = CodecId.PCMU;

        public int PayloadType => Codec switch
        {
            CodecId.PCMU => (int)AudioPayloadType.PCMU,
            CodecId.PCMA => (int)AudioPayloadType.PCMA,
            CodecId.AAC => (int)AudioPayloadType.AAC,
            _ => throw new NotSupportedException($"Unsupported audio codec: {Codec}")
        };
    }
}
