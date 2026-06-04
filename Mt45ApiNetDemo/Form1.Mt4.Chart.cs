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
        #region chart
        private async void button_Chart_Alert_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            await MT4.Alert("Test Alert");
            Log($"MT4.Alert: done");
        }

        private async void button_Chart_Comment_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            await MT4.Comment("Test Comment");
            Log($"MT4.Comment: done");
        }

        private async void button_Chart_MessageBox_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.MessageBox("Test MessageBox", "Title");
            Log($"MT4.MessageBox: {result}");
        }

        private async void button_Chart_PlaySound_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.PlaySound("news.wav");
            Log($"MT4.PlaySound: {result}");
        }

        private async void button_Chart_iBars_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            var timeframe = comboBox__chart_param_Timeframe.Text;
            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            var result = await MT4.iBars(symbol, (ENUM_TIMEFRAMES)enumframe);
            Log($"MT4.iBars: {result}");
        }

        private async void button_Chart_iBarShift_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var timeframe = comboBox__chart_param_Timeframe.Text;
            var time = dateTimePicker___chart_param_time.Value;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }


            var result = await MT4.iBarShift(symbol, (ENUM_TIMEFRAMES)enumframe, time, false);
            Log($"MT4.iBarShift: {result}");
        }

        private async void button_Chart_iClose_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var timeframe = comboBox__chart_param_Timeframe.Text;
            var shift = 0;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            var result = await MT4.iClose(symbol, (ENUM_TIMEFRAMES)enumframe, shift);
            Log($"MT4.iClose: {result}");
        }

        private async void button_Chart_iHigh_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var timeframe = comboBox__chart_param_Timeframe.Text;
            var shift = 0;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            var result = await MT4.iHigh(symbol, (ENUM_TIMEFRAMES)enumframe, shift);
            Log($"MT4.iHigh: {result}");
        }

        private async void button_Chart_iHighest_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;
            var type = comboBox__chart_param_Series_Identifier.Text;
            var start = 0;
            var count = 10;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            if (!Enum.TryParse(typeof(SeriesIdentifier), type, out var enumtype))
            {
                Log("select Series Identifier first");
                return;
            }

            var result = await MT4.iHighest(symbol, (ENUM_TIMEFRAMES)enumframe, (SeriesIdentifier)enumtype, start, count);
            Log($"MT4.iHighest: {result}");
        }

        private async void button_Chart_iLow_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;
            var shift = 0;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            var result = await MT4.iLow(symbol, (ENUM_TIMEFRAMES)enumframe, shift);
            Log($"MT4.iLow: {result}");
        }

        private async void button_Chart_iLowest_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;
            var type = comboBox__chart_param_Series_Identifier.Text;
            var start = 0;
            var count = 10;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            if (!Enum.TryParse(typeof(SeriesIdentifier), type, out var enumtype))
            {
                Log("select Series Identifier first");
                return;
            }

            var result = await MT4.iLowest(symbol, (ENUM_TIMEFRAMES)enumframe, (SeriesIdentifier)enumtype, start, count);
            Log($"MT4.iLowest: {result}");
        }

        private async void button_Chart_iOpen_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;
            var shift = 0;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            var result = await MT4.iOpen(symbol, (ENUM_TIMEFRAMES)enumframe, shift);
            Log($"MT4.iOpen: {result}");
        }

        private async void button_Chart_iTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;
            var shift = 0;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            var result = await MT4.iTime(symbol, (ENUM_TIMEFRAMES)enumframe, shift);
            Log($"MT4.iTime: {result}");
        }

        private async void button_Chart_iVolume_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;
            var shift = 0;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            var result = await MT4.iVolume(symbol, (ENUM_TIMEFRAMES)enumframe, shift);
            Log($"MT4.iVolume: {result}");
        }

        private async void button_Chart_ChartId_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.ChartId();
            Log($"MT4.ChartId: {result}");
        }

        private async void button_Chart_ChartRedraw_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            await MT4.ChartRedraw();
            Log($"MT4.ChartRedraw: done");
        }

        private async void button_Chart_ChartApplyTemplate_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (string.IsNullOrEmpty(textBox_chart_param_text.Text))
            {
                Log($"input file name to text param");
                return;
            }
            var result = await MT4.ChartApplyTemplate(chartid, textBox_chart_param_text.Text);
            Log($"MT4.ChartApplyTemplate: {result}");
        }

        private async void button_Chart_ChartSaveTemplate_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (string.IsNullOrEmpty(textBox_chart_param_text.Text))
            {
                Log($"input file name to text param");
                return;
            }

            var result = await MT4.ChartSaveTemplate(chartid, textBox_chart_param_text.Text);
            Log($"MT4.ChartSaveTemplate: {result}");
        }

        private async void button_Chart_ChartWindowFind_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (string.IsNullOrEmpty(textBox_chart_param_text.Text))
            {
                Log($"input indicator short name to text param");
                return;
            }

            var result = await MT4.ChartWindowFind(chartid, textBox_chart_param_text.Text);
            Log($"MT4.ChartWindowFind: {result}");
        }

        private async void button_Chart_ChartTimePriceToXY_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (!long.TryParse(textBox_chart_param_subwindow_id.Text, out var subWindow))
            {
                Log($"input subwindow id first");
                return;
            }

            if (!double.TryParse(textBox_chart_param_value.Text, out var price))
            {
                Log($"input price to value first");
                return;
            }

            Mt4ChartXYTimePrice param = new Mt4ChartXYTimePrice();
            param.SubWindow = subWindow;
            param.Time = dateTimePicker___chart_param_time.Value;
            param.Price = price;

            var result = await MT4.ChartTimePriceToXY(chartid, param);
            Log($"MT4.ChartTimePriceToXY: x - {result.X} , y - {result.Y}");
        }

        private async void button_Chart_ChartXYToTimePrice_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (string.IsNullOrEmpty(textBox_chart_param_value.Text))
            {
                Log($"input x,y to value param");
                return;
            }
            // 134172330850630163  1.36636  1224,426
            var spilit = textBox_chart_param_value.Text.Split(',');

            if (spilit.Length > 1 && int.TryParse(spilit[0], out var x) && int.TryParse(spilit[1], out var y))
            {
                var result = await MT4.ChartXYToTimePrice(chartid, x, y);
                Log($"MT4.ChartXYToTimePrice: result - {result.ProcessResult} , SubWindow - {result.SubWindow} , Time - {result.Time} , Price - {result.Price}");
            }
            else
            {
                Log($"input x,y to value param");
                return;
            }



        }

        private async void button_Chart_ChartOpen_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            var result = await MT4.ChartOpen(symbol, (ENUM_TIMEFRAMES)enumframe);
            Log($"MT4.ChartOpen: {result}");
        }

        private async void button_Chart_ChartFirst_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.ChartFirst();
            Log($"MT4.ChartFirst: {result}");
        }

        private async void button_Chart_ChartNext_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;


            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                chartid = 0;
            }

            var result = await MT4.ChartNext(chartid);
            Log($"MT4.ChartNext: {result}");
        }

        private async void button_Chart_ChartClose_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ChartClose(chartid);
            Log($"MT4.ChartClose: {result}");
        }

        private async void button_Chart_ChartSymbol_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ChartSymbol(chartid);
            Log($"MT4.ChartSymbol: {result}");
        }

        private async void button_Chart_ChartPeriod_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ChartPeriod(chartid);
            Log($"MT4.ChartPeriod: {result}");
        }

        private async void button_Chart_ChartSetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (!double.TryParse(textBox_chart_param_value.Text, out var value))
            {
                Log($"input double value first");
                return;
            }

            var result = await MT4.ChartSetDouble(chartid, EnumChartPropertyDouble.CHART_SHIFT_SIZE, value);
            Log($"MT4.ChartSetDouble: {result}");
        }

        private async void button_Chart_ChartSetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (!int.TryParse(textBox_chart_param_value.Text, out var value) || (value != 0 && value != 1))
            {
                Log($"input 0 or 1 value first");
                return;
            }
            var result = await MT4.ChartSetInteger(chartid, EnumChartPropertyInteger.CHART_SHOW_GRID, value);
            Log($"MT4.ChartSetInteger: {result}");
        }

        private async void button_Chart_ChartSetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (string.IsNullOrEmpty(textBox_chart_param_value.Text))
            {
                Log($"input some text to value first");
                return;
            }
            var result = await MT4.ChartSetString(chartid, EnumChartPropertyString.CHART_COMMENT, textBox_chart_param_value.Text);
            Log($"MT4.ChartSetString: {result}");
        }

        private async void button_Chart_ChartGetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            var result = await MT4.ChartGetDouble(chartid, EnumChartPropertyDouble.CHART_SHIFT_SIZE);
            Log($"MT4.ChartGetDouble - CHART_SHIFT_SIZE: {result}");
        }

        private async void button_Chart_ChartGetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ChartGetInteger(chartid, EnumChartPropertyInteger.CHART_SHIFT);
            Log($"MT4.ChartGetInteger - CHART_SHIFT: {result}");
        }

        private async void button_Chart_ChartGetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ChartGetString(chartid, EnumChartPropertyString.CHART_COMMENT);
            Log($"MT4.ChartGetString - CHART_COMMENT: {result}");
        }

        private async void button_Chart_ChartNavigate_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            var result = await MT4.ChartNavigate(chartid, ENUM_CHART_POSITION.CHART_END);
            Log($"MT4.ChartNavigate: {result}");
        }

        private async void button_Chart_ChartIndicatorDelete_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (string.IsNullOrEmpty(textBox_chart_param_text.Text))
            {
                Log($"input indicator short name to text");
                return;
            }


            var result = await MT4.ChartIndicatorDelete(chartid, 0, textBox_chart_param_text.Text);
            Log($"MT4.ChartIndicatorDelete: {result}");
        }

        private async void button_Chart_ChartIndicatorName_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ChartIndicatorName(chartid, 0, 0);
            Log($"MT4.ChartIndicatorName: {result}");
        }

        private async void button_Chart_ChartIndicatorsTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ChartIndicatorsTotal(chartid, 0);
            Log($"MT4.ChartIndicatorsTotal: {result}");
        }

        private async void button_Chart_ChartWindowOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.ChartWindowOnDropped();
            Log($"MT4.ChartWindowOnDropped: {result}");
        }

        private async void button_Chart_ChartPriceOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.ChartPriceOnDropped();
            Log($"MT4.ChartPriceOnDropped: {result}");
        }

        private async void button_Chart_ChartTimeOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.ChartTimeOnDropped();
            Log($"MT4.ChartTimeOnDropped: {result}");
        }

        private async void button_Chart_ChartXOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.ChartXOnDropped();
            Log($"MT4.ChartXOnDropped: {result}");
        }

        private async void button_Chart_ChartYOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.ChartYOnDropped();
            Log($"MT4.ChartYOnDropped: {result}");
        }

        private async void button_Chart_ChartSetSymbolPeriod_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_chart_param_symbol.Text;
            var Period = comboBox__chart_param_Timeframe.Text;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), Period, out var enumframe))
            {
                Log("select Period first");
                return;
            }

            var result = await MT4.ChartSetSymbolPeriod(chartid, symbol, (ENUM_TIMEFRAMES)enumframe);
            Log($"MT4.ChartSetSymbolPeriod: {result}");
        }

        private async void button_Chart_ChartScreenShot_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var filename = "chart_screenshot.png";
            var result = await MT4.ChartScreenShot(chartid, filename, 800, 600);
            Log($"MT4.ChartScreenShot: {result}");
        }

        private async void button_Chart_ObjectCreate_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name first");
                return;
            }
            var type = comboBox__chart_param_object_type.Text;

            if (!Enum.TryParse(typeof(EnumObject), type, out var enumtype))
            {
                Log("select Period first");
                return;
            }

            if (!double.TryParse(textBox_chart_param_value.Text, out var price))
            {
                Log($"input price in value first");
                return;
            }

            var time = dateTimePicker___chart_param_time.Value;

            var result = await MT4.ObjectCreate(chartid, name, (EnumObject)enumtype, 0, time, price);
            Log($"MT4.ObjectCreate: {result}");
        }

        private async void button_Chart_ObjectName_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ObjectName(chartid, 0);
            Log($"MT4.ObjectName: {result}");
        }

        private async void button_Chart_ObjectDelete_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var result = await MT4.ObjectDelete(chartid, name);
            Log($"MT4.ObjectDelete - name : {result}");
        }

        private async void button_Chart_ObjectsDeleteAll_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            var result = await MT4.ObjectsDeleteAll(chartid);
            Log($"MT4.ObjectsDeleteAll: {result}");
        }

        private async void button_Chart_ObjectFind_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var result = await MT4.ObjectFind(chartid, name);
            Log($"MT4.ObjectFind: {result}");
        }

        private async void button_Chart_ObjectsTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var result = await MT4.ObjectsTotal(chartid);
            Log($"MT4.ObjectsTotal: {result}");
        }

        private async void button_Chart_ObjectType_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var result = await MT4.ObjectType(name);
            Log($"MT4.ObjectType: {result}");
        }

        private async void button_Chart_ObjectGetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var result = await MT4.ObjectGetDouble(chartid, name, EnumObjectPropertyDouble.OBJPROP_LEVELVALUE);
            Log($"MT4.ObjectGetDouble:{name} - OBJPROP_LEVELVALUE - {result}");
        }

        private async void button_Chart_ObjectGetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var result = await MT4.ObjectGetInteger(chartid, name, EnumObjectPropertyInteger.OBJPROP_COLOR);
            Log($"MT4.ObjectGetInteger: {name} - OBJPROP_COLOR - {result}");
        }

        private async void button_Chart_ObjectGetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }

            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var result = await MT4.ObjectGetString(chartid, name, EnumObjectPropertyString.OBJPROP_SYMBOL);
            Log($"MT4.ObjectGetString: {name} - OBJPROP_SYMBOL - {result}");
        }




        private async void button_Chart_ObjectGetFiboDescription_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var index = 0;
            var result = await MT4.ObjectGetFiboDescription(name, index);
            Log($"MT4.ObjectGetFiboDescription: {result}");
        }

        private async void button_Chart_ObjectGetShiftByValue_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }

            if (!double.TryParse(textBox_chart_param_value.Text, out var value))
            {
                Log($"input chart id first");
                return;
            }


            var result = await MT4.ObjectGetShiftByValue(name, value);
            Log($"MT4.ObjectGetShiftByValue: {result}");
        }

        private async void button_Chart_ObjectGetTimeByValue_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }

            if (!double.TryParse(textBox_chart_param_value.Text, out var value))
            {
                Log($"input value first");
                return;
            }
            var result = await MT4.ObjectGetTimeByValue(chartid, name, value);
            Log($"MT4.ObjectGetTimeByValue: {result}");
        }

        private async void button_Chart_ObjectGetValueByShift_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var shift = 0;
            var result = await MT4.ObjectGetValueByShift(name, shift);
            Log($"MT4.ObjectGetValueByShift: {result}");
        }

        private async void button_Chart_ObjectGetValueByTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }

            var time = dateTimePicker___chart_param_time.Value;

            var result = await MT4.ObjectGetValueByTime(chartid, name, time);
            Log($"MT4.ObjectGetValueByTime: {result}");
        }

        private async void button_Chart_ObjectDescription_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;


            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var result = await MT4.ObjectDescription(name);
            Log($"MT4.ObjectDescription: {result}");
        }

        private async void button_Chart_ObjectSetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            if (!double.TryParse(textBox_chart_param_value.Text, out var value))
            {
                Log($"input value first");
                return;
            }

            var result = await MT4.ObjectSetDouble(chartid, name, EnumObjectPropertyDouble.OBJPROP_LEVELVALUE, value);
            Log($"MT4.ObjectSetDouble: {result}");
        }

        private async void button_Chart_ObjectSetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            if (!int.TryParse(textBox_chart_param_value.Text, out var value))
            {
                Log($"input value  first");
                return;
            }
            var result = await MT4.ObjectSetInteger(chartid, name, EnumObjectPropertyInteger.OBJPROP_LEVELS, value);
            Log($"MT4.ObjectSetInteger: {result}");
        }

        private async void button_Chart_ObjectSetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var value = textBox_chart_param_value.Text;
            if (string.IsNullOrEmpty(value))
            {
                Log($"input value  first");
                return;
            }
            var result = await MT4.ObjectSetString(chartid, name, EnumObjectPropertyString.OBJPROP_TEXT, value);
            Log($"MT4.ObjectSetString: {result}");
        }

        private async void button_Chart_ObjectSet_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            if (!double.TryParse(textBox_chart_param_value.Text, out var value))
            {
                Log($"input value  first");
                return;
            }

            var result = await MT4.ObjectSet(name, 0, value);
            Log($"MT4.ObjectSet: {result}");
        }

        private async void button_Chart_ObjectSetFiboDescription_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var value = textBox_chart_param_value.Text;
            if (string.IsNullOrEmpty(value))
            {
                Log($"input value  first");
                return;
            }

            var result = await MT4.ObjectSetFiboDescription(name, 0, value);
            Log($"MT4.ObjectSetFiboDescription: {result}");
        }

        private async void button_Chart_ObjectSetText_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            var value = textBox_chart_param_value.Text;
            if (string.IsNullOrEmpty(value))
            {
                Log($"input value  first");
                return;
            }
            var result = await MT4.ObjectSetText(name, value);
            Log($"MT4.ObjectSetText: {result}");
        }

        private async void button_Chart_ObjectMove_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (!long.TryParse(textBox_chart_param_chartid.Text, out var chartid))
            {
                Log($"input chart id first");
                return;
            }
            var name = textBox_chart_param_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log($"input object name to text");
                return;
            }
            if (!double.TryParse(textBox_chart_param_value.Text, out var price))
            {
                Log($"input price to value  first");
                return;
            }

            var time = dateTimePicker___chart_param_time.Value;

            var result = await MT4.ObjectMove(chartid, name, 0, time, price);
            Log($"MT4.ObjectMove: {result}");
        }

        private async void button_Chart_TextSetFont_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;


            if (string.IsNullOrEmpty(textBox_chart_param_text.Text))
            {
                Log($"input font name  to text  first");
                return;
            }

            if (!int.TryParse(textBox_chart_param_value.Text, out var fontSize))
            {
                Log($"input font Size to value  first");
                return;
            }
            var result = await MT4.TextSetFont(textBox_chart_param_text.Text, fontSize);
            Log($"MT4.TextSetFont: {result}");
        }



        private async void button_Chart_WindowBarsPerChart_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowBarsPerChart();
            Log($"MT4.WindowBarsPerChart: {result}");
        }

        private async void button_Chart_WindowExpertName_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowExpertName();
            Log($"MT4.WindowExpertName: {result}");
        }

        private async void button_Chart_WindowFind_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (string.IsNullOrEmpty(textBox_chart_param_text.Text))
            {
                Log($"input window name  to text  first");
                return;
            }

            var result = await MT4.WindowFind(textBox_chart_param_text.Text);
            Log($"MT4.WindowFind: {result}");
        }

        private async void button_Chart_WindowFirstVisibleBar_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowFirstVisibleBar();
            Log($"MT4.WindowFirstVisibleBar: {result}");
        }

        private async void button_Chart_WindowHandle_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            if (string.IsNullOrEmpty(textBox_chart_param_symbol.Text))
            {
                Log($"input symbol  to text  first");
                return;
            }


            var timeframe = comboBox__chart_param_Timeframe.Text;
            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }


            var result = await MT4.WindowHandle(textBox_chart_param_symbol.Text, (ENUM_TIMEFRAMES)enumframe);
            Log($"MT4.WindowHandle: {result}");
        }

        private async void button_Chart_WindowIsVisible_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_chart_param_index.Text, out var index))
            {
                Log($"input index  first");
                return;
            }
            var result = await MT4.WindowIsVisible(index);
            Log($"MT4.WindowIsVisible: {result}");
        }

        private async void button_Chart_WindowOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowOnDropped();
            Log($"MT4.WindowOnDropped: {result}");
        }

        private async void button_Chart_WindowPriceMax_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowPriceMax();
            Log($"MT4.WindowPriceMax: {result}");
        }

        private async void button_Chart_WindowPriceMin_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowPriceMin();
            Log($"MT4.WindowPriceMin: {result}");
        }

        private async void button_Chart_WindowPriceOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowPriceOnDropped();
            Log($"MT4.WindowPriceOnDropped: {result}");
        }

        private async void button_Chart_WindowRedraw_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            await MT4.WindowRedraw();
            Log("MT4.WindowRedraw executed");
        }

        private async void button_Chart_WindowScreenShot_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var filename = "window_screenshot.png";
            var result = await MT4.WindowScreenShot(filename, 800, 600);
            Log($"MT4.WindowScreenShot: {result}");
        }

        private async void button_Chart_WindowTimeOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.WindowTimeOnDropped();
            Log($"MT4.WindowTimeOnDropped: {result}");
        }

        private async void button_Chart_WindowsTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowsTotal();
            Log($"MT4.WindowsTotal: {result}");
        }

        private async void button_Chart_WindowXOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.WindowXOnDropped();
            Log($"MT4.WindowXOnDropped: {result}");
        }

        private async void button_Chart_WindowYOnDropped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.WindowYOnDropped();
            Log($"MT4.WindowYOnDropped: {result}");
        }

        #endregion
    }
}
