using System;
using System.Collections.Generic;
using System.Text;

namespace OPNX.Lib.Streaming.RTSP.Utils
{
    internal static class StringBuilderExtensions
    {
        extension(StringBuilder builder)
        {
            public StringBuilder AppendHttpLine()
            {
                return builder.Append("\r\n");
            }

            public StringBuilder AppendHttpLine(string value)
            {
                return builder.Append(value).Append("\r\n");
            }
        }

    }
}
