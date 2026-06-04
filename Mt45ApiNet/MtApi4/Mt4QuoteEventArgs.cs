using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi4
{
    public class MtQuoteEventArgs(MtTick quote) : EventArgs
    {
        public MtTick Quote { get; private set; } = quote;
    }
}
