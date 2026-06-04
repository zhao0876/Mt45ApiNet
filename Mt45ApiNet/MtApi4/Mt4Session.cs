using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi4
{
    public class Mt4Session
    {
        public string? Symbol { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public uint Index { get; set; }
        public int MtFromTime { get; set; }
        public DateTime From => MtTimeConverter.ConvertToTime(MtFromTime);
        public int MtToTime { get; set; }
        public DateTime To => MtTimeConverter.ConvertToTime(MtToTime);
        public bool HasData { get; set; }
        public Mt4SessionType Type { get; set; }
    }

    public enum Mt4SessionType
    {
        Quote,
        Trade
    }
}
