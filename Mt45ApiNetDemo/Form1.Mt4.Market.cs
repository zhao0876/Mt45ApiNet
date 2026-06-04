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
        #region Market
        private async void button_MarketInfo_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var symbol = textBox_Market_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;
            }

            var PropId = comboBox_MarketInfo.Text;
            if (string.IsNullOrEmpty(PropId))
            {
                Log("select MarketInfo mode first");
                return;
            }

            if (!Enum.TryParse(typeof(MarketInfoModeType), PropId, out var MarketInfoMode))
            {
                Log("wrong MarketInfo mode ");
                return;
            }

            var result = await MT4.MarketInfo(symbol, (MarketInfoModeType)MarketInfoMode);

            Log($"MT4.MarketInfo  mode : {(MarketInfoModeType)MarketInfoMode} , result : {result}");
        }

        private async void button_SymbolsTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.SymbolsTotal(true);

            Log($"MT4.SymbolsTotal : {result}");
        }

        private async void button_SymbolName_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            if (!int.TryParse(textBox_Market_Pos.Text, out var pos))
            {
                Log("input valid position first");
                return;
            }

            var result = await MT4.SymbolName(pos, true);

            Log($"MT4.SymbolName : {result}");
        }

        private async void button_SymbolSelect_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var symbol = textBox_Market_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;
            }

            var result = await MT4.SymbolSelect(symbol, true);

            Log($"MT4.SymbolSelect : {result}");
        }

        private async void button_SymbolInfoInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var symbol = textBox_Market_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;
            }

            var PropId = comboBox_SymbolInfoInteger.Text;
            if (string.IsNullOrEmpty(PropId))
            {
                Log("select SymbolInfoInteger mode first");
                return;
            }

            if (!Enum.TryParse(typeof(EnumSymbolInfoInteger), PropId, out var SymbolInfoInteger))
            {
                Log("wrong SymbolInfoInteger mode ");
                return;
            }


            var result = await MT4.SymbolInfoInteger(symbol, (EnumSymbolInfoInteger)SymbolInfoInteger);

            Log($"MT4.SymbolInfoInteger  mode : {(EnumSymbolInfoInteger)SymbolInfoInteger} , result : {result}");
        }

        private async void button_SymbolInfoDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var symbol = textBox_Market_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;
            }

            var PropId = comboBox_SymbolInfoDouble.Text;
            if (string.IsNullOrEmpty(PropId))
            {
                Log("select SymbolInfoDouble mode first");
                return;
            }

            if (!Enum.TryParse(typeof(EnumSymbolInfoDouble), PropId, out var SymbolInfoDouble))
            {
                Log("wrong SymbolInfoDouble mode ");
                return;
            }

            var result = await MT4.SymbolInfoDouble(symbol, (EnumSymbolInfoDouble)SymbolInfoDouble);

            Log($"MT4.SymbolInfoDouble  mode : {(EnumSymbolInfoDouble)SymbolInfoDouble} , result : {result}");
        }

        private async void button_SymbolInfoString_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var symbol = textBox_Market_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;
            }

            var PropId = comboBox_SymbolInfoString.Text;
            if (string.IsNullOrEmpty(PropId))
            {
                Log("select SymbolInfoString mode first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_SYMBOL_INFO_STRING), PropId, out var SymbolInfoString))
            {
                Log("wrong SymbolInfoString mode ");
                return;
            }

            var result = await MT4.SymbolInfoString(symbol, (ENUM_SYMBOL_INFO_STRING)SymbolInfoString);

            Log($"MT4.SymbolInfoString  mode : {(ENUM_SYMBOL_INFO_STRING)SymbolInfoString} , result : {result}");
        }

        private async void button_SymbolInfoTick_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var symbol = textBox_Market_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;
            }

            var result = await MT4.SymbolInfoTick(symbol);

            Log($"MT4.SymbolInfoTick : {result.Ask} - {result.Bid} - {result.Last} , {result.Time}");
        }

        private async void button_SeriesInfoInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var symbol = textBox_Market_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;
            }

            var Timeframe = comboBox_market_Timeframe.Text;
            if (string.IsNullOrEmpty(Timeframe))
            {
                Log("select Timeframe first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Timeframe, out var TimeframeEnum))
            {
                Log("wrong Timeframe ");
                return;
            }

            var PropId = comboBox_SeriesInfoInteger.Text;
            if (string.IsNullOrEmpty(PropId))
            {
                Log("select SeriesInfoInteger mode first");
                return;
            }

            if (!Enum.TryParse(typeof(EnumSeriesInfoInteger), PropId, out var SeriesInfoInteger))
            {
                Log("wrong SeriesInfoInteger mode ");
                return;
            }

            var result = await MT4.SeriesInfoInteger(symbol, (ENUM_TIMEFRAMES)TimeframeEnum, (EnumSeriesInfoInteger)SeriesInfoInteger);

            Log($"MT4.SeriesInfoInteger  timeframe : {(ENUM_TIMEFRAMES)TimeframeEnum} , mode : {(EnumSeriesInfoInteger)SeriesInfoInteger} , result : {result}");
        }
        #endregion
    }
}
