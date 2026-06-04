using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 交易相关方法 - TradeCommand
    /// </summary>
    public partial class MT5Client
    {
        #region Trade

        public async Task<Mt5MqlTradeResult?> OrderSend(Mt5MqlTradeRequest request)
        {
            if (request == null)
            {
                Loger.Warn("OrderSend: request is not defined!");
                return null;
            }

            Dictionary<string, object> cmdParams = new() { { "TradeRequest", request } };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>((int)MessageType5.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
            return response?.Result;
        }


        public async Task<Mt5MqlTradeResult?> OrderSendAsync(Mt5MqlTradeRequest request)
        {
            if (request == null)
            {
                Loger.Warn("OrderSendAsync: request is not defined!");
                return null;
            }

            Dictionary<string, object> cmdParams = new() { { "TradeRequest", request } };
            var response = await SendCommand<FuncResult<Mt5MqlTradeResult>>((int)MessageType5.Trade, TradeCommand.OrderSendAsync.ToInt(), cmdParams);
            return response?.Result;
        }

        public async Task<Mt5MqlTradeCheckResult?> OrderCheck(Mt5MqlTradeRequest request)
        {
            if (request == null)
            {
                Loger.Warn("OrderCheck: request is not defined!");
                return null;
            }

            Dictionary<string, object> cmdParams = new() { { "TradeRequest", request } };
            var result = await SendCommand<FuncResult<Mt5MqlTradeCheckResult>>((int)MessageType5.Trade, TradeCommand.OrderCheck.ToInt(), cmdParams);
            return result?.Result;
        }

        public async Task<Mt5MqlTradeResult?> PositionClose(ulong ticket, double volume = 0)
        {
            var request = new Mt5MqlTradeRequest
            {
                Action = ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_DEAL,
                Position = ticket,
                Volume = volume
            };
            return await OrderSend(request);
        }

        public async Task<Mt5MqlTradeResult?> PositionOpen(string symbol, ENUM_ORDER_TYPE orderType, double volume, double price = 0, double sl = 0, double tp = 0)
        {
            var request = new Mt5MqlTradeRequest
            {
                Action = ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_DEAL,
                Symbol = symbol,
                Type = orderType,
                Volume = volume,
                Price = price,
                Sl = sl,
                Tp = tp
            };
            return await OrderSend(request);
        }

        //public async Task<bool> PositionModify(ulong ticket, double sl, double tp)
        //{
        //    var request = new Mt5MqlTradeRequest
        //    {
        //        Action = ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_SLTP,
        //        Position = ticket,
        //        Sl = sl,
        //        Tp = tp
        //    };

        //    Dictionary<string, object> cmdParams = new()
        //    {
        //        { "Ticket", ticket } ,
        //        { "Sl", sl } ,
        //        { "Tp", tp } ,
        //    };
        //    var result = await SendCommand<bool>((int)MessageType5.Trade, TradeCommand.PositionModify.ToInt(), cmdParams);
        //    return result;
        //}

        #endregion
    }
}
