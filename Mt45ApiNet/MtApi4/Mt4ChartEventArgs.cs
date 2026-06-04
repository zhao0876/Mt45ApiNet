using System;
using Mt45ApiNet.MtApi4.Events;

namespace Mt45ApiNet.MtApi4
{
    public class Mt4ChartEventArgs : EventArgs
    {
        internal Mt4ChartEventArgs(int expertHandle, Mt4ChartEvent chartEvent)
        {
            ExpertHandle = expertHandle;
            ChartId = chartEvent.ChartId;
            EventId = chartEvent.EventId;
            Lparam = chartEvent.Lparam;
            Dparam = chartEvent.Dparam;
            Sparam = chartEvent.Sparam;
        }

        public int ExpertHandle { get; }
        public long ChartId { get; }
        public int EventId { get; }
        public long Lparam { get; }
        public double Dparam { get; }
        public string Sparam { get; }
    }
}