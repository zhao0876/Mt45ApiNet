using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi4
{
    public class Mt4TimeBar
    {
        public string Symbol { get; set; } = string.Empty;
        public int MtOpenTime { get; set; }
        public int MtCloseTime { get; set; }
        public double Open { get; set; }
        public double Close { get; set; }
        public double High { get; set; }
        public double Low { get; set; }
        public DateTime OpenTime => MtTimeConverter.ConvertToTime(MtOpenTime);
        public DateTime CloseTime => MtTimeConverter.ConvertToTime(MtCloseTime);
    }
}
