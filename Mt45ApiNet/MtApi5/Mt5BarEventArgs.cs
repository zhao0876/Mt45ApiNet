using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtApi5
{
    public class Mt5BarEventArgs : EventArgs
    {
        public MtBar Bar { get; private set; }

        internal Mt5BarEventArgs(MtBar bar)
        {
            Bar = bar;
        }
    }
}
