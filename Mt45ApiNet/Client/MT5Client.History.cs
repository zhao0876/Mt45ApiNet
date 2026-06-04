using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 历史数据相关方法 - HistoryCommand, DataCommand
    /// </summary>
    public partial class MT5Client
    {
        #region 历史数据

        public async Task<bool> HistorySelect(DateTime fromDate, DateTime toDate)
        {
            Dictionary<string, object> cmdParams = new() { { "FromDate", MtTimeConverter.ConvertToMtTime(fromDate) },
                { "ToDate", MtTimeConverter.ConvertToMtTime(toDate) } };
            return await SendCommand<bool>((int)MessageType5.History, HistoryCommand.HistorySelect.ToInt(), cmdParams);
        }

        public async Task<bool> HistorySelectByPosition(long positionId)
        {
            Dictionary<string, object> cmdParams = new() { { "PositionId", positionId } };
            return await SendCommand<bool>((int)MessageType5.History, HistoryCommand.HistorySelectByPosition.ToInt(), cmdParams);
        }

        public async Task<int> HistoryOrdersTotal()
        {
            return await SendCommand<int>((int)MessageType5.History, HistoryCommand.HistoryOrdersTotal.ToInt());
        }

        public async Task<int> HistoryDealsTotal()
        {
            return await SendCommand<int>((int)MessageType5.History, HistoryCommand.HistoryDealsTotal.ToInt());
        }

        public async Task<ulong> HistoryOrderGetTicket(int index)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<ulong>((int)MessageType5.History, HistoryCommand.HistoryOrderGetTicket.ToInt(), cmdParams);
        }

        public async Task<ulong> HistoryDealGetTicket(int index)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<ulong>((int)MessageType5.History, HistoryCommand.HistoryDealGetTicket.ToInt(), cmdParams);
        }

        public async Task<bool> HistoryOrderSelect(ulong ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket } };
            return await SendCommand<bool>((int)MessageType5.History, HistoryCommand.HistoryOrderSelect.ToInt(), cmdParams);
        }

        public async Task<double> HistoryOrderGetDouble(ulong ticket, ENUM_ORDER_PROPERTY_DOUBLE propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "PropertyId", (int)propertyId } };
            return await SendCommand<double>((int)MessageType5.History, HistoryCommand.HistoryOrderGetDouble.ToInt(), cmdParams);
        }

        public async Task<long> HistoryOrderGetInteger(ulong ticket, ENUM_ORDER_PROPERTY_INTEGER propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "PropertyId", (int)propertyId } };
            return await SendCommand<long>((int)MessageType5.History, HistoryCommand.HistoryOrderGetInteger.ToInt(), cmdParams);
        }

        public async Task<string?> HistoryOrderGetString(ulong ticket, ENUM_ORDER_PROPERTY_STRING propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "PropertyId", (int)propertyId } };
            return await SendCommand<string>((int)MessageType5.History, HistoryCommand.HistoryOrderGetString.ToInt(), cmdParams);
        }

        public async Task<bool> HistoryDealSelect(ulong ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket } };
            return await SendCommand<bool>((int)MessageType5.History, HistoryCommand.HistoryDealSelect.ToInt(), cmdParams);
        }

        public async Task<double> HistoryDealGetDouble(ulong ticket, ENUM_DEAL_PROPERTY_DOUBLE propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "PropertyId", (int)propertyId } };
            return await SendCommand<double>((int)MessageType5.History, HistoryCommand.HistoryDealGetDouble.ToInt(), cmdParams);
        }

        public async Task<long> HistoryDealGetInteger(ulong ticket, ENUM_DEAL_PROPERTY_INTEGER propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "PropertyId", (int)propertyId } };
            return await SendCommand<long>((int)MessageType5.History, HistoryCommand.HistoryDealGetInteger.ToInt(), cmdParams);
        }

        public async Task<string?> HistoryDealGetString(ulong ticket, ENUM_DEAL_PROPERTY_STRING propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "PropertyId", (int)propertyId } };
            return await SendCommand<string>((int)MessageType5.History, HistoryCommand.HistoryDealGetString.ToInt(), cmdParams);
        }

        public async Task<(int Count, Mt5MqlRates[]? RatesArray)> CopyRatesByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<Mt5MqlRates>>((int)MessageType5.Data, DataCommand.CopyRatesByStartPos.ToInt(), cmdParams);
            var ratesArray = response?.ToArray() ?? [];
            return (response?.Count ?? 0, ratesArray);
        }

        public async Task<(int Count, Mt5MqlRates[]? RatesArray)> CopyRatesByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<Mt5MqlRates>>((int)MessageType5.Data, DataCommand.CopyRatesByStartTime.ToInt(), cmdParams);
            var ratesArray = response?.ToArray() ?? [];
            return (response?.Count ?? 0, ratesArray);
        }

        public async Task<(int Count, Mt5MqlRates[]? RatesArray)> CopyRatesByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<Mt5MqlRates>>((int)MessageType5.Data, DataCommand.CopyRatesByStartEndTime.ToInt(), cmdParams);
            var ratesArray = response?.ToArray() ?? [];
            return (response?.Count ?? 0, ratesArray);
        }

        public async Task<(int Count, double[] CloseArray)> CopyCloseByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyCloseByStartPos.ToInt(), cmdParams);
            var closeArray = response != null ? response.ToArray() : [];
            return (closeArray?.Length ?? 0, closeArray);
        }

        public async Task<(int Count, double[] CloseArray)> CopyCloseByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyCloseByStartTime.ToInt(), cmdParams);
            var closeArray = response != null ? response.ToArray() : [];
            return (closeArray?.Length ?? 0, closeArray);
        }

        public async Task<(int Count, double[] CloseArray)> CopyCloseByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyCloseByStartEndTime.ToInt(), cmdParams);
            var closeArray = response != null ? response.ToArray() : [];
            return (closeArray?.Length ?? 0, closeArray);
        }

        public async Task<long> SeriesInfoInteger(string symbolName, ENUM_TIMEFRAMES timeframe, ENUM_SERIES_INFO_INTEGER propId)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty },
                { "Timeframe", (int)timeframe }, { "PropId", (int)propId } };
            return await SendCommand<long>((int)MessageType5.Data, DataCommand.SeriesInfoInteger.ToInt(), cmdParams);
        }

        public async Task<(int Count, DateTime[]? TimeArray)> CopyTimeByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyTimeByStartPos.ToInt(), cmdParams);
            var timeArray = response?.Select(t => MtTimeConverter.ConvertToTime(t)).ToArray();
            return (response?.Count ?? 0, timeArray);
        }

        public async Task<(int Count, DateTime[]? TimeArray)> CopyTimeByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyTimeByStartTime.ToInt(), cmdParams);
            var timeArray = response?.Select(t => MtTimeConverter.ConvertToTime(t)).ToArray();
            return (response?.Count ?? 0, timeArray);
        }

        public async Task<(int Count, DateTime[]? TimeArray)> CopyTimeByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyTimeByStartEndTime.ToInt(), cmdParams);
            var timeArray = response?.Select(t => MtTimeConverter.ConvertToTime(t)).ToArray();
            return (response?.Count ?? 0, timeArray);
        }

        public async Task<(int Count, double[] OpenArray)> CopyOpenByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyOpenByStartPos.ToInt(), cmdParams);
            var openArray = response != null ? response.ToArray() : [];
            return (openArray?.Length ?? 0, openArray);
        }

        public async Task<(int Count, double[] OpenArray)> CopyOpenByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyOpenByStartTime.ToInt(), cmdParams);
            var openArray = response != null ? response.ToArray() : [];
            return (openArray?.Length ?? 0, openArray);
        }

        public async Task<(int Count, double[] OpenArray)> CopyOpenByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyOpenByStartEndTime.ToInt(), cmdParams);
            var openArray = response != null ? response.ToArray() : [];
            return (openArray?.Length ?? 0, openArray);
        }

        public async Task<(int Count, double[] HighArray)> CopyHighByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyHighByStartPos.ToInt(), cmdParams);
            var highArray = response != null ? response.ToArray() : [];
            return (highArray?.Length ?? 0, highArray);
        }

        public async Task<(int Count, double[] HighArray)> CopyHighByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyHighByStartTime.ToInt(), cmdParams);
            var highArray = response != null ? response.ToArray() : [];
            return (highArray?.Length ?? 0, highArray);
        }

        public async Task<(int Count, double[] HighArray)> CopyHighByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyHighByStartEndTime.ToInt(), cmdParams);
            var highArray = response != null ? response.ToArray() : [];
            return (highArray?.Length ?? 0, highArray);
        }

        public async Task<(int Count, double[] LowArray)> CopyLowByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyLowByStartPos.ToInt(), cmdParams);
            var lowArray = response != null ? response.ToArray() : [];
            return (lowArray?.Length ?? 0, lowArray);
        }

        public async Task<(int Count, double[] LowArray)> CopyLowByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyLowByStartTime.ToInt(), cmdParams);
            var lowArray = response != null ? response.ToArray() : [];
            return (lowArray?.Length ?? 0, lowArray);
        }

        public async Task<(int Count, double[] LowArray)> CopyLowByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<double>>((int)MessageType5.Data, DataCommand.CopyLowByStartEndTime.ToInt(), cmdParams);
            var lowArray = response != null ? response.ToArray() : [];
            return (lowArray?.Length ?? 0, lowArray);
        }

        public async Task<(int Count, long[] TickVolumeArray)> CopyTickVolumeByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyTickVolumeByStartPos.ToInt(), cmdParams);
            var tickVolumeArray = response != null ? response.ToArray() : [];
            return (tickVolumeArray?.Length ?? 0, tickVolumeArray);
        }

        public async Task<(int Count, long[] TickVolumeArray)> CopyTickVolumeByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyTickVolumeByStartTime.ToInt(), cmdParams);
            var tickVolumeArray = response != null ? response.ToArray() : [];
            return (tickVolumeArray?.Length ?? 0, tickVolumeArray);
        }

        public async Task<(int Count, long[] TickVolumeArray)> CopyTickVolumeByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyTickVolumeByStartEndTime.ToInt(), cmdParams);
            var tickVolumeArray = response != null ? response.ToArray() : [];
            return (tickVolumeArray?.Length ?? 0, tickVolumeArray);
        }

        public async Task<(int Count, long[] RealVolumeArray)> CopyRealVolumeByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyRealVolumeByStartPos.ToInt(), cmdParams);
            var realVolumeArray = response != null ? response.ToArray() : [];
            return (realVolumeArray?.Length ?? 0, realVolumeArray);
        }

        public async Task<(int Count, long[] RealVolumeArray)> CopyRealVolumeByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyRealVolumeByStartTime.ToInt(), cmdParams);
            var realVolumeArray = response != null ? response.ToArray() : [];
            return (realVolumeArray?.Length ?? 0, realVolumeArray);
        }

        public async Task<(int Count, long[] RealVolumeArray)> CopyRealVolumeByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<long>>((int)MessageType5.Data, DataCommand.CopyRealVolumeByStartEndTime.ToInt(), cmdParams);
            var realVolumeArray = response != null ? response.ToArray() : [];
            return (realVolumeArray?.Length ?? 0, realVolumeArray);
        }

        public async Task<(int Count, int[] SpreadArray)> CopySpreadByStartPos(string symbolName, ENUM_TIMEFRAMES timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<int>>((int)MessageType5.Data, DataCommand.CopySpreadByStartPos.ToInt(), cmdParams);
            var spreadArray = response != null ? response.ToArray() : [];
            return (spreadArray?.Length ?? 0, spreadArray);
        }

        public async Task<(int Count, int[] SpreadArray)> CopySpreadByStartTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<int>>((int)MessageType5.Data, DataCommand.CopySpreadByStartTime.ToInt(), cmdParams);
            var spreadArray = response != null ? response.ToArray() : [];
            return (spreadArray?.Length ?? 0, spreadArray);
        }

        public async Task<(int Count, int[] SpreadArray)> CopySpreadByStartEndTime(string symbolName, ENUM_TIMEFRAMES timeframe, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Timeframe", (int)timeframe },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<int>>((int)MessageType5.Data, DataCommand.CopySpreadByStartEndTime.ToInt(), cmdParams);
            var spreadArray = response != null ? response.ToArray() : [];
            return (spreadArray?.Length ?? 0, spreadArray);
        }

        public async Task<(int Count, Mt5MqlTick[]? TicksArray)> CopyTicks(string symbolName, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty },
                { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<Mt5MqlTick>>((int)MessageType5.Data, DataCommand.CopyTicks.ToInt(), cmdParams);
            var ticksArray = response?.ToArray() ?? [];
            return (response?.Count ?? 0, ticksArray);
        }

        #endregion
    }
}
