using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi4
{
    public class Mt4MqlTick
    {
        public long MtTime { get; set; }
        public DateTime Time => MtTimeConverter.ConvertToTime(MtTime);
        public double Bid { get; set; }
        public double Ask { get; set; }
        public double Last { get; set; }
        public ulong Volume { get; set; }
    }
}