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
        #region Market

        private async void button_SymbolsTotal5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.SymbolsTotal(true);
            Log($"MT5.SymbolsTotal: {result}");
        }

        private async void button_SymbolName5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_Market_Pos5.Text, out var pos))
            {
                Log("input position first");
                return;
            }
            var result = await MT5.SymbolName(pos, false);
            Log($"MT5.SymbolName({pos}): {result}");
        }

        private async void button_SymbolSelect5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT5.SymbolSelect(symbol, true);
            Log($"MT5.SymbolSelect({symbol}): {result}");
        }

        private async void button_SymbolIsSynchronized5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT5.SymbolIsSynchronized(symbol);
            Log($"MT5.SymbolIsSynchronized({symbol}): {result}");
        }

        private async void button_SymbolInfoDouble5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var propIdStr = comboBox_SymbolInfoDouble5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select SymbolInfoDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_SYMBOL_INFO_DOUBLE), propIdStr, out var propId))
            {
                Log("wrong SymbolInfoDouble mode");
                return;
            }
            var result = await MT5.SymbolInfoDouble(symbol, (ENUM_SYMBOL_INFO_DOUBLE)propId);
            Log($"MT5.SymbolInfoDouble({symbol}, {propIdStr}): {result}");
        }

        private async void button_SymbolInfoInteger5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var propIdStr = comboBox_SymbolInfoInteger5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select SymbolInfoInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_SYMBOL_INFO_INTEGER), propIdStr, out var propId))
            {
                Log("wrong SymbolInfoInteger mode");
                return;
            }
            var result = await MT5.SymbolInfoInteger(symbol, (ENUM_SYMBOL_INFO_INTEGER)propId);
            Log($"MT5.SymbolInfoInteger({symbol}, {propIdStr}): {result}");
        }

        private async void button_SymbolInfoString5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var propIdStr = comboBox_SymbolInfoString5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select SymbolInfoString mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_SYMBOL_INFO_STRING), propIdStr, out var propId))
            {
                Log("wrong SymbolInfoString mode");
                return;
            }
            var result = await MT5.SymbolInfoString(symbol, (ENUM_SYMBOL_INFO_STRING)propId);
            Log($"MT5.SymbolInfoString({symbol}, {propIdStr}): {result}");
        }

        private async void button_SymbolInfoTick5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var quote = await MT5.SymbolInfoTick(symbol);
            if (quote  != null)
            {
                Log($"MT5.SymbolInfoTick({symbol}): Bid={quote.Bid}, Ask={quote.Ask}, Last={quote.Last}, Volume={quote.Volume}");
            }
            else
            {
                Log($"MT5.SymbolInfoTick({symbol}): failed");
            }
        }

        private async void button_MarketBookAdd5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT5.MarketBookAdd(symbol);
            Log($"MT5.MarketBookAdd({symbol}): {result}");
        }

        private async void button_MarketBookRelease5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT5.MarketBookRelease(symbol);
            Log($"MT5.MarketBookRelease({symbol}): {result}");
        }

        private async void button_MarketBookGet5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Market_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var book = await MT5.MarketBookGet(symbol);
            if (book != null && book.Length > 0)
            {
                Log($"MT5.MarketBookGet({symbol}): {book.Length} records");
                foreach (var item in book)
                {
                    Log($"  {item}");
                }
            }
            else
            {
                Log($"MT5.MarketBookGet({symbol}): no data");
            }
        }


        #endregion
    }
}