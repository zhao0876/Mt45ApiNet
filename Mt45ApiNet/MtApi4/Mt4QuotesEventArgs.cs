using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi4
{
    public class Mt4QuotesEventArgs(IEnumerable<MtTick> quotes) : EventArgs
    {
        public IEnumerable<MtTick> Quotes { get; } = quotes;

    }
}
