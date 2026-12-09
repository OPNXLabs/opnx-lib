using OPNX.Lib.Streaming.RTSP.Messages;
using System.Net.Sockets;

namespace OPNX.Lib.Streaming.RTSP
{

    public class RTSPSocketExceptionEventArgs : EventArgs
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="RTSPSocketExceptionEventArgs"/> class.
        /// </summary>
        /// <param name="socketException">A message.</param>
        public RTSPSocketExceptionEventArgs(SocketException socketException)
        {
            Ex = socketException;
        }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>The message.</value>
        public SocketException Ex { get; set; }
    }
}
