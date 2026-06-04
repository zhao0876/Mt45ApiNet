namespace Mt45ApiNet.MtApi4
{
    public class Mt4LockTicksEventArgs : EventArgs
    {
        internal Mt4LockTicksEventArgs(int expertHandle, string symbol)
        {
            ExpertHandle = expertHandle;
            Symbol = symbol;
        }

        public int ExpertHandle { get; }
        public string Symbol { get; }
    }
}