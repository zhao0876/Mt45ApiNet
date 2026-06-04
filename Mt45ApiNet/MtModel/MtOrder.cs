using Mt45ApiNet.MtApi4;
using System.Text;

namespace Mt45ApiNet.MtModel
{
    public class MtOrder
    {
        public long Ticket { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public TradeOperation Operation { get; set; }
        public double OpenPrice { get; set; }
        public double ClosePrice { get; set; }
        public double Lots { get; set; }
        public long MtOpenTime { get; set; }
        public long MtCloseTime { get; set; }
        public double Profit { get; set; }
        public string Comment { get; set; } = string.Empty;
        public double Commission { get; set; }
        public int MagicNumber { get; set; }
        public double Swap { get; set; }
        public int MtExpiration { get; set; }
        public double TakeProfit { get; set; }
        public double StopLoss { get; set; }

        public DateTime OpenTime
        {
            get { return MtTimeConverter.ConvertToTime(MtOpenTime); }
        }

        public DateTime CloseTime
        {
            get { return MtTimeConverter.ConvertToTime(MtCloseTime); }
        }

        public DateTime Expiration
        {
            get { return MtTimeConverter.ConvertToTime(MtExpiration); }
        }


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{Ticket} - {Symbol} - {Operation} - {Lots} - {Profit}");
            if (!string.IsNullOrEmpty(Comment))
            {
                sb.Append($" - {Comment}");
            }

            if (MagicNumber>0)
            {
                sb.Append($" - {MagicNumber}");
            }

            return sb.ToString();
        }
    }
}