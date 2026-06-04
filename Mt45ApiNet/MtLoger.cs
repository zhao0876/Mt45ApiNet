using NewLife.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet
{
    public class MtLoger : IMtLogger
    {
        private bool _IsLog  = false;

        private MTLoglevel _Level = MTLoglevel.Error;
        public void Debug(object message)
        {
            if (_IsLog && _Level >= MTLoglevel.Debug && message != null)
            {
                XTrace.WriteLine($"Debug:{message.ToString()}");
            }

        }

        public void Error(object message)
        {
            if (_IsLog && _Level >= MTLoglevel.Error && message!=null)
            {
                XTrace.WriteLine($"Error:{message.ToString()}");
            }
        }

        public void Fatal(object message)
        {
            if (_IsLog && _Level >= MTLoglevel.Fatal && message != null)
            {
                XTrace.WriteLine($"Fatal:{message.ToString()}");
            }
        }

        public void Info(object message)
        {
            if (_IsLog && _Level >= MTLoglevel.Info && message != null)
            {
                XTrace.WriteLine($"Info:{message.ToString()}");
            }
        }

        public void Warn(object message)
        {
            if (_IsLog && _Level >= MTLoglevel.Warn && message != null)
            {
                XTrace.WriteLine($"Warn:{message.ToString()}");
            }
        }

        bool IMtLogger.IsLog()
        {
            return _IsLog;
        }

        void IMtLogger.IsLog(bool value)
        {
            _IsLog = value;
        }

        public void LogLevel(MTLoglevel level)
        {
            _Level = level;
        }


    }
}
