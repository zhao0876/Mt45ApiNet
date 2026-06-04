// ReSharper disable InconsistentNaming
using Mt45ApiNet.MtModel;
using System;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5MqlRates
    {
        public Mt5MqlRates(DateTime time, double open, double high, double low, double close, long tickVolume, int spread, long realVolume)
        {
            MtTime = MtTimeConverter.ConvertToMtTime(time);
            Open = open;
            High = high;
            Low = low;
            Close = close;
            TickVolume = tickVolume;
            Spread = spread;
            RealVolume = realVolume;
        }

        internal Mt5MqlRates(long time, double open, double high, double low, double close, long tickVolume, int spread, long realVolume)
        {
            MtTime = time;
            Open = open;
            High = high;
            Low = low;
            Close = close;
            TickVolume = tickVolume;
            Spread = spread;
            RealVolume = realVolume;
        }

        public Mt5MqlRates()
        {
        }

        public DateTime Time => MtTimeConverter.ConvertToTime(MtTime); // Period start time              
        public long MtTime { get; set; }            // Period start time (original MT time)
        public double Open { get; set; }         // Open price
        public double High { get; set; }         // The highest price of the period
        public double Low { get; set; }          // The lowest price of the period
        public double Close { get; set; }        // Close price
        public long TickVolume { get; set; }  // Tick volume
        public int Spread { get; set; }       // Spread
        public long RealVolume { get; set; }  // Trade volume
    }
}
