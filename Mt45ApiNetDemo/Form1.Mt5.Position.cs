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
        #region Position

        private async void button_PositionSelectByTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!ulong.TryParse(textBox_Order_Ticket5.Text, out var ticket))
            {
                Log("input ticket first");
                return;
            }
            var result = await MT5.PositionSelectByTicket(ticket);
            Log($"MT5.PositionSelectByTicket({ticket}): {result}");
        }
        private async void button_PositionsTotal5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.PositionsTotal();
            Log($"MT5.PositionsTotal: {result}");
        }

        private async void button_PositionGetTicket5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_Order_Index5.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT5.PositionGetTicket(index);
            Log($"MT5.PositionGetTicket({index}): {result}");
        }

        private async void button_PositionGetSymbol5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_Order_Index5.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT5.PositionGetSymbol(index);
            Log($"MT5.PositionGetSymbol({index}): {result}");
        }

        private async void button_PositionSelect5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Order_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT5.PositionSelect(symbol);
            Log($"MT5.PositionSelect({symbol}): {result}");
        }

        private async void button_PositionGetDouble5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_PositionGetDouble5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select PositionGetDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_POSITION_PROPERTY_DOUBLE), propIdStr, out var propId))
            {
                Log("wrong PositionGetDouble mode");
                return;
            }
            var result = await MT5.PositionGetDouble((ENUM_POSITION_PROPERTY_DOUBLE)propId);
            Log($"MT5.PositionGetDouble({propIdStr}): {result}");
        }

        private async void button_PositionGetInteger5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_PositionGetInteger5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select PositionGetInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_POSITION_PROPERTY_INTEGER), propIdStr, out var propId))
            {
                Log("wrong PositionGetInteger mode");
                return;
            }
            var result = await MT5.PositionGetInteger((ENUM_POSITION_PROPERTY_INTEGER)propId);
            Log($"MT5.PositionGetInteger({propIdStr}): {result}");
        }

        private async void button_PositionGetString5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_PositionGetString5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select PositionGetString mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_POSITION_PROPERTY_STRING), propIdStr, out var propId))
            {
                Log("wrong PositionGetString mode");
                return;
            }
            var result = await MT5.PositionGetString((ENUM_POSITION_PROPERTY_STRING)propId);
            Log($"MT5.PositionGetString({propIdStr}): {result}");
        }

        #endregion
    }
}