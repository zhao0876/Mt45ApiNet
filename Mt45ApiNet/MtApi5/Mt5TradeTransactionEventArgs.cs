namespace Mt45ApiNet.MtApi5
{
    public class Mt5TradeTransactionEventArgs : EventArgs
    {
        public int ExpertHandle { get; set; }
        public Mt5MqlTradeTransaction? Trans { get; set; }  // trade transaction structure 
        public Mt5MqlTradeRequest? Request { get; set; }    // request structure
        public Mt5MqlTradeResult? Result { get; set; }      // result structure 
    }
}