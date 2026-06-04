using Mt45ApiNet.MtApi5;

namespace Mt45ApiNetDemo
{
    partial class Form1
    {
        private async void button_IncludePosOpen5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            var typeStr = comboBox_Include_Type5.Text;
            if (string.IsNullOrEmpty(typeStr))
            {
                Log("select order type first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_ORDER_TYPE), typeStr, out var orderType))
            {
                Log("wrong order type");
                return;
            }

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            double price = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Price5.Text))
            {
                if (!double.TryParse(textBox_Include_Price5.Text, out price))
                {
                    Log("invalid price");
                    return;
                }
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludePositionOpen(symbol, (ENUM_ORDER_TYPE)orderType, volume, price, sl, tp, comment);
            if (result != null)
            {
                Log($"MT5.IncludePositionOpen({symbol}, {typeStr}, {volume}): Retcode={result.Retcode}, Order={result.Order}, Deal={result.Deal}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionOpen({symbol}, {typeStr}, {volume}): failed");
            }
        }

        private async void button_IncludePosModifyBySymbol5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var result = await MT5.IncludePositionModifyBySymbol(symbol, sl, tp);
            if (result != null)
            {
                Log($"MT5.IncludePositionModifyBySymbol({symbol}, SL={sl}, TP={tp}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionModifyBySymbol({symbol}): failed");
            }
        }

        private async void button_IncludePosModifyByTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!ulong.TryParse(textBox_Include_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var result = await MT5.IncludePositionModifyByTicket(ticket, sl, tp);
            if (result != null)
            {
                Log($"MT5.IncludePositionModifyByTicket({ticket}, SL={sl}, TP={tp}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionModifyByTicket({ticket}): failed");
            }
        }

        private async void button_IncludePosCloseBySymbol5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            ulong deviation = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Deviation5.Text))
            {
                if (!ulong.TryParse(textBox_Include_Deviation5.Text, out deviation))
                {
                    Log("invalid deviation");
                    return;
                }
            }

            var result = await MT5.IncludePositionCloseBySymbol(symbol, deviation);
            if (result != null)
            {
                Log($"MT5.IncludePositionCloseBySymbol({symbol}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionCloseBySymbol({symbol}): failed");
            }
        }

        private async void button_IncludePosCloseByTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!ulong.TryParse(textBox_Include_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            ulong deviation = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Deviation5.Text))
            {
                if (!ulong.TryParse(textBox_Include_Deviation5.Text, out deviation))
                {
                    Log("invalid deviation");
                    return;
                }
            }

            var result = await MT5.IncludePositionCloseByTicket(ticket, deviation);
            if (result != null)
            {
                Log($"MT5.IncludePositionCloseByTicket({ticket}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionCloseByTicket({ticket}): failed");
            }
        }

        private async void button_IncludePosCloseBy5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!ulong.TryParse(textBox_Include_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            if (!ulong.TryParse(textBox_Include_TicketBy5.Text, out var ticketBy))
            {
                Log("input ticketBy first");
                return;
            }

            var result = await MT5.IncludePositionCloseBy(ticket, ticketBy);
            if (result != null)
            {
                Log($"MT5.IncludePositionCloseBy({ticket}, {ticketBy}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionCloseBy({ticket}, {ticketBy}): failed");
            }
        }

        private async void button_IncludePosClosePartialBySymbol5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            ulong deviation = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Deviation5.Text))
            {
                if (!ulong.TryParse(textBox_Include_Deviation5.Text, out deviation))
                {
                    Log("invalid deviation");
                    return;
                }
            }

            var result = await MT5.IncludePositionClosePartialBySymbol(symbol, volume, deviation);
            if (result != null)
            {
                Log($"MT5.IncludePositionClosePartialBySymbol({symbol}, {volume}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionClosePartialBySymbol({symbol}, {volume}): failed");
            }
        }

        private async void button_IncludePosClosePartialByTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!ulong.TryParse(textBox_Include_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            ulong deviation = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Deviation5.Text))
            {
                if (!ulong.TryParse(textBox_Include_Deviation5.Text, out deviation))
                {
                    Log("invalid deviation");
                    return;
                }
            }

            var result = await MT5.IncludePositionClosePartialByTicket(ticket, volume, deviation);
            if (result != null)
            {
                Log($"MT5.IncludePositionClosePartialByTicket({ticket}, {volume}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludePositionClosePartialByTicket({ticket}, {volume}): failed");
            }
        }

        private async void button_IncludeOrderOpen5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            var typeStr = comboBox_Include_Type5.Text;
            if (string.IsNullOrEmpty(typeStr))
            {
                Log("select order type first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_ORDER_TYPE), typeStr, out var orderType))
            {
                Log("wrong order type");
                return;
            }

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            double limitPrice = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Price5.Text))
            {
                if (!double.TryParse(textBox_Include_Price5.Text, out limitPrice))
                {
                    Log("invalid price");
                    return;
                }
            }

            double price = limitPrice;
            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var typeTimeStr = comboBox_Include_TypeTime5.Text;
            ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC;
            if (!string.IsNullOrEmpty(typeTimeStr))
            {
                if (Enum.TryParse(typeof(ENUM_ORDER_TYPE_TIME), typeTimeStr, out var tt))
                {
                    typeTime = (ENUM_ORDER_TYPE_TIME)tt;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludeOrderOpen(symbol, (ENUM_ORDER_TYPE)orderType, volume, limitPrice, price, sl, tp, typeTime, null, comment);
            if (result != null)
            {
                Log($"MT5.IncludeOrderOpen({symbol}, {typeStr}, {volume}): Retcode={result.Retcode}, Order={result.Order}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeOrderOpen({symbol}, {typeStr}, {volume}): failed");
            }
        }

        private async void button_IncludeOrderModify5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!ulong.TryParse(textBox_Include_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            double price = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Price5.Text))
            {
                if (!double.TryParse(textBox_Include_Price5.Text, out price))
                {
                    Log("invalid price");
                    return;
                }
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var typeTimeStr = comboBox_Include_TypeTime5.Text;
            ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC;
            if (!string.IsNullOrEmpty(typeTimeStr))
            {
                if (Enum.TryParse(typeof(ENUM_ORDER_TYPE_TIME), typeTimeStr, out var tt))
                {
                    typeTime = (ENUM_ORDER_TYPE_TIME)tt;
                }
            }

            var result = await MT5.IncludeOrderModify(ticket, price, sl, tp, typeTime);
            if (result != null)
            {
                Log($"MT5.IncludeOrderModify({ticket}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeOrderModify({ticket}): failed");
            }
        }

        private async void button_IncludeOrderDelete5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!ulong.TryParse(textBox_Include_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            var result = await MT5.IncludeOrderDelete(ticket);
            if (result != null)
            {
                Log($"MT5.IncludeOrderDelete({ticket}): Retcode={result.Retcode}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeOrderDelete({ticket}): failed");
            }
        }

        private async void button_IncludeBuy5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            double price = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Price5.Text))
            {
                if (!double.TryParse(textBox_Include_Price5.Text, out price))
                {
                    Log("invalid price");
                    return;
                }
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludeBuy(volume, symbol, price, sl, tp, comment);
            if (result != null)
            {
                Log($"MT5.IncludeBuy({volume}, {symbol}): Retcode={result.Retcode}, Order={result.Order}, Deal={result.Deal}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeBuy({volume}, {symbol}): failed");
            }
        }

        private async void button_IncludeSell5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            double price = 0;
            if (!string.IsNullOrEmpty(textBox_Include_Price5.Text))
            {
                if (!double.TryParse(textBox_Include_Price5.Text, out price))
                {
                    Log("invalid price");
                    return;
                }
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludeSell(volume, symbol, price, sl, tp, comment);
            if (result != null)
            {
                Log($"MT5.IncludeSell({volume}, {symbol}): Retcode={result.Retcode}, Order={result.Order}, Deal={result.Deal}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeSell({volume}, {symbol}): failed");
            }
        }

        private async void button_IncludeBuyLimit5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            if (!double.TryParse(textBox_Include_Price5.Text, out var price))
            {
                Log("input price first");
                return;
            }

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var typeTimeStr = comboBox_Include_TypeTime5.Text;
            ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC;
            if (!string.IsNullOrEmpty(typeTimeStr))
            {
                if (Enum.TryParse(typeof(ENUM_ORDER_TYPE_TIME), typeTimeStr, out var tt))
                {
                    typeTime = (ENUM_ORDER_TYPE_TIME)tt;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludeBuyLimit(volume, price, symbol, sl, tp, typeTime, null, comment);
            if (result != null)
            {
                Log($"MT5.IncludeBuyLimit({volume}, {price}, {symbol}): Retcode={result.Retcode}, Order={result.Order}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeBuyLimit({volume}, {price}, {symbol}): failed");
            }
        }

        private async void button_IncludeBuyStop5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            if (!double.TryParse(textBox_Include_Price5.Text, out var price))
            {
                Log("input price first");
                return;
            }

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var typeTimeStr = comboBox_Include_TypeTime5.Text;
            ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC;
            if (!string.IsNullOrEmpty(typeTimeStr))
            {
                if (Enum.TryParse(typeof(ENUM_ORDER_TYPE_TIME), typeTimeStr, out var tt))
                {
                    typeTime = (ENUM_ORDER_TYPE_TIME)tt;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludeBuyStop(volume, price, symbol, sl, tp, typeTime, null, comment);
            if (result != null)
            {
                Log($"MT5.IncludeBuyStop({volume}, {price}, {symbol}): Retcode={result.Retcode}, Order={result.Order}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeBuyStop({volume}, {price}, {symbol}): failed");
            }
        }

        private async void button_IncludeSellLimit5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            if (!double.TryParse(textBox_Include_Price5.Text, out var price))
            {
                Log("input price first");
                return;
            }

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var typeTimeStr = comboBox_Include_TypeTime5.Text;
            ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC;
            if (!string.IsNullOrEmpty(typeTimeStr))
            {
                if (Enum.TryParse(typeof(ENUM_ORDER_TYPE_TIME), typeTimeStr, out var tt))
                {
                    typeTime = (ENUM_ORDER_TYPE_TIME)tt;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludeSellLimit(volume, price, symbol, sl, tp, typeTime, null, comment);
            if (result != null)
            {
                Log($"MT5.IncludeSellLimit({volume}, {price}, {symbol}): Retcode={result.Retcode}, Order={result.Order}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeSellLimit({volume}, {price}, {symbol}): failed");
            }
        }

        private async void button_IncludeSellStop5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            if (!double.TryParse(textBox_Include_Volume5.Text, out var volume))
            {
                Log("input volume first");
                return;
            }

            if (!double.TryParse(textBox_Include_Price5.Text, out var price))
            {
                Log("input price first");
                return;
            }

            var symbol = textBox_Include_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            double sl = 0;
            if (!string.IsNullOrEmpty(textBox_Include_SL5.Text))
            {
                if (!double.TryParse(textBox_Include_SL5.Text, out sl))
                {
                    Log("invalid SL");
                    return;
                }
            }

            double tp = 0;
            if (!string.IsNullOrEmpty(textBox_Include_TP5.Text))
            {
                if (!double.TryParse(textBox_Include_TP5.Text, out tp))
                {
                    Log("invalid TP");
                    return;
                }
            }

            var typeTimeStr = comboBox_Include_TypeTime5.Text;
            ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC;
            if (!string.IsNullOrEmpty(typeTimeStr))
            {
                if (Enum.TryParse(typeof(ENUM_ORDER_TYPE_TIME), typeTimeStr, out var tt))
                {
                    typeTime = (ENUM_ORDER_TYPE_TIME)tt;
                }
            }

            var comment = textBox_Include_Comment5.Text ?? string.Empty;

            var result = await MT5.IncludeSellStop(volume, price, symbol, sl, tp, typeTime, null, comment);
            if (result != null)
            {
                Log($"MT5.IncludeSellStop({volume}, {price}, {symbol}): Retcode={result.Retcode}, Order={result.Order}, Comment={result.Comment}");
            }
            else
            {
                Log($"MT5.IncludeSellStop({volume}, {price}, {symbol}): failed");
            }
        }
    }
}