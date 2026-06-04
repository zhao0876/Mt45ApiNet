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
        #region History

        private async void button_HistorySelect5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.HistorySelect(DateTime.Today.AddDays(-7), DateTime.Now);
            Log($"MT5.HistorySelect: {result}");
        }


        private async void button_HistorySelectByPosition_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_Order_Ticket5.Text, out var positionId))
            {
                Log("input position id first");
                return;
            }
            var result = await MT5.HistorySelectByPosition(positionId);
            Log($"MT5.HistorySelectByPosition({positionId}): {result}");
        }

        private async void button_HistoryOrdersTotal5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.HistoryOrdersTotal();
            Log($"MT5.HistoryOrdersTotal: {result}");
        }

        private async void button_HistoryOrderSelect_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var result = await MT5.HistoryOrderSelect(ticket);
            Log($"MT5.HistoryOrderSelect({ticket}): {result}");
        }


        private async void button_HistoryOrderGetDouble5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var propIdStr = comboBox_HistoryOrderGetDouble5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select HistoryOrderGetDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ORDER_PROPERTY_DOUBLE), propIdStr, out var propId))
            {
                Log("wrong HistoryOrderGetDouble mode");
                return;
            }
            var result = await MT5.HistoryOrderGetDouble(ticket, (ENUM_ORDER_PROPERTY_DOUBLE)propId);
            Log($"MT5.HistoryOrderGetDouble({ticket}, {propIdStr}): {result}");
        }

        private async void button_HistoryOrderGetInteger5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var propIdStr = comboBox_HistoryOrderGetInteger5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select HistoryOrderGetInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ORDER_PROPERTY_INTEGER), propIdStr, out var propId))
            {
                Log("wrong HistoryOrderGetInteger mode");
                return;
            }
            var result = await MT5.HistoryOrderGetInteger(ticket, (ENUM_ORDER_PROPERTY_INTEGER)propId);
            Log($"MT5.HistoryOrderGetInteger({ticket}, {propIdStr}): {result}");
        }

        private async void button_HistoryOrderGetString5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var propIdStr = comboBox_HistoryOrderGetString5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select HistoryOrderGetString mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ORDER_PROPERTY_STRING), propIdStr, out var propId))
            {
                Log("wrong HistoryOrderGetString mode");
                return;
            }
            var result = await MT5.HistoryOrderGetString(ticket, (ENUM_ORDER_PROPERTY_STRING)propId);
            Log($"MT5.HistoryOrderGetString({ticket}, {propIdStr}): {result}");
        }

        private async void button_HistoryDealsTotal5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.HistoryDealsTotal();
            Log($"MT5.HistoryDealsTotal: {result}");
        }

        private async void button_HistoryOrderGetTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_Order_Index5.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT5.HistoryOrderGetTicket(index);
            Log($"MT5.HistoryOrderGetTicket({index}): {result}");
        }

        private async void button_HistoryDealGetTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_Order_Index5.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT5.HistoryDealGetTicket(index);
            Log($"MT5.HistoryDealGetTicket({index}): {result}");
        }


        private async void button_HistoryDealSelect5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var result = await MT5.HistoryDealSelect(ticket);
            Log($"MT5.HistoryDealSelect({ticket}): {result}");
        }

        private async void button_HistoryDealGetString5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var propIdStr = comboBox_HistoryDealGetString5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select HistoryDealGetString mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_DEAL_PROPERTY_STRING), propIdStr, out var propId))
            {
                Log("wrong HistoryDealGetString mode");
                return;
            }
            var result = await MT5.HistoryDealGetString(ticket, (ENUM_DEAL_PROPERTY_STRING)propId);
            Log($"MT5.HistoryDealGetString({ticket}, {propIdStr}): {result}");
        }

        private async void button_HistoryDealGetDouble5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var propIdStr = comboBox_HistoryDealGetDouble5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select HistoryDealGetDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_DEAL_PROPERTY_DOUBLE), propIdStr, out var propId))
            {
                Log("wrong HistoryDealGetDouble mode");
                return;
            }
            var result = await MT5.HistoryDealGetDouble(ticket, (ENUM_DEAL_PROPERTY_DOUBLE)propId);
            Log($"MT5.HistoryDealGetDouble({ticket}, {propIdStr}): {result}");
        }

        private async void button_HistoryDealGetInteger5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var propIdStr = comboBox_HistoryDealGetInteger5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select HistoryDealGetInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_DEAL_PROPERTY_INTEGER), propIdStr, out var propId))
            {
                Log("wrong HistoryDealGetInteger mode");
                return;
            }
            var result = await MT5.HistoryDealGetInteger(ticket, (ENUM_DEAL_PROPERTY_INTEGER)propId);
            Log($"MT5.HistoryDealGetInteger({ticket}, {propIdStr}): {result}");
        }
        #endregion
    }
}