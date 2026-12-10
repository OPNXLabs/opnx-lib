namespace OPNX.Lib.Streaming.RTSP
{

    public record H265StreamConfigurationData : IStreamConfigurationData
    {
        public List<byte[]>? OutOfBandNal { get; init; }
    }
}
