namespace Mt45ApiNet.MtApi5.MtProtocol
{
    internal class Mt5OnLastTimeBarEvent
    {
        public Mt5MqlRates? Rates { get; set; }
        public string? Instrument { get; set; }
        public int ExpertHandle { get; set; }
    }
}