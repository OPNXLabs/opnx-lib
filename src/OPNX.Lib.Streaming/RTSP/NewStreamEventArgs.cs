using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{

    public class NewStreamEventArgs(string streamType, IStreamConfigurationData streamConfigurationData) : EventArgs
    {
        public string StreamType { get; } = streamType;
        public IStreamConfigurationData StreamConfigurationData { get; } = streamConfigurationData;
    }
}
