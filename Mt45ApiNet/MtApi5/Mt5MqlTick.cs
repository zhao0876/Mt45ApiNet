using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5MqlTick
    {
        public Mt5MqlTick(DateTime time, double bid, double ask, double last, ulong volume)
        {
            MtTime = MtTimeConverter.ConvertToMtTime(time);
            this.Bid = bid;
            this.Ask = ask;
            this.Last = last;
            this.Volume = volume;
        }

        public Mt5MqlTick()
        {
        }

        internal Mt5MqlTick(MtTick? tick)
        {
            if (tick != null)
            {
                MtTime = tick.MtTime;
                Bid = tick.Bid;
                Ask = tick.Ask;
                Last = tick.Last;
                Volume = tick.Volume;
                VolumeReal = tick.VolumeReal;
            }
        }

        public long MtTime { get; set; }          // Time of the last prices update

        public double Bid { get; set; }           // Current Bid price
        public double Ask { get; set; }           // Current Ask price
        public double Last { get; set; }          // Price of the last deal (Last)
        public ulong Volume { get; set; }         // Volume for the current Last price
        public double VolumeReal { get; set; }   // Volume for the current Last price with greater accuracy 

        public DateTime Time => MtTimeConverter.ConvertToTime(MtTime);
    }
}
