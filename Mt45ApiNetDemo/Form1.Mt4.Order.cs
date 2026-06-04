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
        #region Order
        private async void button_OrdersTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrdersTotal();
            Log($"MT4.OrdersTotal: {result}");
        }

        private async void button_OrdersHistoryTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrdersHistoryTotal();
            Log($"MT4.OrdersHistoryTotal: {result}");
        }

        private async void button_OrderSelect_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var modeStr = comboBox_OrderSelectMode.Text;
            var sourceStr = comboBox_OrderSelectSource.Text;
            if (string.IsNullOrEmpty(modeStr) || string.IsNullOrEmpty(sourceStr))
            {
                Log("select mode and source first");
                return;
            }
            if (!int.TryParse(textBox_order_index.Text, out var index))
            {
                Log("input valid order index first");
                return;
            }
            var mode = modeStr == "SELECT_BY_POS" ? OrderSelectMode.SELECT_BY_POS : OrderSelectMode.SELECT_BY_TICKET;
            var source = sourceStr == "MODE_TRADES" ? OrderSelectSource.MODE_TRADES : OrderSelectSource.MODE_HISTORY;
            var reslut = await MT4.OrderSelect(index, mode, source);
            Log($"MT4.OrderSelect: {reslut}");
        }

        private async void button_OrderPrint_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            await MT4.OrderPrint();
            Log("MT4.OrderPrint: completed");
        }

        private async void button_OrderTicket_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderTicket();
            Log($"MT4.OrderTicket: {result}");
        }

        private async void button_OrderSymbol_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderSymbol();
            Log($"MT4.OrderSymbol: {result}");
        }

        private async void button_OrderType_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderType();
            Log($"MT4.OrderType: {result}");
        }

        private async void button_OrderOpenPrice_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderOpenPrice();
            Log($"MT4.OrderOpenPrice: {result}");
        }

        private async void button_OrderOpenPriceByTicket_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_order_ticket.Text, out var ticket))
            {
                Log("input valid order ticket first");
                return;
            }
            var result = await MT4.OrderOpenPrice(ticket);
            Log($"MT4.OrderOpenPrice({ticket}): {result}");
        }

        private async void button_OrderClosePrice_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderClosePrice();
            Log($"MT4.OrderClosePrice: {result}");
        }

        private async void button_OrderClosePriceByTicket_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_order_ticket.Text, out var ticket))
            {
                Log("input valid order ticket first");
                return;
            }
            var result = await MT4.OrderClosePrice(ticket);
            Log($"MT4.OrderClosePrice({ticket}): {result}");
        }

        private async void button_OrderLots_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderLots();
            Log($"MT4.OrderLots: {result}");
        }

        private async void button_OrderOpenTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderOpenTime();
            Log($"MT4.OrderOpenTime: {result}");
        }

        private async void button_OrderCloseTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderCloseTime();
            Log($"MT4.OrderCloseTime: {result}");
        }

        private async void button_OrderProfit_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderProfit();
            Log($"MT4.OrderProfit: {result}");
        }

        private async void button_OrderComment_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderComment();
            Log($"MT4.OrderComment: {result}");
        }

        private async void button_OrderCommission_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderCommission();
            Log($"MT4.OrderCommission: {result}");
        }

        private async void button_OrderMagicNumber_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderMagicNumber();
            Log($"MT4.OrderMagicNumber: {result}");
        }

        private async void button_OrderSwap_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderSwap();
            Log($"MT4.OrderSwap: {result}");
        }

        private async void button_OrderExpiration_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderExpiration();
            Log($"MT4.OrderExpiration: {result}");
        }

        private async void button_OrderTakeProfit_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderTakeProfit();
            Log($"MT4.OrderTakeProfit: {result}");
        }

        private async void button_OrderStopLoss_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderStopLoss();
            Log($"MT4.OrderStopLoss: {result}");
        }
        #endregion
    }
}
