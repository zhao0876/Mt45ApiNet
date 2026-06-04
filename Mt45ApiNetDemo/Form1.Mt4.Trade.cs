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
        #region Trade
        private async void button_OrderSend_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Trade_Symbol.Text;
            var opStr = comboBox_Trade_Operation.Text;
            if (string.IsNullOrEmpty(symbol) || string.IsNullOrEmpty(opStr))
            {
                Log("input symbol and select operation first");
                return;
            }
            if (!double.TryParse(textBox_Trade_Lots.Text, out var volume))
            {
                Log("input valid lots first");
                return;
            }
            if (!double.TryParse(textBox_Trade_Price.Text, out var price))
            {
                price = 0;
            }
            if (!int.TryParse(textBox_Trade_Slippage.Text, out var slippage))
            {
                slippage = 10;
            }
            if (!double.TryParse(textBox_Trade_StopLoss.Text, out var stoploss))
            {
                stoploss = 0;
            }
            if (!double.TryParse(textBox_Trade_TakeProfit.Text, out var takeprofit))
            {
                takeprofit = 0;
            }

            var op = opStr switch
            {
                "OP_BUY" => TradeOperation.OP_BUY,
                "OP_SELL" => TradeOperation.OP_SELL,
                "OP_BUYLIMIT" => TradeOperation.OP_BUYLIMIT,
                "OP_SELLLIMIT" => TradeOperation.OP_SELLLIMIT,
                "OP_BUYSTOP" => TradeOperation.OP_BUYSTOP,
                "OP_SELLSTOP" => TradeOperation.OP_SELLSTOP,
                _ => TradeOperation.OP_BUY
            };

            var comment = textBox_Trade_Comment.Text;
            if (!int.TryParse(textBox_Trade_Magic.Text, out var magic))
            {
                magic = 0;
            }

            if (string.IsNullOrEmpty(comment) && magic == 0)
            {
                var result = await MT4.OrderSend(symbol, op, volume, price, slippage, stoploss, takeprofit);
                Log($"MT4.OrderSend: {result}");
            }
            else if (!string.IsNullOrEmpty(comment) && magic == 0)
            {
                var result = await MT4.OrderSend(symbol, op, volume, price, slippage, stoploss, takeprofit, comment);
                Log($"MT4.OrderSend: {result}");
            }
            else if (string.IsNullOrEmpty(comment) && magic > 0)
            {
                var result = await MT4.OrderSend(symbol, op, volume, price, slippage, stoploss, takeprofit, "", magic);
                Log($"MT4.OrderSend: {result}");
            }
            else
            {
                var result = await MT4.OrderSend(symbol, op, volume, price, slippage, stoploss, takeprofit, comment, magic);
                Log($"MT4.OrderSend: {result}");
            }
        }

        private async void button_OrderSendBuy_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Trade_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            if (!double.TryParse(textBox_Trade_Lots.Text, out var volume))
            {
                Log("input valid volume first");
                return;
            }
            if (!int.TryParse(textBox_Trade_Slippage.Text, out var slippage))
            {
                slippage = 10;
            }

            var hasSL = double.TryParse(textBox_Trade_StopLoss.Text, out var stoploss);
            var hasTP = double.TryParse(textBox_Trade_TakeProfit.Text, out var takeprofit);
            var hasComment = !string.IsNullOrEmpty(textBox_Trade_Comment.Text);
            var hasMagic = int.TryParse(textBox_Trade_Magic.Text, out var magic);

            if (!hasSL && !hasTP && !hasComment && !hasMagic)
            {
                var result = await MT4.OrderSendBuy(symbol, volume, slippage);
                Log($"MT4.OrderSendBuy: {result}");
            }
            else if (hasSL && hasTP && !hasComment && !hasMagic)
            {
                var result = await MT4.OrderSendBuy(symbol, volume, slippage, stoploss, takeprofit);
                Log($"MT4.OrderSendBuy: {result}");
            }
            else if (hasSL && hasTP && hasComment && hasMagic)
            {
                var result = await MT4.OrderSendBuy(symbol, volume, slippage, stoploss, takeprofit, textBox_Trade_Comment.Text, magic);
                Log($"MT4.OrderSendBuy: {result}");
            }
            else
            {
                Log("invalid parameters for OrderSendBuy");
            }
        }

        private async void button_OrderSendSell_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Trade_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            if (!double.TryParse(textBox_Trade_Lots.Text, out var volume))
            {
                Log("input valid volume first");
                return;
            }
            if (!int.TryParse(textBox_Trade_Slippage.Text, out var slippage))
            {
                slippage = 10;
            }

            var hasSL = double.TryParse(textBox_Trade_StopLoss.Text, out var stoploss);
            var hasTP = double.TryParse(textBox_Trade_TakeProfit.Text, out var takeprofit);
            var hasComment = !string.IsNullOrEmpty(textBox_Trade_Comment.Text);
            var hasMagic = int.TryParse(textBox_Trade_Magic.Text, out var magic);

            if (!hasSL && !hasTP && !hasComment && !hasMagic)
            {
                var result = await MT4.OrderSendSell(symbol, volume, slippage);
                Log($"MT4.OrderSendSell: {result}");
            }
            else if (hasSL && hasTP && !hasComment && !hasMagic)
            {
                var result = await MT4.OrderSendSell(symbol, volume, slippage, stoploss, takeprofit);
                Log($"MT4.OrderSendSell: {result}");
            }
            else if (hasSL && hasTP && hasComment && hasMagic)
            {
                var result = await MT4.OrderSendSell(symbol, volume, slippage, stoploss, takeprofit, textBox_Trade_Comment.Text, magic);
                Log($"MT4.OrderSendSell: {result}");
            }
            else
            {
                Log("invalid parameters for OrderSendSell");
            }
        }

        private async void button_OrderClose_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_Trade_Ticket.Text, out var ticket))
            {
                Log("input valid ticket first");
                return;
            }

            var hasLots = double.TryParse(textBox_Trade_Lots.Text, out var lots);
            var hasSlippage = int.TryParse(textBox_Trade_Slippage.Text, out var slippage);

            if (!hasLots && !hasSlippage)
            {
                var result = await MT4.OrderClose(ticket, 10);
                Log($"MT4.OrderClose: {result}");
            }
            else if (hasLots && !hasSlippage)
            {
                var result = await MT4.OrderClose(ticket, lots, 10);
                Log($"MT4.OrderClose: {result}");
            }
            else if (!hasLots && hasSlippage)
            {
                var result = await MT4.OrderClose(ticket, slippage);
                Log($"MT4.OrderClose: {result}");
            }
            else
            {
                var result = await MT4.OrderClose(ticket, lots, slippage);
                Log($"MT4.OrderClose: {result}");
            }
        }

        private async void button_OrderCloseBy_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_Trade_Ticket.Text, out var ticket))
            {
                Log("input valid ticket first");
                return;
            }
            if (!int.TryParse(textBox_Trade_Opposite.Text, out var opposite))
            {
                Log("input valid opposite ticket first");
                return;
            }
            var result = await MT4.OrderCloseBy(ticket, opposite);
            Log($"MT4.OrderCloseBy: {result}");
        }

        private async void button_OrderDelete_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_Trade_Ticket.Text, out var ticket))
            {
                Log("input valid ticket first");
                return;
            }
            var result = await MT4.OrderDelete(ticket);
            Log($"MT4.OrderDelete: {result}");
        }

        private async void button_OrderModify_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_Trade_Ticket.Text, out var ticket))
            {
                Log("input valid ticket first");
                return;
            }
            if (!double.TryParse(textBox_Trade_Price.Text, out var price))
            {
                Log("input valid price first");
                return;
            }
            if (!double.TryParse(textBox_Trade_StopLoss.Text, out var stoploss))
            {
                stoploss = 0;
            }
            if (!double.TryParse(textBox_Trade_TakeProfit.Text, out var takeprofit))
            {
                takeprofit = 0;
            }

            var hasExpiration = DateTime.TryParse(textBox_Trade_Expiration.Text, out var expiration);

            if (!hasExpiration)
            {
                var result = await MT4.OrderModify(ticket, price, stoploss, takeprofit, DateTime.MinValue);
                Log($"MT4.OrderModify: {result}");
            }
            else
            {
                var result = await MT4.OrderModify(ticket, price, stoploss, takeprofit, expiration);
                Log($"MT4.OrderModify: {result}");
            }
        }


        #endregion
    }
}
