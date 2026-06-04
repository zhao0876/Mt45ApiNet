using Mt45ApiNet.MtModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5ChartXYTimePrice
    {
        public bool ProcessResult { get; set; } = false;

        public long SubWindow { get; set; }

        public long MtTime { get; set; }

        public double Price { get; set; }

        public DateTime Time
        {
            get { return MtTimeConverter.ConvertToTime(MtTime); }
            set { MtTime = MtTimeConverter.ConvertToMtTime(value); }
        }


    }
}
