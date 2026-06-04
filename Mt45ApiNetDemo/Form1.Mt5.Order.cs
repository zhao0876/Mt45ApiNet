using Mt45ApiNet;
using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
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

        private async void button_OrdersTotal5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.OrdersTotal();
            Log($"MT5.OrdersTotal: {result}");
        }

        private async void button_OrderGetTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_Order_Index5.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT5.OrderGetTicket(index);
            Log($"MT5.OrderGetTicket({index}): {result}");
        }

        private async void button_OrderSelect5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var result = await MT5.OrderSelect(ticket);
            Log($"MT5.OrderSelect({ticket}): {result}");
        }

        private async void button_OrderCalcMargin5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Order_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            if (!double.TryParse(textBox_Order_Index5.Text, out var volume))
            {
                Log("input volume in index field");
                return;
            }
            var result = await MT5.OrderCalcMargin(ENUM_ORDER_TYPE.ORDER_TYPE_BUY, symbol, volume, 1.0);
            Log($"MT5.OrderCalcMargin({symbol}, {volume}):  Margin={result}");
        }

        private async void button_OrderCalcProfit5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Order_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            if (!double.TryParse(textBox_Order_Index5.Text, out var volume))
            {
                Log("input volume in index field");
                return;
            }
            var result = await MT5.OrderCalcProfit(ENUM_ORDER_TYPE.ORDER_TYPE_BUY, symbol, volume, 1.0, 1.1);
            Log($"MT5.OrderCalcProfit({symbol}, {volume}):  Profit={result}");
        }

        private async void button_OrderGetDouble5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_OrderGetDouble5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select OrderGetDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ORDER_PROPERTY_DOUBLE), propIdStr, out var propId))
            {
                Log("wrong OrderGetDouble mode");
                return;
            }
            var result = await MT5.OrderGetDouble((ENUM_ORDER_PROPERTY_DOUBLE)propId);
            Log($"MT5.OrderGetDouble({propIdStr}): {result}");
        }

        private async void button_OrderGetInteger5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_OrderGetInteger5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select OrderGetInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ORDER_PROPERTY_INTEGER), propIdStr, out var propId))
            {
                Log("wrong OrderGetInteger mode");
                return;
            }
            var result = await MT5.OrderGetInteger((ENUM_ORDER_PROPERTY_INTEGER)propId);
            Log($"MT5.OrderGetInteger({propIdStr}): {result}");
        }

        private async void button_OrderGetString5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_OrderGetString5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select OrderGetString mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ORDER_PROPERTY_STRING), propIdStr, out var propId))
            {
                Log("wrong OrderGetString mode");
                return;
            }
            var result = await MT5.OrderGetString((ENUM_ORDER_PROPERTY_STRING)propId);
            Log($"MT5.OrderGetString({propIdStr}): {result}");
        }

        #endregion
    }
}