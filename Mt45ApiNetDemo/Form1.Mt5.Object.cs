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
        #region Object

        private async void button_chart5_ObjectCreate_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            var typeStr = comboBox_chart_param5_object_type.Text;
            if (!Enum.TryParse(typeof(ENUM_OBJECT), typeStr, out var type))
            {
                Log("select object type first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = 0;
            }

            var timestext = textBox_chart_param5_times.Text.Split(',');
            var pricestext = textBox_chart_param5_prices.Text.Split(",");


            List<DateTime> times = new List<DateTime>();
            List<double> prices = new List<double>();

            foreach (var item in timestext)
            {
                if (DateTime.TryParse(item, out var time))
                {
                    times.Add(time);
                }
            }
            foreach (var item in pricestext)
            {
                if (double.TryParse(item, out var price))
                {
                    prices.Add(price);
                }
            }

            if (times.Count == 0 || prices.Count == 0)
            {
                Log($"Time Arry and Price Arry needed");
                return;
            }


            var result = await MT5.ObjectCreate(chartid, name, (ENUM_OBJECT)type, subWindow, times, prices);
            Log($"MT5.ObjectCreate: {result}");
        }

        private async void button_chart5_ObjectName_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var pos))
            {
                pos = 0;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = -1;
            }
            var result = await MT5.ObjectName(chartid, pos, subWindow);
            Log($"MT5.ObjectName: {result}");
        }

        private async void button_chart5_ObjectDelete_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            var result = await MT5.ObjectDelete(chartid, name);
            Log($"MT5.ObjectDelete: {result}");
        }

        private async void button_chart5_ObjectsDeleteAll_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = -1;
            }
            var result = await MT5.ObjectsDeleteAll(chartid, subWindow);
            Log($"MT5.ObjectsDeleteAll: {result}");
        }

        private async void button_chart5_ObjectFind_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            var result = await MT5.ObjectFind(chartid, name);
            Log($"MT5.ObjectFind: {result}");
        }

        private async void button_chart5_ObjectsTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_subwindow.Text, out var subWindow))
            {
                subWindow = -1;
            }
            var result = await MT5.ObjectsTotal(chartid, subWindow);
            Log($"MT5.ObjectsTotal: {result}");
        }

        private async void button_chart5_ObjectGetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            var result = await MT5.ObjectGetDouble(chartid, name, ENUM_OBJECT_PROPERTY_DOUBLE.OBJPROP_PRICE);
            Log($"MT5.ObjectGetDouble: {result}");
        }

        private async void button_chart5_ObjectGetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            var result = await MT5.ObjectGetInteger(chartid, name, ENUM_OBJECT_PROPERTY_INTEGER.OBJPROP_COLOR);
            Log($"MT5.ObjectGetInteger: {result}");
        }

        private async void button_chart5_ObjectGetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            var result = await MT5.ObjectGetString(chartid, name, ENUM_OBJECT_PROPERTY_STRING.OBJPROP_NAME);
            Log($"MT5.ObjectGetString: {result}");
        }

        private async void button_chart5_ObjectGetTimeByValue_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            if (!double.TryParse(textBox_chart_param5_prices.Text, out var price))
            {
                Log("input price in value field");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var lineId))
            {
                lineId = 0;
            }
            var result = await MT5.ObjectGetTimeByValue(chartid, name, price, lineId);
            Log($"MT5.ObjectGetTimeByValue: {result}");
        }

        private async void button_chart5_ObjectGetValueByTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            if (!DateTime.TryParse(textBox_chart_param5_times.Text, out var time))
            {
                Log("input time in value field");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var lineId))
            {
                lineId = 0;
            }
            var result = await MT5.ObjectGetValueByTime(chartid, name, time, lineId);
            Log($"MT5.ObjectGetValueByTime: {result}");
        }

        private async void button_chart5_ObjectMove_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            if (!int.TryParse(textBox_chart_param5_index.Text, out var pointIndex))
            {
                Log("input point index in index field");
                return;
            }
            if (!DateTime.TryParse(textBox_chart_param5_times.Text, out var time))
            {
                Log("input time in value field");
                return;
            }
            if (!double.TryParse(textBox_chart_param5_prices.Text, out var price))
            {
                Log("input price in value field");
                return;
            }
            var result = await MT5.ObjectMove(chartid, name, pointIndex, time, price);
            Log($"MT5.ObjectMove: {result}");
        }

        private async void button_chart5_ObjectSetDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            if (!double.TryParse(textBox_chart_param5_value.Text, out var value))
            {
                Log("input value first");
                return;
            }
            var result = await MT5.ObjectSetDouble(chartid, name, ENUM_OBJECT_PROPERTY_DOUBLE.OBJPROP_PRICE, value);
            Log($"MT5.ObjectSetDouble: {result}");
        }

        private async void button_chart5_ObjectSetInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            if (!long.TryParse(textBox_chart_param5_index.Text, out var value))
            {
                Log("input value in index field");
                return;
            }
            var result = await MT5.ObjectSetInteger(chartid, name, ENUM_OBJECT_PROPERTY_INTEGER.OBJPROP_COLOR, value);
            Log($"MT5.ObjectSetInteger: {result}");
        }

        private async void button_chart5_ObjectSetString_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!long.TryParse(textBox_chart_param5_chartid.Text, out var chartid))
            {
                Log("input chart id first");
                return;
            }
            var name = textBox_chart_param5_object_name.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input object name first");
                return;
            }
            var value = textBox_chart_param5_text.Text;
            if (string.IsNullOrEmpty(value))
            {
                Log("input value in text field");
                return;
            }
            var result = await MT5.ObjectSetString(chartid, name, ENUM_OBJECT_PROPERTY_STRING.OBJPROP_NAME, value);
            Log($"MT5.ObjectSetString: {result}");
        }

        #endregion
    }
}