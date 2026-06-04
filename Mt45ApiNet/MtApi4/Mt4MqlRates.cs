

using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi4
{
    public class Mt4MqlRates
    {
        public int MtTime { get; set; }
        public DateTime Time => MtTimeConverter.ConvertToTime(MtTime);
        public double Open { get; set; }
        public double High { get; set; }
        public double Low { get; set; }
        public double Close { get; set; }
        public long TickVolume { get; set; }
        public int Spread { get; set; }
        public long RealVolume { get; set; }
    }
}
