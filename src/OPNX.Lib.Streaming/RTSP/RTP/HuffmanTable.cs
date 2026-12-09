namespace OPNX.Lib.Streaming.RTSP.RTP
{


    public record struct HuffmanTable(
        byte[] Codelens,
        byte[] Symbols,
        byte Number,
        byte Class);
}
