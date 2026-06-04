using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtModel
{
    public class MtBar
    {
        public string Symbol { get; set; }

        public int TimeFrame { get; set; }

        public List<MqlRates> Rates {  get; set; } = new List<MqlRates>();


    }
}
