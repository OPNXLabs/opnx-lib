namespace OPNX.Lib.Streaming.RTSP
{

    public record H264StreamConfigurationData : IStreamConfigurationData
    {
        public List<byte[]>? OutOfBandNal { get; init; }
    }
}
