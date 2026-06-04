using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtModel
{
    public class MqlRates
    {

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
