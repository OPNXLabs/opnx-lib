using FFmpeg.AutoGen;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OPNX.Lib.Common.LifeCycle;
using OPNX.Lib.Media.FFMpeg.EventHandlers;
using OPNX.Lib.Media.FFMpeg.RawFrames.Audio;

namespace OPNX.Lib.Media.FFMpeg
{
    public sealed class FFmpegAudioDecoder : DisposableObject
    {
        #region Fields
        private unsafe AVCodec* _codec;
        //private unsafe readonly AVCodecParserContext* parser;
        private unsafe AVCodecContext* _codecContext = null;

        private unsafe AVPacket* _packet = ffmpeg.av_packet_alloc();
        private unsafe AVFrame* _decodedFrame = ffmpeg.av_frame_alloc();
        private unsafe AVFrame* _convertedFrame = ffmpeg.av_frame_alloc();

        private byte[] _extraData = [];

        private FFmpegAudioConverter? _converter = null;

        private readonly ILogger _logger;

        //private byte[] pooledBuffer;
        //private int pooledBufferSize = 0;
        #endregion

        #region Constructors
        public FFmpegAudioDecoder(AVCodecID codecID, ILogger? logger = null)
            : this(codecID,
                  codecID == AVCodecID.AV_CODEC_ID_PCM_S16LE ? 44100 : codecID == AVCodecID.AV_CODEC_ID_AAC ? 48000 : 8000,
                  codecID is AVCodecID.AV_CODEC_ID_PCM_S16LE or AVCodecID.AV_CODEC_ID_AAC ? 2 : 1,
                  logger: logger)
        {
        }

        public FFmpegAudioDecoder(AVCodecID codecID, int sampleRate, int channels, int bitsPerSample = 0,
            ReadOnlyMemory<byte> extraData = default, ILogger? logger = null)
        {
            _logger = logger ?? NullLogger.Instance;

            unsafe
            {
                if (Set_audio_decoder_extradata(extraData.Span, codecID, sampleRate, channels, bitsPerSample) < 0)
                    _logger.LogError("Failed to initialize audio decoder. Codec={Codec}.", codecID);
            }
        }
        #endregion

        #region Events
        public event AudioFrameDecodedEventHandler? AudioFrameDecoded;
        #endregion

        #region Public Methods
        public unsafe bool TryDecode(RawAudioFrame rawAudioFrame,
                              AVSampleFormat targetFmt = AVSampleFormat.AV_SAMPLE_FMT_S16,
                              int targetSampleRate = 8000,
                              int targetChannels = 1)
        {
            if (IsDisposed || rawAudioFrame == null)
                return false;

            try
            {
                AVCodecID codecID = rawAudioFrame switch
                {
                    RawG711UFrame => AVCodecID.AV_CODEC_ID_PCM_MULAW,
                    RawG711AFrame => AVCodecID.AV_CODEC_ID_PCM_ALAW,
                    RawAACFrame => AVCodecID.AV_CODEC_ID_AAC,
                    RawG726Frame => AVCodecID.AV_CODEC_ID_ADPCM_G726,
                    RawPCMFrame pcm => pcm.BitsPerSample switch
                    {
                        8 => AVCodecID.AV_CODEC_ID_PCM_U8,
                        16 => AVCodecID.AV_CODEC_ID_PCM_S16LE,
                        24 => AVCodecID.AV_CODEC_ID_PCM_S24LE,
                        32 => AVCodecID.AV_CODEC_ID_PCM_S32LE,
                        _ => AVCodecID.AV_CODEC_ID_NONE
                    },
                    _ => _codec == null ? AVCodecID.AV_CODEC_ID_NONE : _codec->id
                };
                if (codecID == AVCodecID.AV_CODEC_ID_NONE) return false;
                int sampleRate = rawAudioFrame switch { RawPCMFrame pcm => pcm.SampleRate, RawG711Frame g711 => g711.SampleRate, _ => 0 };
                int channels = rawAudioFrame switch { RawPCMFrame pcm => pcm.Channels, RawG711Frame g711 => g711.Channels, _ => 0 };
                int bitsPerSample = rawAudioFrame is RawG726Frame g726 ? g726.BitsPerCodedSample : rawAudioFrame is RawPCMFrame pcmFrame ? pcmFrame.BitsPerSample : 0;
                ReadOnlySpan<byte> config = rawAudioFrame is RawAACFrame aac ? aac.ConfigSegment.Span : ReadOnlySpan<byte>.Empty;
                bool codecChanged = _codec == null || _codec->id != codecID;
                if (_codecContext == null || codecChanged ||
                    (sampleRate > 0 && sampleRate != _codecContext->sample_rate) ||
                    (channels > 0 && channels != _codecContext->ch_layout.nb_channels) ||
                    (codecID == AVCodecID.AV_CODEC_ID_ADPCM_G726 && bitsPerSample != _codecContext->bits_per_coded_sample) ||
                    (!config.IsEmpty && !config.SequenceEqual(_extraData)))
                {
                    if (config.IsEmpty && !codecChanged && codecID == AVCodecID.AV_CODEC_ID_AAC) config = _extraData;
                    if (Set_audio_decoder_extradata(config, codecID,
                        sampleRate > 0 ? sampleRate : codecID == AVCodecID.AV_CODEC_ID_AAC ? 48000 : 8000,
                        channels > 0 ? channels : codecID == AVCodecID.AV_CODEC_ID_AAC ? 2 : 1, bitsPerSample) < 0)
                        return false;
                }

                ReadOnlyMemory<byte> frameData = rawAudioFrame.FrameData;
                int frameSize = frameData.Length;
                long timestamp = rawAudioFrame.Timestamp;

                if (frameSize <= 0)
                {
                    return false;
                }

                ffmpeg.av_packet_unref(_packet);

                fixed (byte* rawDataPtr = frameData.Span)
                {
                    _packet->data = rawDataPtr;
                    _packet->size = frameSize;
                    _packet->pts = timestamp;
                    _packet->dts = timestamp;

                    int sendRet = ffmpeg.avcodec_send_packet(_codecContext, _packet);
                    if (sendRet < 0)
                    {
                        return false;
                    }
                }

                ffmpeg.av_frame_unref(_decodedFrame);
                int receiveRet = ffmpeg.avcodec_receive_frame(_codecContext, _decodedFrame);

                if (receiveRet == ffmpeg.AVERROR(ffmpeg.EAGAIN))
                {
                    return false;
                }

                if (receiveRet == ffmpeg.AVERROR_EOF)
                {
                    return false;
                }

                if (receiveRet < 0)
                {
                    return false;
                }

                AVFrame* resultFrame = _decodedFrame;
                bool needConversion = targetFmt != (AVSampleFormat)_decodedFrame->format ||
                                      targetSampleRate != _decodedFrame->sample_rate ||
                                      targetChannels != _decodedFrame->ch_layout.nb_channels;

                if (needConversion)
                {
                    // 컨버터 초기화 (처음 또는 포맷 변경 시)
                    if (_converter == null ||
                        _converter.SrcFormat != (AVSampleFormat)_decodedFrame->format ||
                        _converter.SrcSampleRate != _decodedFrame->sample_rate ||
                        _converter.SrcChannels != _decodedFrame->ch_layout.nb_channels ||
                        _converter.DstFormat != targetFmt ||
                        _converter.DstSampleRate != targetSampleRate ||
                        _converter.DstChannels != targetChannels)
                    {
                        _converter?.Dispose();
                        _converter = new FFmpegAudioConverter(
                            (AVSampleFormat)_decodedFrame->format,
                            _decodedFrame->sample_rate,
                            _decodedFrame->ch_layout.nb_channels,
                            targetFmt,
                            targetSampleRate,
                            targetChannels);
                    }

                    ffmpeg.av_frame_unref(_convertedFrame);

                    int convertRet = _converter.TryConvert(_decodedFrame, _convertedFrame);
                    if (convertRet < 0)
                    {
                        return false;
                    }

                    if (_decodedFrame->pts != ffmpeg.AV_NOPTS_VALUE)
                    {
                        _convertedFrame->pts = ffmpeg.av_rescale_q(
                            _decodedFrame->pts,
                            new AVRational { num = 1, den = _decodedFrame->sample_rate },
                            new AVRational { num = 1, den = targetSampleRate });
                    }

                    resultFrame = _convertedFrame;
                }

                AudioFrameDecoded?.Invoke(this, new AudioFrameDecodedEventArgs(_codec->id, resultFrame));
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An exception occurred while decoding audio.");
                return false;
            }
        }
        #endregion

        #region Private / Protected Methods
        //private unsafe void RaiseDecodedEvent(byte[] pcmData, int length, int channels, int sampleRate, long pts)
        //{
        //    // 실제 사용할 길이만 복사한 새 byte[] 전달
        //    var finalData = new byte[length];

        //    //Buffer.BlockCopy(pcmData, 0, finalData, 0, length);

        //    fixed (byte* srcPtr = pcmData)
        //    fixed (byte* destPtr = finalData)
        //    {
        //        //Unsafe.CopyBlock(destPtr, srcPtr, (uint)length);
        //        //Win32.memcpy((IntPtr)destPtr, (IntPtr)srcPtr, (UIntPtr)length);
        //        Unsafe.CopyBlockUnaligned(destPtr, srcPtr, (uint)length);
        //    }

        //    audioBufferPool.Return(pcmData); // ArrayPool로부터 반환

        //    AudioFrameDecoded?.Invoke(this, new AudioFrameDecodedEventArgs(finalData, channels, sampleRate, pts));
        //}

        private unsafe int Set_audio_decoder_extradata(ReadOnlySpan<byte> config, AVCodecID codecID, int sampleRate, int channels, int bitsPerSample)
        {
            AVCodecContext* context = null;
            try
            {
                AVCodec* codec = ffmpeg.avcodec_find_decoder(codecID);
                if (codec == null || sampleRate <= 0 || channels <= 0) return -1;
                context = ffmpeg.avcodec_alloc_context3(codec);
                if (context == null) return -4;
                context->codec_type = AVMediaType.AVMEDIA_TYPE_AUDIO;
                context->request_sample_fmt = AVSampleFormat.AV_SAMPLE_FMT_S16;
                context->sample_rate = sampleRate;
                ffmpeg.av_channel_layout_default(&context->ch_layout, channels);
                if (bitsPerSample > 0) context->bits_per_coded_sample = bitsPerSample;
                if (codecID == AVCodecID.AV_CODEC_ID_ADPCM_G726) context->bit_rate = (long)sampleRate * channels * bitsPerSample;
                if (!config.IsEmpty)
                {
                    context->extradata = (byte*)ffmpeg.av_mallocz((ulong)(config.Length + ffmpeg.AV_INPUT_BUFFER_PADDING_SIZE));
                    if (context->extradata == null) return -2;
                    config.CopyTo(new Span<byte>(context->extradata, config.Length));
                    context->extradata_size = config.Length;
                }
                int result = ffmpeg.avcodec_open2(context, codec, null);
                if (result < 0) return result;
                byte[] extraData = config.ToArray();
                var previous = _codecContext;
                _codecContext = context;
                context = null;
                _codec = codec;
                _extraData = extraData;
                ffmpeg.avcodec_free_context(&previous);
                ffmpeg.av_frame_unref(_decodedFrame);
                ffmpeg.av_frame_unref(_convertedFrame);
                _converter?.Dispose();
                _converter = null;
                return 0;
            }
            catch (Exception error)
            {
                _logger.LogError(error, "Failed to update audio decoder. Codec={Codec}.", codecID);
                return -99;
            }
            finally
            {
                if (context != null) ffmpeg.avcodec_free_context(&context);
            }
        }

        protected override void OnDispose()
        {
            base.OnDispose();

            try
            {
                unsafe
                {
                    if (_codecContext != null)
                    {
                        ffmpeg.avcodec_send_packet(_codecContext, null);

                        // 2. 프레임 수신: 드레인 모드 후, 디코더 버퍼에 남아 있는 프레임들을 수신합니다.
                        AVFrame* frame = ffmpeg.av_frame_alloc();
                        try
                        {
                            while (ffmpeg.avcodec_receive_frame(_codecContext, frame) == 0)
                            {
                                ffmpeg.av_frame_unref(frame);
                            }
                        }
                        finally
                        {
                            ffmpeg.av_frame_free(&frame);
                            frame = (AVFrame*)IntPtr.Zero;
                        }

                        var codecContext = _codecContext;
                        ffmpeg.avcodec_free_context(&codecContext);
                    }

                    //if (parser != null)
                    //{
                    //    ffmpeg.av_parser_close(parser);
                    //}

                    FFmpegHelper.FreeFrame(ref _decodedFrame);
                    FFmpegHelper.FreeFrame(ref _convertedFrame);

                    FFmpegHelper.FreePacket(ref _packet);

                    _converter?.Dispose();
                    _converter = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Message}", ex.Message);
            }
        }
        #endregion
    }
}


