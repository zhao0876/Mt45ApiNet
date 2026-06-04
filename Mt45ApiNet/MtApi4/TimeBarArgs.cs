using Mt45ApiNet.MtApi4;

namespace Mt45ApiNet
{
    public class TimeBarArgs: EventArgs
    {
        internal TimeBarArgs(int expertHandle, Mt4TimeBar timeBar)
            : this(timeBar)
        {
            ExpertHandle = expertHandle;
        }

        public TimeBarArgs(Mt4TimeBar timeBar)
        {
            TimeBar = timeBar;
        }

        public int ExpertHandle { get; }
        public Mt4TimeBar TimeBar { get; }
    }
}
