using Mt45ApiNet.MtApi4;
using Mt45ApiNet.MtApi4.MtProtocol.ICustomRequest;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 图表相关方法（iXXX系列K线数据, ChartXXX, ObjectXXX, WindowXXX）
    /// </summary>
    public partial class MT4Client
    {
        #region Chart Operations

        ///<summary>
        ///Returns the ID of the current chart.
        ///</summary>
        ///<returns>
        /// Value of long type.
        ///</returns>
        public async Task<long> ChartId()
        {
            return await SendCommand<long>(MessageType.Chart, ChartCommand.ChartId.ToInt());
        }

        ///<summary>
        ///This function calls a forced redrawing of a specified chart.
        ///</summary>
        public async Task ChartRedraw(long chartId = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            await SendCommand<object>(MessageType.Chart, ChartCommand.ChartRedraw.ToInt(), cmdParams);
        }

        ///<summary>
        ///Applies a specific template from a specified file to the chart.
        ///</summary>
        public async Task<bool> ChartApplyTemplate(long chartId, string filename)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "Filename", filename } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartApplyTemplate.ToInt(), cmdParams);
        }

        ///<summary>
        ///Saves current chart settings in a template with a specified name.
        ///</summary>
        public async Task<bool> ChartSaveTemplate(long chartId, string filename)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "Filename", filename } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartSaveTemplate.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the number of a subwindow where an indicator is drawn.
        ///</summary>
        public async Task<int> ChartWindowFind(long chartId, string indicatorShortname)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "IndicatorShortname", indicatorShortname } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ChartWindowFind.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the number of a subwindow where an indicator is drawn.
        ///</summary>
        public async Task<Point> ChartTimePriceToXY(long chartId, Mt4ChartXYTimePrice param)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "SubWindow", param.SubWindow },
                { "Time", param.MtTime },
                { "Price", param.Price } };
            var response =await SendCommand<Dictionary<string, int>>(MessageType.Chart, ChartCommand.ChartTimePriceToXY.ToInt(), cmdParams);
            if (response != null 
                && response.TryGetValue("X", out var x)
                && response.TryGetValue("Y", out var y))
                return new Point(x, y);
            x = 0; y = 0;
            return new Point(x, y);
        }

        ///<summary>
        ///The function returns the number of a subwindow where an indicator is drawn.
        ///</summary>
        public async Task<Mt4ChartXYTimePrice> ChartXYToTimePrice(long chartId, int x, int y)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "X", x },
                { "Y", y } };
            var response =await SendCommand<Mt4ChartXYTimePrice>(MessageType.Chart, ChartCommand.ChartXYToTimePrice.ToInt(), cmdParams);

            if (response==null)
            {
                response = new Mt4ChartXYTimePrice();
            }

            return response;
        }

        ///<summary>
        ///Opens a new chart with the specified symbol and period.
        ///</summary>
        public async Task<long> ChartOpen(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Period", period } };
            return await SendCommand<long>(MessageType.Chart, ChartCommand.ChartOpen.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the ID of the first chart of the client terminal.
        ///</summary>
        public async Task<long> ChartFirst()
        {
            return await SendCommand<long>(MessageType.Chart, ChartCommand.ChartFirst.ToInt());
        }

        ///<summary>
        ///Returns the chart ID of the chart next to the specified one.
        ///</summary>
        public async Task<long> ChartNext(long chartId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return await SendCommand<long>(MessageType.Chart, ChartCommand.ChartNext.ToInt(), cmdParams);
        }

        ///<summary>
        ///Closes the specified chart.
        ///</summary>
        public async Task<bool> ChartClose(long chartId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartClose.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the symbol name for the specified chart.
        ///</summary>
        public async Task<string?> ChartSymbol(long chartId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return await SendCommand<string>(MessageType.Chart, ChartCommand.ChartSymbol.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the timeframe period of specified chart.
        ///</summary>
        public async Task<ENUM_TIMEFRAMES> ChartPeriod(long chartId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId } };
            return (ENUM_TIMEFRAMES)await SendCommand<int>(MessageType.Chart, ChartCommand.ChartPeriod.ToInt(), cmdParams);
        }

        ///<summary>
        ///Sets a value for a corresponding property of the specified chart. Chart property should be of a double type.
        ///</summary>
        public async Task<bool> ChartSetDouble(long chartId, EnumChartPropertyDouble propId, double value)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "PropId", (int)propId },
                { "Value", value } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartSetDouble.ToInt(), cmdParams);
        }

        ///<summary>
        ///Sets a value for a corresponding property of the specified chart. Chart property must be datetime, int, color, bool or char.
        ///</summary>
        public async Task<bool> ChartSetInteger(long chartId, EnumChartPropertyInteger propId, long value)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "PropId", (int)propId },
                { "Value", value } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartSetInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///Sets a value for a corresponding property of the specified chart. Chart property must be of the string type.
        ///</summary>
        public async Task<bool> ChartSetString(long chartId, EnumChartPropertyString propId, string value)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "PropId", (int)propId },
                { "Value", value } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartSetString.ToInt(), cmdParams);
        }

        ///<summary>
        ///Sets a value for a corresponding property of the specified chart. Chart property must be of the string type.
        ///</summary>
        public async Task<double> ChartGetDouble(long chartId, EnumChartPropertyDouble propId, int subWindow = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "PropId", (int)propId },
                { "SubWindow", subWindow } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.ChartGetDouble.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the value of a corresponding property of the specified chart. Chart property must be of datetime, int or bool type.
        ///</summary>
        public async Task<long> ChartGetInteger(long chartId, EnumChartPropertyInteger propId, int subWindow = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "PropId", (int)propId },
                { "SubWindow", subWindow } };
            return await SendCommand<long>(MessageType.Chart, ChartCommand.ChartGetInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the value of a corresponding property of the specified chart. Chart property must be of string type.
        ///</summary>
        public async Task<string?> ChartGetString(long chartId, EnumChartPropertyString propId)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "PropId", (int)propId } };
            return await SendCommand<string>(MessageType.Chart, ChartCommand.ChartGetString.ToInt(), cmdParams);
        }

        ///<summary>
        ///Performs shift of the specified chart by the specified number of bars relative to the specified position in the chart.
        ///</summary>
        public async Task<bool> ChartNavigate(long chartId, ENUM_CHART_POSITION position, int shift = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "Position",  position.ToInt() },
                { "Shift", shift } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartNavigate.ToInt(), cmdParams);
        }

        ///<summary>
        ///Performs shift of the specified chart by the specified number of bars relative to the specified position in the chart.
        ///</summary>
        public async Task<bool> ChartIndicatorDelete(long chartId, int subWindow, string indicatorShortname)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "SubWindow", subWindow },
                { "IndicatorShortname", indicatorShortname } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartIndicatorDelete.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the short name of the indicator by the number in the indicators list on the specified chart window.
        ///</summary>
        public async Task<string?> ChartIndicatorName(long chartId, int subWindow, int index)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "SubWindow", subWindow },
                { "Index", index } };
            return await SendCommand<string>(MessageType.Chart, ChartCommand.ChartIndicatorName.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the number of all indicators applied to the specified chart window.
        ///</summary>
        public async Task<int> ChartIndicatorsTotal(long chartId, int subWindow)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "SubWindow", subWindow } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ChartIndicatorsTotal.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the number (index) of the chart subwindow the Expert Advisor or script has been dropped to. 0 means the main chart window.
        ///</summary>
        public async Task<int> ChartWindowOnDropped()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ChartWindowOnDropped.ToInt());
        }

        ///<summary>
        ///Returns the price coordinate corresponding to the chart point the Expert Advisor or script has been dropped to.
        ///</summary>
        public async Task<double> ChartPriceOnDropped()
        {
            return await SendCommand<double>(MessageType.Chart, ChartCommand.ChartPriceOnDropped.ToInt());
        }

        ///<summary>
        ///Returns the time coordinate corresponding to the chart point the Expert Advisor or script has been dropped to.
        ///</summary>
        public async Task<DateTime> ChartTimeOnDropped()
        {
            var res = await SendCommand<int>(MessageType.Chart, ChartCommand.ChartTimeOnDropped.ToInt());
            return MtTimeConverter.ConvertToTime(res);
        }

        ///<summary>
        ///Returns the X coordinate of the chart point the Expert Advisor or script has been dropped to.
        ///</summary>
        public async Task<int> ChartXOnDropped()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ChartXOnDropped.ToInt());
        }

        ///<summary>
        ///Returns the Y coordinateof the chart point the Expert Advisor or script has been dropped to.
        ///</summary>
        public async Task<int> ChartYOnDropped()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ChartYOnDropped.ToInt());
        }

        ///<summary>
        ///Changes the symbol and period of the specified chart. The function is asynchronous, i.e. it sends the command and does not wait for its execution completion.
        ///</summary>
        [Obsolete("ChartSetSymbolPeriod make EA reload , so  socket connect will be lost.")]
        public async Task<bool> ChartSetSymbolPeriod(long chartId, string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "Symbol", symbol },
                { "Period", period } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartSetSymbolPeriod.ToInt(), cmdParams);
        }

        ///<summary>
        ///Saves current chart screen shot as a GIF, PNG or BMP file depending on specified extension.
        ///</summary>
        public async Task<bool> ChartScreenShot(long chartId, string filename, int width, int height, EnumAlignMode alignMode = EnumAlignMode.ALIGN_RIGHT)
        {
            Dictionary<string, object> cmdParams = new() { { "ChartId", chartId },
                { "Filename", filename },
                { "Width", width },
                { "Height", height },
                { "AlignMode", (int)alignMode } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ChartScreenShot.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the amount of bars visible on the chart.
        ///</summary>
        public async Task<int> WindowBarsPerChart()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowBarsPerChart.ToInt());
        }

        ///<summary>
        ///Returns the name of the executed Expert Advisor, script, custom indicator, or library.
        ///</summary>
        public async Task<string?> WindowExpertName()
        {
            return await SendCommand<string>(MessageType.Chart, ChartCommand.WindowExpertName.ToInt());
        }

        ///<summary>
        ///Returns the window index containing this specified indicator.
        ///</summary>
        public async Task<int> WindowFind(string name)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowFind.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns index of the first visible bar in the current chart window.
        ///</summary>
        public async Task<int> WindowFirstVisibleBar()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowFirstVisibleBar.ToInt());
        }

        ///<summary>
        ///Returns the system handle of the chart window.
        ///</summary>
        public async Task<int> WindowHandle(string symbol, ENUM_TIMEFRAMES timeframe)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowHandle.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the visibility flag of the chart subwindow.
        ///</summary>
        public async Task<bool> WindowIsVisible(int index)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.WindowIsVisible.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the window index where Expert Advisor, custom indicator or script was dropped.
        ///</summary>
        public async Task<int> WindowOnDropped()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowOnDropped.ToInt());
        }

        ///<summary>
        ///Returns the maximal value of the vertical scale of the specified subwindow of the current chart.
        ///</summary>
        public async Task<double> WindowPriceMax(int index = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.WindowPriceMax.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the minimal value of the vertical scale of the specified subwindow of the current chart.
        ///</summary>
        public async Task<double> WindowPriceMin(int index = 0)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.WindowPriceMin.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the price of the chart point where Expert Advisor or script was dropped.
        ///</summary>
        public async Task<double> WindowPriceOnDropped()
        {
            return await SendCommand<double>(MessageType.Chart, ChartCommand.WindowPriceOnDropped.ToInt());
        }

        ///<summary>
        ///Redraws the current chart forcedly.
        ///</summary>
        public async Task WindowRedraw()
        {
            await SendCommand<object>(MessageType.Chart, ChartCommand.WindowRedraw.ToInt());
        }

        ///<summary>
        ///Saves current chart screen shot as a GIF file.
        ///</summary>
        public async Task<bool> WindowScreenShot(string filename, int sizeX, int sizeY, int startBar = -1, int chartScale = -1, int chartMode = -1)
        {
            Dictionary<string, object> cmdParams = new() { { "Filename", filename },
                { "SizeX", sizeX },
                { "SizeY", sizeY },
                { "StartBar", startBar },
                { "ChartScale", chartScale },
                { "ChartMode", chartMode } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.WindowScreenShot.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the time of the chart point where Expert Advisor or script was dropped.
        ///</summary>
        public async Task<DateTime> WindowTimeOnDropped()
        {
            var res = await SendCommand<int>(MessageType.Chart, ChartCommand.WindowTimeOnDropped.ToInt());
            return MtTimeConverter.ConvertToTime(res);
        }

        ///<summary>
        ///Returns total number of indicator windows on the chart.
        ///</summary>
        public async Task<int> WindowsTotal()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowsTotal.ToInt());
        }

        ///<summary>
        ///Returns the value at X axis in pixels for the chart window client area point at which the Expert Advisor or script was dropped.
        ///</summary>
        public async Task<int> WindowXOnDropped()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowXOnDropped.ToInt());
        }

        ///<summary>
        ///Returns the value at Y axis in pixels for the chart window client area point at which the Expert Advisor or script was dropped.
        ///</summary>
        public async Task<int> WindowYOnDropped()
        {
            return await SendCommand<int>(MessageType.Chart, ChartCommand.WindowYOnDropped.ToInt());
        }

        #endregion

        #region Object Functions

        ///<summary>
        ///The function creates an object with the specified name, type, and the initial coordinates in the specified chart subwindow of the specified chart.
        ///</summary>
        public async Task<bool> ObjectCreate(long chartId, string objectName, EnumObject objectType, int subWindow,
            DateTime? time1, double price1, DateTime? time2 = null, double? price2 = null, DateTime? time3 = null, double? price3 = null)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "ObjectType", (int)objectType },
                { "SubWindow", subWindow },
                { "Time1", MtTimeConverter.ConvertToMtTime(time1) },
                { "Price1", price1 },
                { "Time2", time2 != null ? MtTimeConverter.ConvertToMtTime(time2.Value) : 0 },
                { "Price2", price2 != null ? price2.Value : 0.0 },
                { "Time3", time3 != null ? MtTimeConverter.ConvertToMtTime(time3.Value) : 0 },
                { "Price3", price3 != null ? price3.Value : 0.0 }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectCreate.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the name of the corresponding object by its index in the objects list.
        ///</summary>
        public async Task<string?> ObjectName(long chartId, int objectIndex, int subWindow = EMPTY, int objectType = EMPTY)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectIndex", objectIndex },
                { "SubWindow", subWindow },
                { "ObjectType", objectType }
            };
            return await SendCommand<string>(MessageType.Chart, ChartCommand.ObjectName.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function removes the object with the specified name at the specified chart.
        ///</summary>
        public async Task<bool> ObjectDelete(long chartId, string objectName)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectDelete.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function removes the object with the specified name at the specified chart.
        ///</summary>
        public async Task<int> ObjectsDeleteAll(long chartId, int subWindow = EMPTY, int objectType = EMPTY)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "SubWindow", subWindow },
                { "ObjectType", objectType }
            };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ObjectsDeleteAll.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function searches for an object having the specified name.
        ///</summary>
        public async Task<int> ObjectFind(long chartId, string objectName)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName }
            };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ObjectFind.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the time value for the specified price value of the specified object.
        ///</summary>
        public async Task<DateTime> ObjectGetTimeByValue(long chartId, string objectName, double value, int lineId = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "Value", value },
                { "LineId", lineId }
            };
            var res = await SendCommand<int>(MessageType.Chart, ChartCommand.ObjectGetTimeByValue.ToInt(), cmdParams);
            return MtTimeConverter.ConvertToTime(res);
        }

        ///<summary>
        ///The function returns the price value for the specified time value of the specified object.
        ///</summary>
        public async Task<double> ObjectGetValueByTime(long chartId, string objectName, DateTime? time, int lineId = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "Time", MtTimeConverter.ConvertToMtTime(time) },
                { "LineId", lineId }
            };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.ObjectGetValueByTime.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function changes coordinates of the specified anchor point of the object at the specified chart
        ///</summary>
        public async Task<bool> ObjectMove(long chartId, string objectName, int pointIndex, DateTime? time, double price)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PointIndex", pointIndex },
                { "Time", MtTimeConverter.ConvertToMtTime(time) },
                { "Price", price }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectMove.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function changes coordinates of the specified anchor point of the object at the specified chart.
        ///</summary>
        public async Task<int> ObjectsTotal(long chartId, int subWindow = EMPTY, int type = EMPTY)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "SubWindow", subWindow },
                { "Type", type }
            };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ObjectsTotal.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the value of the corresponding object property.
        ///</summary>
        public async Task<double> ObjectGetDouble(long chartId, string objectName, EnumObjectPropertyDouble propId, int propModifier = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropModifier", propModifier }
            };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.ObjectGetDouble.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the value of the corresponding object property.
        ///</summary>
        public async Task<long> ObjectGetInteger(long chartId, string objectName, EnumObjectPropertyInteger propId, int propModifier = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropModifier", propModifier }
            };
            return await SendCommand<long>(MessageType.Chart, ChartCommand.ObjectGetInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the value of the corresponding object property.
        ///</summary>
        public async Task<string?> ObjectGetString(long chartId, string objectName, EnumObjectPropertyString propId, int propModifier = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropModifier", propModifier }
            };
            return await SendCommand<string>(MessageType.Chart, ChartCommand.ObjectGetString.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets the value of the corresponding object property.
        ///</summary>
        public async Task<bool> ObjectSetDouble(long chartId, string objectName, EnumObjectPropertyDouble propId, double propValue)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropValue", propValue }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetDouble.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets the value of the corresponding object property.
        ///</summary>
        public async Task<bool> ObjectSetDouble(long chartId, string objectName, EnumObjectPropertyDouble propId, int propModifier, double propValue)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropModifier", propModifier },
                { "PropValue", propValue }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetDouble.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets the value of the corresponding object property.
        ///</summary>
        public async Task<bool> ObjectSetInteger(long chartId, string objectName, EnumObjectPropertyInteger propId, long propValue)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropValue", propValue }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets the value of the corresponding object property.
        ///</summary>
        public async Task<bool> ObjectSetInteger(long chartId, string objectName, EnumObjectPropertyInteger propId, int propModifier, long propValue)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropModifier", propModifier },
                { "PropValue", propValue }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets the value of the corresponding object property.
        ///</summary>
        public async Task<bool> ObjectSetString(long chartId, string objectName, EnumObjectPropertyString propId, string propValue)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropValue", propValue }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetString.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets the value of the corresponding object property.
        ///</summary>
        public async Task<bool> ObjectSetString(long chartId, string objectName, EnumObjectPropertyString propId, int propModifier, string propValue)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ChartId", chartId },
                { "ObjectName", objectName },
                { "PropId", (int)propId },
                { "PropModifier", propModifier },
                { "PropValue", propValue }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetString.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets font for displaying the text using drawing methods and returns the result of that operation.
        ///</summary>
        public async Task<bool> TextSetFont(string name, int size, FlagFontStyle flags = 0, int orientation = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Name", name },
                { "Size", size },
                { "Flags", flags },
                { "Orientation", orientation }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.TextSetFont.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the object description.
        ///</summary>
        public async Task<string?> ObjectDescription(string objectName)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName }
            };
            return await SendCommand<string>(MessageType.Chart, ChartCommand.ObjectDescription.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the level description of a Fibonacci object.
        ///</summary>
        public async Task<string?> ObjectGetFiboDescription(string objectName, int index)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName },
                { "Index", index }
            };
            return await SendCommand<string>(MessageType.Chart, ChartCommand.ObjectGetFiboDescription.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function calculates and returns bar index for the given price.
        ///</summary>
        public async Task<int> ObjectGetShiftByValue(string objectName, double value)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName },
                { "Value", value }
            };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.ObjectGetShiftByValue.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function calculates and returns the price value for the specified bar.
        ///</summary>
        public async Task<double> ObjectGetValueByShift(string objectName, int shift)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName },
                { "Shift", shift }
            };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.ObjectGetValueByShift.ToInt(), cmdParams);
        }

        ///<summary>
        ///Changes the value of the specified object property.
        ///</summary>
        public async Task<bool> ObjectSet(string objectName, int index, double value)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName },
                { "Index", index },
                { "Value", value }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSet.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function sets a new description to a level of a Fibonacci object.
        ///</summary>
        public async Task<bool> ObjectSetFiboDescription(string objectName, int index, string text)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName },
                { "Index", index },
                { "Text", text }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetFiboDescription.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function changes the object description.
        ///</summary>
        public async Task<bool> ObjectSetText(string objectName, string text, int fontSize = 0, string? fontName = null, Color? textColor = null)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName },
                { "Text", text },
                { "FontSize", fontSize },
                { "FontName", fontName ?? string.Empty },
                { "TextColor", Mt4ApiColorConverter.ConvertToMtColor(textColor) }
            };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.ObjectSetText.ToInt(), cmdParams);
        }

        ///<summary>
        ///The function returns the object type value.
        ///</summary>
        public async Task<EnumObject> ObjectType(string objectName)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "ObjectName", objectName },
            };
            return (EnumObject)await SendCommand<int>(MessageType.Chart, ChartCommand.ObjectType.ToInt(), cmdParams);
        }

        #endregion

        #region Timeseries access
        public async Task<int> iBars(string symbol, ENUM_TIMEFRAMES timeframe)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.iBars.ToInt(), cmdParams);
        }

        public async Task<int> iBarShift(string symbol, ENUM_TIMEFRAMES timeframe, DateTime time, bool exact)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Time", MtTimeConverter.ConvertToMtTime(time) },
                { "Exact", exact } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.iBarShift.ToInt(), cmdParams);
        }

        public async Task<double> iClose(string symbol, ENUM_TIMEFRAMES timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.iClose.ToInt(), cmdParams);
        }

        public async Task<double> iHigh(string symbol, ENUM_TIMEFRAMES timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.iHigh.ToInt(), cmdParams);
        }

        public async Task<int> iHighest(string symbol, ENUM_TIMEFRAMES timeframe, SeriesIdentifier type, int count, int start)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Type", (int)type },
                { "Count", count },
                { "StartValue", start } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.iHighest.ToInt(), cmdParams);
        }

        public async Task<double> iLow(string symbol, ENUM_TIMEFRAMES timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.iLow.ToInt(), cmdParams);
        }

        public async Task<int> iLowest(string symbol, ENUM_TIMEFRAMES timeframe, SeriesIdentifier type, int count, int start)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Type", type },
                { "Count", count },
                { "Start", start } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.iLowest.ToInt(), cmdParams);
        }

        public async Task<double> iOpen(string symbol, ENUM_TIMEFRAMES timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.iOpen.ToInt(), cmdParams);
        }

        public async Task<DateTime> iTime(string symbol, ENUM_TIMEFRAMES timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Shift", shift } };
            var commandResponse = await SendCommand<int>(MessageType.Chart, ChartCommand.iTime.ToInt(), cmdParams);
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<double> iVolume(string symbol, ENUM_TIMEFRAMES timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Chart, ChartCommand.iVolume.ToInt(), cmdParams);
        }

        public async Task<List<Mt4MqlRates>?> CopyRates(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "SymbolName", symbolName },
                { "Timeframe", (int)timeframe }, { "StartPos", startPos }, { "Count", count },
                { "CopyRatesType", 1 } };
            return await SendCommand<List<Mt4MqlRates>>(MessageType.Custom, CustomCommand.CopyRates.ToInt(), cmdParams);
        }

        public async Task<List<Mt4MqlRates>?> CopyRates(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "SymbolName", symbolName },
                { "Timeframe", (int)timeframe }, { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },{ "Count", count },
                { "CopyRatesType", 2 } };
            return await SendCommand<List<Mt4MqlRates>>(MessageType.Custom, CustomCommand.CopyRates.ToInt(), cmdParams);
        }

        public async Task<List<Mt4MqlRates>?> CopyRates(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "SymbolName", symbolName },
                { "Timeframe", (int)timeframe }, { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) },
                { "CopyRatesType", 3 } };
            return await SendCommand<List<Mt4MqlRates>>(MessageType.Custom, CustomCommand.CopyRates.ToInt(), cmdParams);
        }

        #endregion

        #region Common Function (Chart related)

        public async Task Alert(string msg)
        {
            Dictionary<string, object> cmdParams = new() { { "Msg", msg } };
            await SendCommand<object>(MessageType.Chart, ChartCommand.Alert.ToInt(), cmdParams);
        }

        public async Task Comment(string msg)
        {
            Dictionary<string, object> cmdParams = new() { { "Msg", msg } };
            await SendCommand<object>(MessageType.Chart, ChartCommand.Comment.ToInt(), cmdParams);
        }

        public async Task<int> MessageBox(string text, string caption, int flag)
        {
            Dictionary<string, object> cmdParams = new() { { "Text", text },
                { "Caption", caption }, { "Flag", flag } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.MessageBoxA.ToInt(), cmdParams);
        }

        public async Task<int> MessageBox(string text, string caption)
        {
            return await MessageBox(text, caption, EMPTY);
        }

        public async Task<int> MessageBox(string text)
        {
            Dictionary<string, object> cmdParams = new() { { "Text", text } };
            return await SendCommand<int>(MessageType.Chart, ChartCommand.MessageBox.ToInt(), cmdParams);
        }

        public async Task<bool> PlaySound(string filename)
        {
            Dictionary<string, object> cmdParams = new() { { "Filename", filename } };
            return await SendCommand<bool>(MessageType.Chart, ChartCommand.PlaySound.ToInt(), cmdParams);
        }

        #endregion
    }
}
