using OPNX.Lib.Common.Primitives.Media;

namespace OPNX.Lib.Streaming.RTSP.Generic
{
    public readonly struct OBUHeader(byte headerByte)
    {
        private readonly byte headerByte = headerByte;

        /// <summary>OBU Forbidden Bit (bit 7)</summary>
        public bool ObuForbiddenBit => (headerByte & 0b1000_0000) != 0;

        /// <summary>OBU Type (bits 6~3)</summary>
        public byte ObuType => (byte)((headerByte >> 3) & 0b0000_1111);

        /// <summary>OBU Extension Flag (bit 2)</summary>
        public bool ObuExtensionFlag => (headerByte & 0b0000_0100) != 0;

        /// <summary>OBU Has Size Field (bit 1)</summary>
        public bool HasSizeField => (headerByte & 0b0000_0010) != 0;

        /// <summary>OBU Reserved 1 Bit (bit 0)</summary>
        public bool ObuReserved1Bit => (headerByte & 0b0000_0001) != 0;

        public override string ToString()
            => $"OBU(type={ObuType}, hasSize={HasSizeField}, ext={ObuExtensionFlag})";
    }
}
