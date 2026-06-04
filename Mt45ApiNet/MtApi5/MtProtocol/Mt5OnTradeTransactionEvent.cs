namespace Mt45ApiNet.MtApi5.MtProtocol
{
    internal class OnTradeTransactionEvent
    {
        public Mt5MqlTradeTransaction? Trans { get; set; }
        public Mt5MqlTradeRequest? Request { get; set; }
        public Mt5MqlTradeResult? Result { get; set; }
    }
}