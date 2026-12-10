using System.Buffers;

namespace OPNX.Lib.Media.FFMpeg.RawFrames.Video
{
    public class RawVideoFrameFactory : IDisposable
    {
        #region Fields
        private bool disposed = false;

        private ReadOnlyMemory<byte> cachedSPS = ReadOnlyMemory<byte>.Empty;
        private ReadOnlyMemory<byte> cachedPPS = ReadOnlyMemory<byte>.Empty;
        private ReadOnlyMemory<byte> cachedVPS = ReadOnlyMemory<byte>.Empty;

        private static readonly byte[] StartMarkerArray = RawVideoFrame.StartMarkerArray;
        private static readonly int StartMarkerLength = StartMarkerArray.Length;
        #endregion

        #region Constructors
        public RawVideoFrameFactory()
        {

        }
        #endregion

        #region Private / Protected Methods
        private static void CopyNalUnit(ReadOnlyMemory<byte> nal, byte[] buffer, ref int offset)
        {
            StartMarkerArray.AsSpan().CopyTo(buffer.AsSpan(offset));
            offset += StartMarkerLength;
            nal.Span.CopyTo(buffer.AsSpan(offset));
            offset += nal.Length;
        }

        private static void CombineNalUnits(IReadOnlyList<ReadOnlyMemory<byte>> nalUnits, byte[] buffer)
        {
            int offset = 0;
            for (int i = 0; i < nalUnits.Count; i++)
                CopyNalUnit(nalUnits[i], buffer, ref offset);
        }

        private RawVideoFrame? ProcessH264Frame(IReadOnlyList<ReadOnlyMemory<byte>> nalUnits, long timeStamp)
        {
            ReadOnlyMemory<byte> spsNal = default;
            ReadOnlyMemory<byte> ppsNal = default;
            var frameNals = new List<ReadOnlyMemory<byte>>(2);
            int totalFrameLength = 0;
            bool isKeyFrame = false;
            bool hasParameterSets = false;

            for (int i = 0; i < nalUnits.Count; i++)
            {
                var nal = nalUnits[i];
                if (nal.IsEmpty) continue;

                int nalType = nal.Span[0] & 0x1F;
                switch (nalType)
                {
                    case 7: // SPS
                        spsNal = nal;
                        hasParameterSets = true;
                        break;
                    case 8: // PPS
                        ppsNal = nal;
                        hasParameterSets = true;
                        break;
                    default:
                        if (nalType == 5) isKeyFrame = true;
                        frameNals.Add(nal);
                        totalFrameLength = checked(totalFrameLength + StartMarkerLength + nal.Length);
                        break;
                }
            }

            if (!spsNal.IsEmpty && !spsNal.Span.SequenceEqual(cachedSPS.Span))
                cachedSPS = spsNal.ToArray();
            if (!ppsNal.IsEmpty && !ppsNal.Span.SequenceEqual(cachedPPS.Span))
                cachedPPS = ppsNal.ToArray();

            if (totalFrameLength == 0 && hasParameterSets) return null;

            byte[]? rentedFrameBuffer = null;
            byte[]? rentedParamSetBuffer = null;
            try
            {
                ReadOnlyMemory<byte> combinedFrameData = ReadOnlyMemory<byte>.Empty;
                if (totalFrameLength > 0)
                {
                    rentedFrameBuffer = ArrayPool<byte>.Shared.Rent(totalFrameLength);
                    CombineNalUnits(frameNals, rentedFrameBuffer);
                    combinedFrameData = new ReadOnlyMemory<byte>(rentedFrameBuffer, 0, totalFrameLength);
                }

                if (isKeyFrame && !cachedSPS.IsEmpty && !cachedPPS.IsEmpty)
                {
                    int paramSetLength = checked(StartMarkerLength * 2 + cachedSPS.Length + cachedPPS.Length);
                    rentedParamSetBuffer = ArrayPool<byte>.Shared.Rent(paramSetLength);
                    int offset = 0;
                    CopyNalUnit(cachedSPS, rentedParamSetBuffer, ref offset);
                    CopyNalUnit(cachedPPS, rentedParamSetBuffer, ref offset);
                    var parameterSets = new H264ParameterSets
                    {
                        SPS = cachedSPS,
                        PPS = cachedPPS,
                        Combined = new ReadOnlyMemory<byte>(rentedParamSetBuffer, 0, paramSetLength)
                    };
                    return new RawH264IFrame(timeStamp, combinedFrameData, parameterSets, rentedFrameBuffer, rentedParamSetBuffer) { IsKeyFrame = true };
                }

                return new RawH264PFrame(timeStamp, combinedFrameData, rentedFrameBuffer);
            }
            catch
            {
                if (rentedParamSetBuffer != null) ArrayPool<byte>.Shared.Return(rentedParamSetBuffer);
                if (rentedFrameBuffer != null) ArrayPool<byte>.Shared.Return(rentedFrameBuffer);
                throw;
            }
        }

        private RawVideoFrame? ProcessH265Frame(IReadOnlyList<ReadOnlyMemory<byte>> nalUnits, long timeStamp)
        {
            ReadOnlyMemory<byte> vpsNal = default;
            ReadOnlyMemory<byte> spsNal = default;
            ReadOnlyMemory<byte> ppsNal = default;
            var frameNals = new List<ReadOnlyMemory<byte>>(2);
            int totalFrameLength = 0;
            bool isKeyFrame = false;
            bool hasParameterSets = false;

            for (int i = 0; i < nalUnits.Count; i++)
            {
                var nal = nalUnits[i];
                if (nal.IsEmpty) continue;

                int nalType = (nal.Span[0] >> 1) & 0x3F;
                switch (nalType)
                {
                    case 32: // VPS
                        vpsNal = nal;
                        hasParameterSets = true;
                        break;
                    case 33: // SPS
                        spsNal = nal;
                        hasParameterSets = true;
                        break;
                    case 34: // PPS
                        ppsNal = nal;
                        hasParameterSets = true;
                        break;
                    default:
                        if (nalType is 19 or 20) isKeyFrame = true;
                        frameNals.Add(nal);
                        totalFrameLength = checked(totalFrameLength + StartMarkerLength + nal.Length);
                        break;
                }
            }

            if (!vpsNal.IsEmpty && !vpsNal.Span.SequenceEqual(cachedVPS.Span))
                cachedVPS = vpsNal.ToArray();
            if (!spsNal.IsEmpty && !spsNal.Span.SequenceEqual(cachedSPS.Span))
                cachedSPS = spsNal.ToArray();
            if (!ppsNal.IsEmpty && !ppsNal.Span.SequenceEqual(cachedPPS.Span))
                cachedPPS = ppsNal.ToArray();

            if (totalFrameLength == 0 && hasParameterSets) return null;

            byte[]? rentedFrameBuffer = null;
            byte[]? rentedParamSetBuffer = null;
            try
            {
                ReadOnlyMemory<byte> combinedFrameData = ReadOnlyMemory<byte>.Empty;
                if (totalFrameLength > 0)
                {
                    rentedFrameBuffer = ArrayPool<byte>.Shared.Rent(totalFrameLength);
                    CombineNalUnits(frameNals, rentedFrameBuffer);
                    combinedFrameData = new ReadOnlyMemory<byte>(rentedFrameBuffer, 0, totalFrameLength);
                }

                if (isKeyFrame && !cachedVPS.IsEmpty && !cachedSPS.IsEmpty && !cachedPPS.IsEmpty)
                {
                    int paramSetLength = checked(StartMarkerLength * 3 + cachedVPS.Length + cachedSPS.Length + cachedPPS.Length);
                    rentedParamSetBuffer = ArrayPool<byte>.Shared.Rent(paramSetLength);
                    int offset = 0;
                    CopyNalUnit(cachedVPS, rentedParamSetBuffer, ref offset);
                    CopyNalUnit(cachedSPS, rentedParamSetBuffer, ref offset);
                    CopyNalUnit(cachedPPS, rentedParamSetBuffer, ref offset);
                    var parameterSets = new H265ParameterSets
                    {
                        VPS = cachedVPS,
                        SPS = cachedSPS,
                        PPS = cachedPPS,
                        Combined = new ReadOnlyMemory<byte>(rentedParamSetBuffer, 0, paramSetLength)
                    };
                    return new RawH265IFrame(timeStamp, combinedFrameData, parameterSets, rentedFrameBuffer, rentedParamSetBuffer) { IsKeyFrame = true };
                }

                return new RawH265PFrame(timeStamp, combinedFrameData, rentedFrameBuffer);
            }
            catch
            {
                if (rentedParamSetBuffer != null) ArrayPool<byte>.Shared.Return(rentedParamSetBuffer);
                if (rentedFrameBuffer != null) ArrayPool<byte>.Shared.Return(rentedFrameBuffer);
                throw;
            }
        }
        #endregion

        #region Public Methods
        public RawVideoFrame? CreateVideoFrame(string codec, long timeStamp, double fps, IEnumerable<ReadOnlyMemory<byte>> nalUnits)
        {
            if (string.IsNullOrWhiteSpace(codec))
                throw new ArgumentException("Codec cannot be null or empty.", nameof(codec));
            ArgumentNullException.ThrowIfNull(nalUnits);

            var nalUnitsList = nalUnits as IReadOnlyList<ReadOnlyMemory<byte>> ?? [.. nalUnits];
            if (nalUnitsList.Count == 0)
                throw new ArgumentException("NAL units cannot be empty.", nameof(nalUnits));

            RawVideoFrame? result = null;

            // 문자열 비교 최적화: ReadOnlySpan<char> 사용
            ReadOnlySpan<char> codecSpan = codec.AsSpan();

            if (codecSpan.Equals("H264", StringComparison.OrdinalIgnoreCase))
            {
                result = ProcessH264Frame(nalUnitsList, timeStamp);
            }
            else if (codecSpan.Equals("H265", StringComparison.OrdinalIgnoreCase))
            {
                result = ProcessH265Frame(nalUnitsList, timeStamp);
            }
            else if (codecSpan.Equals("JPEG", StringComparison.OrdinalIgnoreCase)
                  || codecSpan.Equals("MJPEG", StringComparison.OrdinalIgnoreCase))
            {
                var firstNalUnit = nalUnitsList[0]; // First() 대신 인덱서 사용
                if (!firstNalUnit.IsEmpty)
                {
                    result = new RawJpegFrame(timeStamp, firstNalUnit);
                }
            }
            else
            {
                throw new NotSupportedException($"Unsupported codec: {codec}");
            }

            if (result != null)
            {
                result.Codec = codec;
                result.FPS = fps;
            }

            return result;
        }

        public void Dispose()
        {
            if (!disposed)
            {
                // 성능 개선: 캐시된 메모리 정리
                cachedSPS = ReadOnlyMemory<byte>.Empty;
                cachedPPS = ReadOnlyMemory<byte>.Empty;
                cachedVPS = ReadOnlyMemory<byte>.Empty;

                disposed = true;
            }

            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
