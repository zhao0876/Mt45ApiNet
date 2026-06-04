using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 图表相关方法 - ChartCommand, Object
    /// </summary>
    public partial class MT5Client
    {
        #region Chart

        public async Task<int> Bars(string symbolName, ENUM_TIMEFRAMES timeframe)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.Bars.ToInt(), cmdParams);
        }

        public async Task<int> Bars2(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime)} };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.Bars2.ToInt(), cmdParams);
        }

        public async Task<long> ChartId()
        {
            return await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ChartId.ToInt());
        }

        public async Task ChartRedraw(long chartId = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            _ = await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartRedraw.ToInt(), cmdParams);
        }

        public async Task<bool> ChartApplyTemplate(long chartId, string filename)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Filename", filename ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartApplyTemplate.ToInt(), cmdParams);
        }

        public async Task<bool> ChartSaveTemplate(long chartId, string filename)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Filename", filename ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartSaveTemplate.ToInt(), cmdParams);
        }

        public async Task<int> ChartWindowFind(long chartId, string indicatorShortname)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "IndicatorShortname", indicatorShortname ?? string.Empty } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ChartWindowFind.ToInt(), cmdParams);
        }

        public async Task<Point> ChartTimePriceToXY(long chartId, int subWindow, DateTime time, double price)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow },
                { "Time", MtTimeConverter.ConvertToMtTime(time) }, { "Price", price } };
            var response = await SendCommand<Dictionary<string, int>>((int)MessageType5.Chart, ChartCommand.ChartTimePriceToXY.ToInt(), cmdParams);
            if (response != null
                && response.TryGetValue("X", out var x)
                && response.TryGetValue("Y", out var y))
                return new Point(x, y);
            x = 0; y = 0;
            return new Point(x, y);
        }

        public async Task<Mt5ChartXYTimePrice> ChartXYToTimePrice(long chartId, int x, int y)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "X", x }, { "Y", y } };
            var response = await SendCommand<Mt5ChartXYTimePrice>((int)MessageType5.Chart, ChartCommand.ChartXYToTimePrice.ToInt(), cmdParams);
            if (response == null)
            {
                response = new Mt5ChartXYTimePrice();
            }
            return response;
        }

        public async Task<long> ChartOpen(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period } };
            return await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ChartOpen.ToInt(), cmdParams);
        }

        public async Task<long> ChartFirst()
        {
            return await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ChartFirst.ToInt());
        }

        public async Task<long> ChartNext(long chartId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ChartNext.ToInt(), cmdParams);
        }

        public async Task<bool> ChartClose(long chartId = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartClose.ToInt(), cmdParams);
        }

        public async Task<string?> ChartSymbol(long chartId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return await SendCommand<string>((int)MessageType5.Chart, ChartCommand.ChartSymbol.ToInt(), cmdParams);
        }

        public async Task<ENUM_TIMEFRAMES> ChartPeriod(long chartId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return await SendCommand<ENUM_TIMEFRAMES>((int)MessageType5.Chart, ChartCommand.ChartPeriod.ToInt(), cmdParams);
        }

        public async Task<bool> ChartSetDouble(long chartId, ENUM_CHART_PROPERTY_DOUBLE propId, double value)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "PropId", (int)propId }, { "Value", value } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartSetDouble.ToInt(), cmdParams);
        }

        public async Task<bool> ChartSetInteger(long chartId, ENUM_CHART_PROPERTY_INTEGER propId, long value)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "PropId", (int)propId }, { "Value", value } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartSetInteger.ToInt(), cmdParams);
        }

        public async Task<bool> ChartSetString(long chartId, ENUM_CHART_PROPERTY_STRING propId, string value)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "PropId", (int)propId }, { "Value", value ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartSetString.ToInt(), cmdParams);
        }

        public async Task<double> ChartGetDouble(long chartId, ENUM_CHART_PROPERTY_DOUBLE propId, int subWindow = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "PropId", (int)propId }, { "SubWindow", subWindow } };
            return await SendCommand<double>((int)MessageType5.Chart, ChartCommand.ChartGetDouble.ToInt(), cmdParams);
        }

        public async Task<long> ChartGetInteger(long chartId, ENUM_CHART_PROPERTY_INTEGER propId, int subWindow = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "PropId", (int)propId }, { "SubWindow", subWindow } };
            return await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ChartGetInteger.ToInt(), cmdParams);
        }

        public async Task<string?> ChartGetString(long chartId, ENUM_CHART_PROPERTY_STRING propId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "PropId", (int)propId } };
            return await SendCommand<string>((int)MessageType5.Chart, ChartCommand.ChartGetString.ToInt(), cmdParams);
        }

        public async Task<bool> ChartNavigate(long chartId, ENUM_CHART_POSITION position, int shift = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Position", (int)position }, { "Shift", shift } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartNavigate.ToInt(), cmdParams);
        }

        public async Task<bool> ChartSetSymbolPeriod(long chartId, string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Symbol", symbol ?? string.Empty }, { "Period", (int)period } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartSetSymbolPeriod.ToInt(), cmdParams);
        }

        public async Task<bool> ChartScreenShot(long chartId, string filename, int width, int height, ENUM_ALIGN_MODE alignMode = ENUM_ALIGN_MODE.ALIGN_RIGHT)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Filename", filename ?? string.Empty },
                { "Width", width }, { "Height", height }, { "AlignMode", (int)alignMode } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartScreenShot.ToInt(), cmdParams);
        }

        public async Task<bool> ChartIndicatorAdd(long chartId, int subWindow, int indicatorHandle)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow }, { "IndicatorHandle", indicatorHandle } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartIndicatorAdd.ToInt(), cmdParams);
        }

        public async Task<int> ChartIndicatorGet(long chartId, int subWindow, string indicatorShortname)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow }, { "IndicatorShortname", indicatorShortname ?? string.Empty } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ChartIndicatorGet.ToInt(), cmdParams);
        }

        public async Task<bool> ChartIndicatorDelete(long chartId, int subWindow, string indicatorShortname)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow }, { "IndicatorShortname", indicatorShortname ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ChartIndicatorDelete.ToInt(), cmdParams);
        }

        public async Task<string?> ChartIndicatorName(long chartId, int subWindow, int index)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow }, { "Index", index } };
            return await SendCommand<string>((int)MessageType5.Chart, ChartCommand.ChartIndicatorName.ToInt(), cmdParams);
        }

        public async Task<int> ChartIndicatorsTotal(long chartId, int subWindow)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ChartIndicatorsTotal.ToInt(), cmdParams);
        }

        public async Task<int> ChartWindowOnDropped()
        {
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ChartWindowOnDropped.ToInt());
        }

        public async Task<double> ChartPriceOnDropped()
        {
            return await SendCommand<double>((int)MessageType5.Chart, ChartCommand.ChartPriceOnDropped.ToInt());
        }

        public async Task<DateTime> ChartTimeOnDropped()
        {
            var response = await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ChartTimeOnDropped.ToInt());
            return MtTimeConverter.ConvertToTime(response);
        }

        public async Task<int> ChartXOnDropped()
        {
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ChartXOnDropped.ToInt());
        }

        public async Task<int> ChartYOnDropped()
        {
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ChartYOnDropped.ToInt());
        }

        public async Task<int> BarsCalculated(int indicatorHandle)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorHandle", indicatorHandle } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.BarsCalculated.ToInt(), cmdParams);
        }

        #endregion

        #region Object

        public async Task<bool> ObjectCreate(long chartId, string name, ENUM_OBJECT type, int subwin, List<DateTime> times, List<double> prices)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty },
                { "Type", (int)type }, { "SubWin", subwin } };

            List<int> mttimes = new List<int>();
            foreach (var item in times)
            {
                mttimes.Add(MtTimeConverter.ConvertToMtTime(item));
            }
            var max = Math.Max(times.Count, prices.Count);

            cmdParams["Times"] = times.Take(max);
            cmdParams["Prices"] = prices.Take(max);
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ObjectCreate.ToInt(), cmdParams);
        }

        public async Task<string?> ObjectName(long chartId, int pos, int subWindow = -1, int type = -1)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Pos", pos }, { "SubWindow", subWindow }, { "Type", type } };
            return await SendCommand<string>((int)MessageType5.Chart, ChartCommand.ObjectName.ToInt(), cmdParams);
        }

        public async Task<bool> ObjectDelete(long chartId, string name)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ObjectDelete.ToInt(), cmdParams);
        }

        public async Task<int> ObjectsDeleteAll(long chartId, int subWindow = -1, int type = -1)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow }, { "Type", type } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ObjectsDeleteAll.ToInt(), cmdParams);
        }

        public async Task<int> ObjectFind(long chartId, string name)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ObjectFind.ToInt(), cmdParams);
        }

        public async Task<int> ObjectsTotal(long chartId, int subWindow = -1, int type = -1)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "SubWindow", subWindow }, { "Type", type } };
            return await SendCommand<int>((int)MessageType5.Chart, ChartCommand.ObjectsTotal.ToInt(), cmdParams);
        }

        public async Task<double> ObjectGetDouble(long chartId, string name, ENUM_OBJECT_PROPERTY_DOUBLE propId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty }, { "PropId", (int)propId } };
            return await SendCommand<double>((int)MessageType5.Chart, ChartCommand.ObjectGetDouble.ToInt(), cmdParams);
        }

        public async Task<long> ObjectGetInteger(long chartId, string name, ENUM_OBJECT_PROPERTY_INTEGER propId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty }, { "PropId", (int)propId } };
            return await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ObjectGetInteger.ToInt(), cmdParams);
        }

        public async Task<string?> ObjectGetString(long chartId, string name, ENUM_OBJECT_PROPERTY_STRING propId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty }, { "PropId", (int)propId } };
            return await SendCommand<string>((int)MessageType5.Chart, ChartCommand.ObjectGetString.ToInt(), cmdParams);
        }

        public async Task<DateTime> ObjectGetTimeByValue(long chartId, string name, double value, int lineId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty }, { "Value", value }, { "LineId", lineId } };
            var response = await SendCommand<long>((int)MessageType5.Chart, ChartCommand.ObjectGetTimeByValue.ToInt(), cmdParams);
            return MtTimeConverter.ConvertToTime(response);
        }

        public async Task<double> ObjectGetValueByTime(long chartId, string name, DateTime time, int lineId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty },
                { "Time", MtTimeConverter.ConvertToMtTime(time) }, { "LineId", lineId } };
            return await SendCommand<double>((int)MessageType5.Chart, ChartCommand.ObjectGetValueByTime.ToInt(), cmdParams);
        }

        public async Task<bool> ObjectMove(long chartId, string name, int pointIndex, DateTime time, double price)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty },
                { "PointIndex", pointIndex }, { "Time", MtTimeConverter.ConvertToMtTime(time) }, { "Price", price } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ObjectMove.ToInt(), cmdParams);
        }

        public async Task<bool> ObjectSetDouble(long chartId, string name, ENUM_OBJECT_PROPERTY_DOUBLE propId, double propValue)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty },
                { "PropId", (int)propId }, { "PropValue", propValue } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ObjectSetDouble.ToInt(), cmdParams);
        }

        public async Task<bool> ObjectSetInteger(long chartId, string name, ENUM_OBJECT_PROPERTY_INTEGER propId, long propValue)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty },
                { "PropId", (int)propId }, { "PropValue", propValue } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ObjectSetInteger.ToInt(), cmdParams);
        }

        public async Task<bool> ObjectSetString(long chartId, string name, ENUM_OBJECT_PROPERTY_STRING propId, string propValue)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId }, { "Name", name ?? string.Empty },
                { "PropId", (int)propId }, { "PropValue", propValue ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Chart, ChartCommand.ObjectSetString.ToInt(), cmdParams);
        }

        #endregion
    }
}
