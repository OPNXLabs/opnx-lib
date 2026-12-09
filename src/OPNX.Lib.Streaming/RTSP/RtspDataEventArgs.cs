using OPNX.Lib.Streaming.RTSP.Commons.Interfaces;
using OPNX.Lib.Streaming.RTSP.Messages;

namespace OPNX.Lib.Streaming.RTSP
{

    public class RtspDataEventArgs(RtspData data) : EventArgs
    {
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>The message.</value>
        public RtspData Data { get; set; } = data;
    }
}
