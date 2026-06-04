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
    /// 市场信息相关方法
    /// </summary>
    public partial class MT4Client
    {
        #region Market Info

        ///<summary>
        ///Returns various data about securities listed in the "Market Watch" window.
        ///</summary>
        ///<param name="symbol">Symbol name.</param>
        ///<param name="type">Request identifier that defines the type of information to be returned. Can be any of values of request identifiers.</param>
        ///<returns>
        ///Returns various data about securities listed in the "Market Watch" window.
        ///</returns>
        public async Task<double> MarketInfo(string symbol, MarketInfoModeType type)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Type", (int)type } };
            return await SendCommand<double>(MessageType.Market, MarketCommand.MarketInfo.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the number of available (selected in Market Watch or all) symbols.
        ///</summary>
        ///<param name="selected">Request mode. Can be true or false.</param>
        ///<returns>
        ///If the 'selected' parameter is true, the function returns the number of symbols selected in MarketWatch. If the value is false, it returns the total number of all symbols.
        ///</returns>
        public async Task<int> SymbolsTotal(bool selected)
        {
            Dictionary<string, object> cmdParams = new() { { "Selected", selected } };
            return await SendCommand<int>(MessageType.Market, MarketCommand.SeriesInfoInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the name of a symbol.
        ///</summary>
        ///<param name="pos">Order number of a symbol.</param>
        ///<param name="selected">Request mode. If the value is true, the symbol is taken from the list of symbols selected in MarketWatch. If the value is false, the symbol is taken from the general list.</param>
        ///<returns>
        ///Value of string type with the symbol name.
        ///</returns>
        public async Task<string?> SymbolName(int pos, bool selected)
        {
            Dictionary<string, object> cmdParams = new() { { "Pos", pos },
                { "Selected", selected } };
            return await SendCommand<string>(MessageType.Market, MarketCommand.SymbolName.ToInt(), cmdParams);
        }

        ///<summary>
        ///Selects a symbol in the Market Watch window or removes a symbol from the window.
        ///</summary>
        ///<param name="name">Symbol name</param>
        ///<param name="select">Switch. If the value is false, a symbol should be removed from MarketWatch, otherwise a symbol should be selected in this window. A symbol can't be removed if the symbol chart is open, or there are open orders for this symbol.</param>
        ///<returns>
        ///In case of failure returns false.
        ///</returns>
        public async Task<bool> SymbolSelect(string name, bool select)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name },
                { "Select", select } };
            return await SendCommand<bool>(MessageType.Market, MarketCommand.SymbolSelect.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the corresponding property of a specified symbol.
        ///</summary>
        ///<param name="name">Symbol name</param>
        ///<param name="propId">Identifier of a symbol property. The value can be one of the values of the EnumSymbolInfoInteger enumeration</param>
        ///<returns>
        ///The value of long type.
        ///</returns>
        public async Task<long> SymbolInfoInteger(string name, EnumSymbolInfoInteger propId)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name },
                { "PropId", (int)propId } };
            return await SendCommand<long>(MessageType.Market, MarketCommand.SymbolInfoInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the corresponding property of a specified symbol.
        ///</summary>
        ///<param name="name">Symbol name</param>
        ///<param name="propId">Identifier of a symbol property. The value can be one of the values of the ENUM_SYMBOL_INFO_STRING enumeration.</param>
        ///<returns>
        ///The value of string type.
        ///</returns>
        public async Task<string?> SymbolInfoString(string name, ENUM_SYMBOL_INFO_STRING propId)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name },
                { "PropId", (int)propId } };
            return await SendCommand<string>(MessageType.Market, MarketCommand.SymbolInfoString.ToInt(), cmdParams);
        }

        ///<summary>
        ///Allows receiving time of beginning and end of the specified quoting/trading  sessions for a specified symbol and day of week.
        /// 
        ///</summary>
        ///<param name="symbol">Symbol name.</param>
        ///<param name="dayOfWeek">Day of the week.</param>
        ///<param name="index">Ordinal number of a session, whose beginning and end time we want to receive. Indexing of sessions starts with 0.</param>
        ///<param name="type">Session type: Quote, Trade</param>
        ///<returns>
        ///The value session.
        ///</returns>
        public async Task<Mt4Session?> SymbolInfoSession(string symbol, DayOfWeek dayOfWeek, uint index, Mt4SessionType type)
        {
            Dictionary<string, object> cmdParams = new() { { "SymbolName", symbol },
                { "DayOfWeek", (int)dayOfWeek }, { "SessionIndex", (int)index }, { "SessionType", type } };
            return await SendCommand<Mt4Session>(MessageType.Custom, CustomCommand.Session.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the corresponding property of a specified symbol.
        ///</summary>
        ///<param name="symbolName">Symbol name.</param>
        ///<param name="propId">Identifier of a symbol property. The value can be one of the values of the ENUM_SYMBOL_INFO_DOUBLE enumeration.</param>
        ///<returns>
        /// The value of double type.
        ///</returns>
        public async Task<double> SymbolInfoDouble(string symbolName, EnumSymbolInfoDouble propId)
        {
            Dictionary<string, object> cmdParams = new() { { "SymbolName", symbolName }, { "PropId", (int)propId } };

            return await SendCommand<double>(MessageType.Market, MarketCommand.SymbolInfoDouble.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the corresponding property of a specified symbol.
        ///</summary>
        ///<param name="symbol">Symbol name.</param>
        ///<returns>
        /// MqlTick object, to which the current prices and time of the last price update will be placed.
        ///</returns>
        public async Task<Mt4MqlTick?> SymbolInfoTick(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol } };
            return await SendCommand<Mt4MqlTick>(MessageType.Market, MarketCommand.SymbolInfoTick.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns information about the state of historical data.
        ///</summary>
        ///<param name="symbolName">Symbol name.</param>
        ///<param name="timeframe">Period.</param>
        ///<param name="propId">Identifier of the requested property, value of the ENUM_SERIES_INFO_INTEGER enumeration.</param>
        ///<returns>
        ///Returns value of the long type.
        ///</returns>
        public async Task<long> SeriesInfoInteger(string symbolName, ENUM_TIMEFRAMES timeframe, EnumSeriesInfoInteger propId)
        {
            Dictionary<string, object> cmdParams = new() { { "SymbolName", symbolName },
                { "Timeframe", (int)timeframe }, { "PropId", (int)propId } };
            return await SendCommand<long>(MessageType.Market, MarketCommand.SeriesInfoInteger.ToInt(), cmdParams);
        }

        #endregion
    }
}
