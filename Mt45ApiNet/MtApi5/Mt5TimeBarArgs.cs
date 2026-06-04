using System;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5TimeBarArgs: EventArgs
    {
        internal Mt5TimeBarArgs(int expertHandle, string symbol, Mt5MqlRates rates)
        {
            ExpertHandle = expertHandle;
            Rates = rates;
            Symbol = symbol;
        }

        public int ExpertHandle { get; }
        public string Symbol { get; }
        public Mt5MqlRates Rates { get; }
    }
}
