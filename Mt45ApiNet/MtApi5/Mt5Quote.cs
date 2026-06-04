using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5Quote_old
    {
        public string Instrument { get; set; } = string.Empty;
        public double Bid { get; set; }
        public double Ask { get; set; }
        public int ExpertHandle { get; set; }

        private long _mtTime;
        private DateTime _time;
        public long MtTime { 
            get { return _mtTime; } 
            set {
                _time = MtTimeConverter.ConvertToTime(value);
                _mtTime = value; }
        }
        public DateTime Time
        {
            get { return _time; }
            set
            {
                _mtTime = MtTimeConverter.ConvertToMtTime(value);
                _time = value;
            }
        }

        public double Last { get; set; }
        public ulong Volume { get; set; }
        //        public long TimeMsc { get; set; }
        //        public uint Flags { get; set; }
    }
}
