using static Mt45ApiNet.MtLoger;

namespace Mt45ApiNet
{
    public interface IMtLogger
    {
        bool IsLog();
        void IsLog(bool value);
        void LogLevel(MTLoglevel level);
        void Debug(object message);
        void Error(object message);
        void Fatal(object message);
        void Info(object message);
        void Warn(object message);
    }

    public enum MTLoglevel
    {
        Error,
        Fatal,
        Warn,
        Info,
        Debug,
    }
}
