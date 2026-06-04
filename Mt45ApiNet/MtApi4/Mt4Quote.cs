namespace Mt45ApiNet.MtApi4
{
    public class Mt4Quote_old
    {
        public string Instrument { get; set; } = string.Empty;
        public double Bid { get; set; }
        public double Ask { get; set; }
        public int ExpertHandle { get; set; }

        public Mt4Quote_old(string instrument, double bid, double ask)
        {
            Instrument = instrument;
            Bid = bid;
            Ask = ask;
        }

        public Mt4Quote_old()
        {

        }
    }
}
