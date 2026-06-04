using Mt45ApiNet.MtApi4;
using Mt45ApiNet.MtApi4.Events;
using Mt45ApiNet.MtApi4.MtProtocol;
using Mt45ApiNet.MtApi4.MtProtocol.ICustomRequest;
using Mt45ApiNet.MtModel;
using Mt45ApiNet.MtModel.Event;
using NewLife;
using NewLife.Log;
using NewLife.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TouchSocket.Core;
using TouchSocket.Sockets;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 自定义相关方法（GetOrder, Subscribe, CopyRates 等）
    /// </summary>
    public partial class MT4Client
    {
        #region Custom

        public async Task<bool> OrderCloseAll()
        {
            return await SendCommand<bool>(MessageType.Custom, CustomCommand.OrderCloseAll.ToInt());
        }

        public async Task<MtOrder?> GetOrder(int index, OrderSelectMode select, OrderSelectSource pool)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index },
                { "Select", (int)select }, { "Pool", (int)pool} };
            return await SendCommand<MtOrder>(MessageType.Custom, CustomCommand.GetOrder.ToInt(), cmdParams);
        }

        public async Task<MtOrder?> GetOpenOrder(int ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", ticket },
                { "Select", (int)OrderSelectMode.SELECT_BY_TICKET }, { "Pool", (int)OrderSelectSource.MODE_TRADES} };
            return await SendCommand<MtOrder>(MessageType.Custom, CustomCommand.GetOrder.ToInt(), cmdParams);
        }

        public async Task<MtOrder?> GetHistoryOrder(int ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", ticket },
                { "Select", (int)OrderSelectMode.SELECT_BY_TICKET }, { "Pool", (int)OrderSelectSource.MODE_HISTORY} };
            return await SendCommand<MtOrder>(MessageType.Custom, CustomCommand.GetOrder.ToInt(), cmdParams);
        }

        public async Task<List<MtOrder>?> GetOrders(OrderSelectSource pool)
        {
            Dictionary<string, object> cmdParams = new() { { "Pool", (int)pool } };
            return await SendCommand<List<MtOrder>>(MessageType.Custom, CustomCommand.GetOrders.ToInt(), cmdParams);
        }

        public async Task<List<MtOrder>?> GetOpenOrders()
        {
            Dictionary<string, object> cmdParams = new() { { "Pool", (int)OrderSelectSource.MODE_TRADES } };
            return await SendCommand<List<MtOrder>>(MessageType.Custom, CustomCommand.GetOrders.ToInt(), cmdParams);
        }

        public async Task<List<MtOrder>?> GetHistoryOrders()
        {
            Dictionary<string, object> cmdParams = new() { { "Pool", (int)OrderSelectSource.MODE_HISTORY } };
            return await SendCommand<List<MtOrder>>(MessageType.Custom, CustomCommand.GetOrders.ToInt(), cmdParams);
        }

        public async Task<bool> Subscribe(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol } };
            return await SendCommand<bool>(MessageType.Custom, CustomCommand.Subscribe.ToInt(), cmdParams);
        }

        public async Task<bool> UnSubscribe(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol } };
            return await SendCommand<bool>(MessageType.Custom, CustomCommand.DiSubscribe.ToInt(), cmdParams);
        }

        public async Task<bool> UnSubscribeAll()
        {
            return await SendCommand<bool>(MessageType.Custom, CustomCommand.DiSubscribeAll.ToInt());
        }

        public async Task<List<string>?> Subscribed()
        {
            return await SendCommand<List<string>>(MessageType.Custom, CustomCommand.Subscribed.ToInt());
        }

        public async Task<MtTick?> GetQuote(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol } };
            return await SendCommand<MtTick>(MessageType.Custom, CustomCommand.GetQuote.ToInt(), cmdParams);
        }

        public async Task<bool> ChangeAccount(int login)
        {
            Dictionary<string, object> cmdParams = new() { { "Login", login } };
            return await SendCommand<bool>(MessageType.Custom, CustomCommand.ChangeAccount.ToInt(), cmdParams);
        }

        public async Task<bool> CopyRates(string symbol, int timeframe, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new()
            {
                { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "StartPos", startPos },
                { "Count", count }
            };
            return await SendCommand<bool>(MessageType.Custom, CustomCommand.CopyRates.ToInt(), cmdParams);
        }

        public async Task<string?> Session()
        {
            return await SendCommand<string>(MessageType.Custom, CustomCommand.Session.ToInt());
        }

        #endregion
    }
}
