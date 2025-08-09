using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList.Common.Helpers
{
    public static class MessageHelper
    {

        public static string convertMessageListToMessage(List<string> messages, string delimiter = "<br />")
        {
            string msgStr = string.Empty;

            for (int i = 0; i < messages.Count; i++)
            {
                if (i != 0)
                {
                    msgStr += delimiter;
                }

                msgStr += messages[i];
            }

            return msgStr;
        }
    }
}
