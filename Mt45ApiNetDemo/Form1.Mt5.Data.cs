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
        #region Data

        private string GetBarSymbol()
        {
            var symbol = textBox_bar_param5_symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return null;
            }
            return symbol;
        }

        private ENUM_TIMEFRAMES GetBarTimeframe()
        {
            var timeframeStr = comboBox_bar_param5_timeframe.Text;
            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframeStr, out var timeframe))
            {
                timeframe = ENUM_TIMEFRAMES.PERIOD_CURRENT;
            }
            return (ENUM_TIMEFRAMES)timeframe;
        }

        private bool GetBarStartPosAndCount(out int startPos, out int count)
        {
            startPos = 0;
            count = 100;
            if (!int.TryParse(textBox_bar_param5_startpos.Text, out startPos))
            {
                Log("invalid start position");
                return false;
            }
            if (!int.TryParse(textBox_bar_param5_count.Text, out count))
            {
                Log("invalid count");
                return false;
            }
            return true;
        }

        private async void button_bar5_SeriesInfoInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var seriesInfoStr = comboBox_bar_param5_seriesinfo.Text;
            if (!Enum.TryParse(typeof(ENUM_SERIES_INFO_INTEGER), seriesInfoStr, out var seriesInfo))
            {
                Log("invalid series info type");
                return;
            }
            var result = await MT5.SeriesInfoInteger(symbol, timeframe, (ENUM_SERIES_INFO_INTEGER)seriesInfo);
            Log($"MT5.SeriesInfoInteger({seriesInfoStr}): {result}");
            if (seriesInfoStr.Contains("DATE"))
            {
                Log($"DateTime: {MtTimeConverter.ConvertToTime(result)}");
            }
        }

        private async void button_bar5_CopyRatesByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyRatesByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyRatesByStartPos: Count={result.Count}, FirstBarTime={result.RatesArray?.FirstOrDefault()?.Time:yyyy-MM-dd HH:mm:ss}");
        }

        private async void button_bar5_CopyRatesByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;

            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var result = await MT5.CopyRatesByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyRatesByStartTime: Count={result.Count}, FirstBarTime={result.RatesArray?.FirstOrDefault()?.Time:yyyy-MM-dd HH:mm:ss}");

        }


        private async void button_bar5_CopyRatesByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyRatesByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyRatesByStartEndTime: Count={result.Count}, FirstBarTime={result.RatesArray?.FirstOrDefault()?.Time:yyyy-MM-dd HH:mm:ss}");
        }

        private async void button_bar5_CopyTimeByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyTimeByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyTimeByStartPos: Count={result.Count}, FirstTime={result.TimeArray?.FirstOrDefault():yyyy-MM-dd HH:mm:ss}");
        }

        private async void button_bar5_CopyTimeByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyTimeByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyTimeByStartTime: Count={result.Count}, FirstTime={result.TimeArray?.FirstOrDefault():yyyy-MM-dd HH:mm:ss}");

        }

        private async void button_bar5_CopyTimeByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyTimeByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyTimeByStartEndTime: Count={result.Count}, FirstTime={result.TimeArray?.FirstOrDefault():yyyy-MM-dd HH:mm:ss}");
        }




        private async void button_bar5_CopyOpenByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyOpenByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyOpenByStartPos: Count={result.Count}, FirstValue={result.OpenArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyOpenByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!GetBarStartPosAndCount(out _, out var count)) return;
            var result = await MT5.CopyOpenByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyOpenByStartTime: Count={result.Count}, FirstValue={result.OpenArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyOpenByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyOpenByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyOpenByStartEndTime: Count={result.Count}, FirstValue={result.OpenArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyHighByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyHighByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyHighByStartPos: Count={result.Count}, FirstValue={result.HighArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyHighByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!GetBarStartPosAndCount(out _, out var count)) return;
            var result = await MT5.CopyHighByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyHighByStartTime: Count={result.Count}, FirstValue={result.HighArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyHighByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyHighByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyHighByStartEndTime: Count={result.Count}, FirstValue={result.HighArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyLowByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyLowByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyLowByStartPos: Count={result.Count}, FirstValue={result.LowArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyLowByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!GetBarStartPosAndCount(out _, out var count)) return;
            var result = await MT5.CopyLowByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyLowByStartTime: Count={result.Count}, FirstValue={result.LowArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyLowByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyLowByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyLowByStartEndTime: Count={result.Count}, FirstValue={result.LowArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyCloseByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyCloseByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyCloseByStartPos: Count={result.Count}, FirstValue={result.CloseArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyCloseByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!GetBarStartPosAndCount(out _, out var count)) return;
            var result = await MT5.CopyCloseByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyCloseByStartTime: Count={result.Count}, FirstValue={result.CloseArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyCloseByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyCloseByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyCloseByStartEndTime: Count={result.Count}, FirstValue={result.CloseArray?.FirstOrDefault():F4}");
        }

        private async void button_bar5_CopyTickVolumeByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyTickVolumeByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyTickVolumeByStartPos: Count={result.Count}, FirstValue={result.TickVolumeArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopyTickVolumeByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!GetBarStartPosAndCount(out _, out var count)) return;
            var result = await MT5.CopyTickVolumeByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyTickVolumeByStartTime: Count={result.Count}, FirstValue={result.TickVolumeArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopyTickVolumeByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyTickVolumeByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyTickVolumeByStartEndTime: Count={result.Count}, FirstValue={result.TickVolumeArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopyRealVolumeByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopyRealVolumeByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopyRealVolumeByStartPos: Count={result.Count}, FirstValue={result.RealVolumeArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopyRealVolumeByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!GetBarStartPosAndCount(out _, out var count)) return;
            var result = await MT5.CopyRealVolumeByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopyRealVolumeByStartTime: Count={result.Count}, FirstValue={result.RealVolumeArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopyRealVolumeByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopyRealVolumeByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopyRealVolumeByStartEndTime: Count={result.Count}, FirstValue={result.RealVolumeArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopySpreadByStartPos_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            if (!GetBarStartPosAndCount(out var startPos, out var count)) return;
            var result = await MT5.CopySpreadByStartPos(symbol, timeframe, startPos, count);
            Log($"MT5.CopySpreadByStartPos: Count={result.Count}, FirstValue={result.SpreadArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopySpreadByStartTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!GetBarStartPosAndCount(out _, out var count)) return;
            var result = await MT5.CopySpreadByStartTime(symbol, timeframe, startTime, count);
            Log($"MT5.CopySpreadByStartTime: Count={result.Count}, FirstValue={result.SpreadArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopySpreadByStartEndTime_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var timeframe = GetBarTimeframe();
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            var stopTime = dateTimePicker_bar_param5_stoptime.Value;
            var result = await MT5.CopySpreadByStartEndTime(symbol, timeframe, startTime, stopTime);
            Log($"MT5.CopySpreadByStartEndTime: Count={result.Count}, FirstValue={result.SpreadArray?.FirstOrDefault()}");
        }

        private async void button_bar5_CopyTicks_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetBarSymbol();
            if (symbol == null) return;
            var startTime = dateTimePicker_bar_param5_starttime.Value;
            if (!int.TryParse(textBox_bar_param5_count.Text, out var count))
            {
                Log("invalid count");
                return;
            }
            var result = await MT5.CopyTicks(symbol, startTime, count);
            Log($"MT5.CopyTicks: Count={result.Count}, FirstTickTime={result.TicksArray?.FirstOrDefault()?.Time:yyyy-MM-dd HH:mm:ss.fff}");
        }

        #endregion
    }
}