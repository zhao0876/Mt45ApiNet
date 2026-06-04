using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// Include交易相关方法 - IncludeTradeCommand
    /// </summary>
    public partial class MT5Client
    {
        #region IncludeTrade - 仓位操作

        public async Task<Mt5MqlTradeResult?> IncludePositionOpen(string symbol, ENUM_ORDER_TYPE orderType, double volume, double price = 0, double sl = 0, double tp = 0, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Symbol", symbol },
                { "OrderType", (int)orderType },
                { "Volume", volume },
                { "Price", price },
                { "Sl", sl },
                { "Tp", tp },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionOpen.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludePositionModifyBySymbol(string symbol, double sl, double tp)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Symbol", symbol },
                { "Sl", sl },
                { "Tp", tp },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionModifyBySymbol.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludePositionModifyByTicket(ulong ticket, double sl, double tp)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Ticket", ticket },
                { "Sl", sl },
                { "Tp", tp },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionModifyByTicket.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludePositionCloseBySymbol(string symbol, ulong deviation = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Symbol", symbol },
                { "Deviation", deviation },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionCloseBySymbol.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludePositionCloseByTicket(ulong ticket, ulong deviation = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Ticket", ticket },
                { "Deviation", deviation },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionCloseByTicket.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludePositionCloseBy(ulong ticket, ulong ticketBy)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Ticket", ticket },
                { "TicketBy", ticketBy },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionCloseBy.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludePositionClosePartialBySymbol(string symbol, double volume, ulong deviation = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Symbol", symbol },
                { "Volume", volume },
                { "Deviation", deviation },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionClosePartialBySymbol.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludePositionClosePartialByTicket(ulong ticket, double volume, ulong deviation = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Ticket", ticket },
                { "Volume", volume },
                { "Deviation", deviation },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.PositionClosePartialByTicket.ToInt(), cmdParams);
            return response?.Result;
        }

        #endregion

        #region IncludeTrade - 挂单操作

        public async Task<Mt5MqlTradeResult?> IncludeOrderOpen(string symbol, ENUM_ORDER_TYPE orderType, double volume, double limitPrice, double price, double sl = 0, double tp = 0, ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC, DateTime? expiration = null, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Symbol", symbol },
                { "OrderType", (int)orderType },
                { "Volume", volume },
                { "LimitPrice", limitPrice },
                { "Price", price },
                { "Sl", sl },
                { "Tp", tp },
                { "TypeTime", (int)typeTime },
                { "Expiration", expiration.HasValue ? ((DateTimeOffset)expiration.Value).ToUnixTimeSeconds() : 0 },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.OrderOpen.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludeOrderModify(ulong ticket, double price, double sl, double tp, ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC, DateTime? expiration = null, double stoplimit = 0)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Ticket", ticket },
                { "Price", price },
                { "Sl", sl },
                { "Tp", tp },
                { "TypeTime", (int)typeTime },
                { "Expiration", expiration.HasValue ? ((DateTimeOffset)expiration.Value).ToUnixTimeSeconds() : 0 },
                { "Stoplimit", stoplimit },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.OrderModify.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludeOrderDelete(ulong ticket)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Ticket", ticket },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.OrderDelete.ToInt(), cmdParams);
            return response?.Result;
        }

        #endregion

        #region IncludeTrade - 便捷交易方法

        public async Task<Mt5MqlTradeResult?> IncludeBuy(double volume, string symbol, double price = 0, double sl = 0, double tp = 0, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Volume", volume },
                { "Symbol", symbol },
                { "Price", price },
                { "Sl", sl },
                { "Tp", tp },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.Buy.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludeSell(double volume, string symbol, double price = 0, double sl = 0, double tp = 0, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Volume", volume },
                { "Symbol", symbol },
                { "Price", price },
                { "Sl", sl },
                { "Tp", tp },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.Sell.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludeBuyLimit(double volume, double price, string symbol, double sl = 0, double tp = 0, ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC, DateTime? expiration = null, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Volume", volume },
                { "Price", price },
                { "Symbol", symbol },
                { "Sl", sl },
                { "Tp", tp },
                { "TypeTime", (int)typeTime },
                { "Expiration", expiration.HasValue ? ((DateTimeOffset)expiration.Value).ToUnixTimeSeconds() : 0 },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.BuyLimit.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludeBuyStop(double volume, double price, string symbol, double sl = 0, double tp = 0, ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC, DateTime? expiration = null, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Volume", volume },
                { "Price", price },
                { "Symbol", symbol },
                { "Sl", sl },
                { "Tp", tp },
                { "TypeTime", (int)typeTime },
                { "Expiration", expiration.HasValue ? ((DateTimeOffset)expiration.Value).ToUnixTimeSeconds() : 0 },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.BuyStop.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludeSellLimit(double volume, double price, string symbol, double sl = 0, double tp = 0, ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC, DateTime? expiration = null, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Volume", volume },
                { "Price", price },
                { "Symbol", symbol },
                { "Sl", sl },
                { "Tp", tp },
                { "TypeTime", (int)typeTime },
                { "Expiration", expiration.HasValue ? ((DateTimeOffset)expiration.Value).ToUnixTimeSeconds() : 0 },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.SellLimit.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeResult?> IncludeSellStop(double volume, double price, string symbol, double sl = 0, double tp = 0, ENUM_ORDER_TYPE_TIME typeTime = ENUM_ORDER_TYPE_TIME.ORDER_TIME_GTC, DateTime? expiration = null, string comment = "")
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Volume", volume },
                { "Price", price },
                { "Symbol", symbol },
                { "Sl", sl },
                { "Tp", tp },
                { "TypeTime", (int)typeTime },
                { "Expiration", expiration.HasValue ? ((DateTimeOffset)expiration.Value).ToUnixTimeSeconds() : 0 },
                { "Comment", comment },
            };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>(MessageType5.IncludeTrade, IncludeTradeCommand.SellStop.ToInt(), cmdParams);
            return response?.Result;
        }

        #endregion
    }
}
