namespace Mt45ApiNet.MtModel
{
    public class MtTick
    {

        public string Instrument { get; set; } = string.Empty;

        private long _mtTime;
        private DateTime _time;
        public long MtTime
        {
            get { return _mtTime; }
            set
            {
                _time = MtTimeConverter.ConvertToTime(value);
                _mtTime = value;
            }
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
        public double Bid { get; set; }           // Current Bid price
        public double Ask { get; set; }           // Current Ask price
        public double Last { get; set; }          // Price of the last deal (Last)
        public long TimeMsc { get; set; }
        public ulong Volume { get; set; }         // Volume for the current Last price
        public double VolumeReal { get; set; }    // Volume for the current Last price with greater accuracy

        uint Flags {  get; set; }
    }
}