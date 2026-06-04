using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 市场信息相关方法 - MarketCommand
    /// </summary>
    public partial class MT5Client
    {
        #region 市场信息

        public async Task<int> SymbolsTotal(bool selected)
        {
            Dictionary<string, object> cmdParams = new() { { "Selected", selected } };
            return await SendCommand<int>((int)MessageType5.Market, MarketCommand.SymbolsTotal.ToInt(), cmdParams);
        }

        public async Task<string?> SymbolName(int pos, bool selected)
        {
            Dictionary<string, object> cmdParams = new() { { "Pos", pos }, { "Selected", selected } };
            return await SendCommand<string>((int)MessageType5.Market, MarketCommand.SymbolName.ToInt(), cmdParams);
        }

        public async Task<bool> SymbolSelect(string symbolName, bool selected)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "Selected", selected } };
            return await SendCommand<bool>((int)MessageType5.Market, MarketCommand.SymbolSelect.ToInt(), cmdParams);
        }

        public async Task<bool> SymbolIsSynchronized(string symbolName)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Market, MarketCommand.SymbolIsSynchronized.ToInt(), cmdParams);
        }

        public async Task<double> SymbolInfoDouble(string symbolName, ENUM_SYMBOL_INFO_DOUBLE propId)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "PropId", (int)propId } };
            return await SendCommand<double>((int)MessageType5.Market, MarketCommand.SymbolInfoDouble.ToInt(), cmdParams);
        }

        public async Task<long> SymbolInfoInteger(string symbolName, ENUM_SYMBOL_INFO_INTEGER propId)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "PropId", (int)propId } };
            return await SendCommand<long>((int)MessageType5.Market, MarketCommand.SymbolInfoInteger.ToInt(), cmdParams);
        }

        public async Task<string?> SymbolInfoString(string symbolName, ENUM_SYMBOL_INFO_STRING propId)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbolName ?? string.Empty }, { "PropId", (int)propId } };
            return await SendCommand<string>((int)MessageType5.Market, MarketCommand.SymbolInfoString.ToInt(), cmdParams);
        }

        public async Task<MtTick> SymbolInfoTick(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty } };
            var response = await SendCommand<MtTick>((int)MessageType5.Market, MarketCommand.SymbolInfoTick.ToInt(), cmdParams);
            return response;
        }

        public async Task<bool> MarketBookAdd(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Market, MarketCommand.MarketBookAdd.ToInt(), cmdParams);
        }

        public async Task<bool> MarketBookRelease(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Market, MarketCommand.MarketBookRelease.ToInt(), cmdParams);
        }

        public async Task<Mt5MqlBookInfo[]?> MarketBookGet(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty } };
            var response = await SendCommand<List<Mt5MqlBookInfo>>((int)MessageType5.Market, MarketCommand.MarketBookGet.ToInt(), cmdParams);
            return response?.ToArray();
        }


        #endregion
    }
}
