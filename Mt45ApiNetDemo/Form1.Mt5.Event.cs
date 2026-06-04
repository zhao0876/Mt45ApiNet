using Mt45ApiNet.MtApi5;

namespace Mt45ApiNetDemo
{
    partial class Form1
    {
        private void MT5_OnNewBar(object? sender, Mt5BarEventArgs e)
        {
            if (checkBox_mt5_event_trade.Checked)
            {
                var bar = e.Bar;
                var rates = bar.Rates.FirstOrDefault();
                if (rates != null)
                {
                    Log($"MT5 OnNewBar: Symbol={bar.Symbol}, TimeFrame={bar.TimeFrame}, Time={rates.Time}, Open={rates.Open}, High={rates.High}, Low={rates.Low}, Close={rates.Close}, Volume={rates.TickVolume}");
                }
                else
                {
                    Log($"MT5 OnNewBar: Symbol={bar.Symbol}, TimeFrame={bar.TimeFrame}, No rates data");
                }
            }
        }

        private void MT5_OnPendingOrderFill(object? sender, Mt5OrderEventArgs e)
        {
            if (checkBox_mt5_event_trade.Checked)
            {
                Log($"MT5 OnPendingOrderFill: Command={e.Command}, Tickets=[{e.Tickets}]");
            }
        }

        private void MT5_OnOrderOpen(object? sender, Mt5OrderEventArgs e)
        {
            if (checkBox_mt5_event_trade.Checked)
            {
                Log($"MT5 OnOrderOpen: Command={e.Command}, Tickets=[{e.Tickets}]");
            }
        }

        private void MT5_OnPendingOrderOpen(object? sender, Mt5OrderEventArgs e)
        {
            if (checkBox_mt5_event_trade.Checked)
            {
                Log($"MT5 OnPendingOrderOpen: Command={e.Command}, Tickets=[{e.Tickets}]");
            }
        }

        private void MT5_OnOrderClose(object? sender, Mt5OrderEventArgs e)
        {
            if (checkBox_mt5_event_trade.Checked)
            {
                Log($"MT5 OnOrderClose: Command={e.Command}, Tickets=[{e.Tickets}]");
            }
        }

        private void MT5_OnOrderModify(object? sender, Mt5OrderEventArgs e)
        {
            if (checkBox_mt5_event_trade.Checked)
            {
                Log($"MT5 OnOrderModify: Command={e.Command}, Tickets=[{e.Tickets}]");
            }
        }

        private void MT5_OnOrderDelete(object? sender, Mt5OrderEventArgs e)
        {
            if (checkBox_mt5_event_trade.Checked)
            {
                Log($"MT5 OnOrderDelete: Command={e.Command}, Tickets=[{e.Tickets}]");
            }
        }

        private void MT5_QuoteUpdate(object? sender, Mt5QuoteEventArgs e)
        {
            if (checkBox_mt5_event_quote.Checked)
            {
                Log($"MT5 QuoteUpdate: Symbol={e.Quote.Instrument}, Bid={e.Quote.Bid}, Ask={e.Quote.Ask}, Time={e.Quote.Time}");
            }
        }
    }
}