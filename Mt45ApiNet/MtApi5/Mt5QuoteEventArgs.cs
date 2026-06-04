using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5QuoteEventArgs: EventArgs
    {
        public MtTick Quote { get; }

        public Mt5QuoteEventArgs(MtTick quote)
        {
            Quote = quote;
        }
    }
}
