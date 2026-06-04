namespace Mt45ApiNet.MtApi5
{
    public class Mt5MqlBookInfo
    {
        public Mt5MqlBookInfo(ENUM_BOOK_TYPE type, double price, long volume)
        {
            this.type = type;
            this.price = price;
            this.volume = volume;
        }

        public Mt5MqlBookInfo()
        { }

        public ENUM_BOOK_TYPE type { get; set; }    // Order type from ENUM_BOOK_TYPE enumeration
        public double price { get; set; }           // Price
        public long volume { get; set; }            // Volume
        public double volume_real { get; set; }   // Volume for the current Last price with greater accuracy 

        public override string ToString()
        {
            return $"type = {type}; price = {price}; volume = {volume}";
        }
    }
}
