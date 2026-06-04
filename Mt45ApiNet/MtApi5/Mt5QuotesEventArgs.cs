using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5QuotesEventArgs(IEnumerable<MtTick> quotes) : EventArgs
    {
        public IEnumerable<MtTick> Quotes { get; } = quotes;

    }
}
