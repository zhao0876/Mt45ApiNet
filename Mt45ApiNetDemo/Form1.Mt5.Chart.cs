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
        #region Chart

        private async void button_chart5_ChartId_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.ChartId();
            Log($"MT5.ChartId: {result}");
        }

        private async void button_chart5_ChartRedraw_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            await MT5.ChartRedraw(chartid);
            Log($"MT5.ChartRedraw: completed");
        }

        private async void button_chart5_ChartApplyTemplate_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var filename = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(filename))
            {
                Log("input template filename in text field");
                return;
            }
            var result = await MT5.ChartApplyTemplate(chartid, filename);
            Log($"MT5.ChartApplyTemplate: {result}");
        }

        private async void button_chart5_ChartSaveTemplate_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var filename = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(filename))
            {
                Log("input template filename in text field");
                return;
            }
            var result = await MT5.ChartSaveTemplate(chartid, filename);
            Log($"MT5.ChartSaveTemplate: {result}");
        }

        private async void button_chart5_ChartWindowFind_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var shortname = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(shortname))
            {
                Log("input indicator shortname in text field");
                return;
            }
            var result = await MT5.ChartWindowFind(chartid, shortname);
            Log($"MT5.ChartWindowFind: {result}");
        }

        private async void button_chart5_ChartTimePriceToXY_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = 0;
            }


            if (!DateTime.TryParse(textBox_chart_param5_times.Text, out var time))
            {
                Log("input time in value field");
                return;
            }



            if (!double.TryParse(textBox_chart_param5_prices.Text, out var price))
            {
                Log("input price in price field");
                return;
            }
            var result = await MT5.ChartTimePriceToXY(chartid, subWindow, time, price);
            Log($"MT5.ChartTimePriceToXY:  X={result.X}, Y={result.Y}");
        }

        private async void button_chart5_ChartXYToTimePrice_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var x))
            {
                Log("input x in index field");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_shift.Text, out var y))
            {
                Log("input y in shift field");
                return;
            }
            var result = await MT5.ChartXYToTimePrice(chartid, x, y);
            Log($"MT5.ChartXYToTimePrice:  SubWindow={result.SubWindow}, Time={result.Time}, Price={result.Price}");
        }

        private async void button_chart5_ChartOpen_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_chart_param5_symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT5.ChartOpen(symbol, ENUM_TIMEFRAMES.PERIOD_CURRENT);
            Log($"MT5.ChartOpen: {result}");
        }

        private async void button_chart5_ChartFirst_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.ChartFirst();
            Log($"MT5.ChartFirst: {result}");
        }

        private async void button_chart5_ChartNext_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var result = await MT5.ChartNext(chartid);
            Log($"MT5.ChartNext: {result}");
        }

        private async void button_chart5_ChartClose_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var result = await MT5.ChartClose(chartid);
            Log($"MT5.ChartClose: {result}");
        }

        private async void button_chart5_ChartSymbol_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var result = await MT5.ChartSymbol(chartid);
            Log($"MT5.ChartSymbol: {result}");
        }

        private async void button_chart5_ChartPeriod_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var result = await MT5.ChartPeriod(chartid);
            Log($"MT5.ChartPeriod: {result}");
        }

        private async void button_chart5_ChartSetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!double.TryParse(textBox_chart_param5_value.Text, out var value))
            {
                Log("input value first");
                return;
            }
            var result = await MT5.ChartSetDouble(chartid, ENUM_CHART_PROPERTY_DOUBLE.CHART_SHIFT_SIZE, value);
            Log($"MT5.ChartSetDouble: {result}");
        }

        private async void button_chart5_ChartSetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!long.TryParse(textBox_chart_param5_index.Text, out var value))
            {
                Log("input value in index field");
                return;
            }
            var result = await MT5.ChartSetInteger(chartid, ENUM_CHART_PROPERTY_INTEGER.CHART_MODE, value);
            Log($"MT5.ChartSetInteger: {result}");
        }

        private async void button_chart5_ChartSetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var value = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(value))
            {
                Log("input value in text field");
                return;
            }
            var result = await MT5.ChartSetString(chartid, ENUM_CHART_PROPERTY_STRING.CHART_COMMENT, value);
            Log($"MT5.ChartSetString: {result}");
        }

        private async void button_chart5_ChartGetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var result = await MT5.ChartGetDouble(chartid, ENUM_CHART_PROPERTY_DOUBLE.CHART_SHIFT_SIZE);
            Log($"MT5.ChartGetDouble: {result}");
        }

        private async void button_chart5_ChartGetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var result = await MT5.ChartGetInteger(chartid, ENUM_CHART_PROPERTY_INTEGER.CHART_MODE);
            Log($"MT5.ChartGetInteger: {result}");
        }

        private async void button_chart5_ChartGetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var result = await MT5.ChartGetString(chartid, ENUM_CHART_PROPERTY_STRING.CHART_EXPERT_NAME);
            Log($"MT5.ChartGetString: {result}");
        }

        private async void button_chart5_ChartNavigate_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var position))
            {
                Log("input position in index field");
                return;
            }
            var result = await MT5.ChartNavigate(chartid, ENUM_CHART_POSITION.CHART_BEGIN, position);
            Log($"MT5.ChartNavigate: {result}");
        }

        private async void button_chart5_ChartSetSymbolPeriod_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var symbol = textBox_chart_param5_symbol.Text;
            var timeframeStr = comboBox_chart_param5_timeframe.Text;
            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframeStr, out var timeframe))
            {
                timeframe = ENUM_TIMEFRAMES.PERIOD_CURRENT;
            }
            var result = await MT5.ChartSetSymbolPeriod(chartid, symbol, (ENUM_TIMEFRAMES)timeframe);
            Log($"MT5.ChartSetSymbolPeriod: {result}");
        }

        private async void button_chart5_ChartScreenShot_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var filename = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(filename))
            {
                filename = "chart_screenshot.png";
            }
            var result = await MT5.ChartScreenShot(chartid, filename, 800, 600);
            Log($"MT5.ChartScreenShot: {result}");
        }

        private async void button_chart5_ChartIndicatorDelete_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = 0;
            }
            var shortname = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(shortname))
            {
                Log("input indicator shortname in text field");
                return;
            }
            var result = await MT5.ChartIndicatorDelete(chartid, subWindow, shortname);
            Log($"MT5.ChartIndicatorDelete: {result}");
        }

        private async void button_chart5_ChartIndicatorName_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = 0;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT5.ChartIndicatorName(chartid, subWindow, index);
            Log($"MT5.ChartIndicatorName: {result}");
        }

        private async void button_chart5_ChartIndicatorsTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = 0;
            }
            var result = await MT5.ChartIndicatorsTotal(chartid, subWindow);
            Log($"MT5.ChartIndicatorsTotal: {result}");
        }

        private async void button_chart5_ChartWindowOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.ChartWindowOnDropped();
            Log($"MT5.ChartWindowOnDropped: {result}");
        }

        private async void button_chart5_ChartPriceOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.ChartPriceOnDropped();
            Log($"MT5.ChartPriceOnDropped: {result}");
        }

        private async void button_chart5_ChartTimeOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.ChartTimeOnDropped();
            Log($"MT5.ChartTimeOnDropped: {result}");
        }

        private async void button_chart5_ChartXOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.ChartXOnDropped();
            Log($"MT5.ChartXOnDropped: {result}");
        }

        private async void button_chart5_ChartYOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.ChartYOnDropped();
            Log($"MT5.ChartYOnDropped: {result}");
        }


        private async void button_chart5_ChartIndicatorAdd_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = 0;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var indicatorHandle))
            {
                Log("input indicator handle in index field");
                return;
            }
            var result = await MT5.ChartIndicatorAdd(chartid, subWindow, indicatorHandle);
            Log($"MT5.ChartIndicatorAdd: {result}");
        }

        private async void button_chart5_ChartIndicatorGet_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = 0;
            }
            var shortname = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(shortname))
            {
                Log("input indicator shortname in text field");
                return;
            }
            var result = await MT5.ChartIndicatorGet(chartid, subWindow, shortname);
            Log($"MT5.ChartIndicatorGet: {result}");
        }

        private async void button_chart5_Bars_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_chart_param5_symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var timeframeStr = comboBox_chart_param5_timeframe.Text;
            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframeStr, out var timeframe))
            {
                timeframe = ENUM_TIMEFRAMES.PERIOD_CURRENT;
            }
            var result = await MT5.Bars(symbol, (ENUM_TIMEFRAMES)timeframe);
            Log($"MT5.Bars: {result}");
        }

        private async void button_chart5_Bars2_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_chart_param5_symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var timeframeStr = comboBox_chart_param5_timeframe.Text;
            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframeStr, out var timeframe))
            {
                timeframe = ENUM_TIMEFRAMES.PERIOD_CURRENT;
            }

            if (!DateTime.TryParse(textBox_chart_param5_times.Text, out var startTime))
            {
                Log("input time in value field");
                return;
            }
            var stopTime = DateTime.Now;
            var result = await MT5.Bars2(symbol, (ENUM_TIMEFRAMES)timeframe, startTime, stopTime);
            Log($"MT5.Bars2: {result}");
        }

        private async void button_chart5_BarsCalculated_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_chart_param5_index.Text, out var indicatorHandle))
            {
                Log("input indicator handle in index field");
                return;
            }
            var result = await MT5.BarsCalculated(indicatorHandle);
            Log($"MT5.BarsCalculated: {result}");
        }

        #endregion
    }
}