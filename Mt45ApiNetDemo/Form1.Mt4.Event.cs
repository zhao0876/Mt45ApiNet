using Mt45ApiNet;
using Mt45ApiNet.Client;
using Mt45ApiNet.MtApi4;
using NewLife.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNetDemo
{
    public partial class Form1
    {
        #region Event

        private void MT4_QuoteUpdate(object? sender, MtQuoteEventArgs e)
        {
            if (checkBox_mt4_event_quote.Checked)
            {
                XTrace.WriteLine($"QuoteUpdate: {e.Quote?.Instrument}  {e.Quote?.Ask} : {e.Quote?.Bid}");
            }
        }

        private void MT4_OnOrderOpen(object? sender, Mt4OrderEventArgs e)
        {
            if (checkBox_mt4_event_trade.Checked)
            {
                XTrace.WriteLine($"OnOrderOpen: {string.Join(", ", e.Tickets)}");
            }

        }

        private void MT4_OnOrderClose(object? sender, Mt4OrderEventArgs e)
        {
            if (checkBox_mt4_event_trade.Checked)
            {
                XTrace.WriteLine($"OnOrderClose: {string.Join(", ", e.Tickets)}");
            }

        }

        private void MT4_OnOrderModify(object? sender, Mt4OrderEventArgs e)
        {
            if (checkBox_mt4_event_trade.Checked)
            {
                XTrace.WriteLine($"OnOrderModify: {string.Join(", ", e.Tickets)}");
            }

        }

        private void MT4_OnOrderDelete(object? sender, Mt4OrderEventArgs e)
        {
            if (checkBox_mt4_event_trade.Checked)
            {
                XTrace.WriteLine($"OnOrderDelete: {string.Join(", ", e.Tickets)}");
            }

        }

        #endregion
    }
}
