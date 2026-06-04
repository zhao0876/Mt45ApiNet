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
        #region Custom
        private async void button_GetOpenOrder_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!int.TryParse(textBox_custom_param_ticket.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            var result = await MT4.GetOpenOrder(ticket);
            Log($"MT4.GetOpenOrder: {result}");
        }

        private async void button_GetHistoryOrder_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!int.TryParse(textBox_custom_param_ticket.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }

            var result = await MT4.GetHistoryOrder(ticket);
            Log($"MT4.GetHistoryOrder: {result}");
        }

        private async void button_GetOpenOrders_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;


            var result = await MT4.GetOpenOrders();
            Log($"MT4.GetOpenOrders: count {result?.Count}");
        }

        private async void button_GetHistoryOrders_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;


            var result = await MT4.GetHistoryOrders();
            Log($"MT4.GetHistoryOrders: count {result?.Count}");
        }
        private async void button_OrderCloseAll_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.OrderCloseAll();
            Log($"MT4.OrderCloseAll: {result}");
        }

        private async void button_Subscribe_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var symbol = textBox_custom_param_symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            var result = await MT4.Subscribe(symbol);
            Log($"MT4.Subscribe: {result}");


        }

        private async void button_UnSubscribe_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var symbol = textBox_custom_param_symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            var result = await MT4.UnSubscribe(symbol);
            Log($"MT4.UnSubscribe: {result}");


        }

        private async void button_UnSubscribeAll_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.UnSubscribeAll();
            Log($"MT4.UnSubscribeAll: {result}");
        }


        private async void button_Subscribed_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.Subscribed();
            Log($"MT4.Subscribed: count  {result.Count}");
            if (result.Count > 0)
            {
                var detail = string.Join(",", result);
                Log(detail);
            }
        }

        private async void button_GetQuote_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_custom_param_symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT4.GetQuote(symbol);
            Log($"MT4.GetQuote: {symbol}  {result?.Ask} : {result?.Bid}");

        }

        private async void button_ChangeAccount_Click(object sender, EventArgs e)
        {
        }

        private async void button_CopyRates_Click(object sender, EventArgs e)
        {
        }

        private async void button_Session_Click(object sender, EventArgs e)
        {
        }


        #endregion
    }
}
