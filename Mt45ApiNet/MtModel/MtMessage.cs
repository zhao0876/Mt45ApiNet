using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtModel
{
    /*
    消息序列化格式：
    MessageType|CommandID|MessageID|Payload(json)
    示例：  1|21|99|{"param":"abc"}
     */

    public class MtMessage
    {
        public int MessageType { get; set; }
        public int CommandID { get; set; }
        public int MessageID { get; set; }
        public string Payload { get; set; }
        public string Serialize()
        {

            return $"{MessageType}|{CommandID}|{MessageID}|{Payload}";
        }
    }



}
