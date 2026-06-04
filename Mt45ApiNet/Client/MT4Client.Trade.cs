using Mt45ApiNet.MtApi4;
using Mt45ApiNet.MtApi4.MtProtocol.ICustomRequest;
using Mt45ApiNet.MtModel;
using NewLife;
using NewLife.Log;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 交易相关方法
    /// </summary>
    public partial class MT4Client
    {
        #region Trading functions

        public async Task<int> OrderSend(string symbol, TradeOperation cmd, double volume, double price, int slippage, double stoploss, double takeprofit
                    , string comment, int magic, DateTime expiration, Color arrowColor)
        {
            Loger.Debug($"OrderSend: symbol = {symbol}, cmd = {cmd}, volume = {volume}, price = {price}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}, comment = {comment}, magic = {magic}, expiration = {expiration}, arrowColor = {arrowColor}");

            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Cmd", cmd },
                { "Volume", volume }, { "Price", price }, { "Slippage", slippage }, { "Stoploss", stoploss},
                { "Takeprofit", takeprofit }, { "Comment", comment }, { "Magic", magic },
                { "Expiration",  MtTimeConverter.ConvertToMtTime(expiration) }, { "ArrowColor", Mt4ApiColorConverter.ConvertToMtColor(arrowColor) } };

            return await SendCommand<int>(MessageType.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
        }

        public async Task<int> OrderSend(string symbol, TradeOperation cmd, double volume, double price, int slippage, double stoploss, double takeprofit
                    , string comment, int magic, DateTime expiration)
        {
            Loger.Debug($"OrderSend: symbol = {symbol}, cmd = {cmd}, volume = {volume}, price = {price}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}, comment = {comment}, magic = {magic}, expiration = {expiration}");

            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Cmd", cmd },
                { "Volume", volume }, { "Price", price }, { "Slippage", slippage }, { "Stoploss", stoploss},
                { "Takeprofit", takeprofit }, { "Comment", comment }, { "Magic", magic },
                { "Expiration",  MtTimeConverter.ConvertToMtTime(expiration) } };

            return await SendCommand<int>(MessageType.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
        }

        public async Task<int> OrderSend(string symbol, TradeOperation cmd, double volume, double price, int slippage, double stoploss, double takeprofit
                    , string comment, int magic)
        {
            Loger.Debug($"OrderSend: symbol = {symbol}, cmd = {cmd}, volume = {volume}, price = {price}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}, comment = {comment}, magic = {magic}");

            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Cmd", cmd },
                { "Volume", volume }, { "Price", price }, { "Slippage", slippage }, { "Stoploss", stoploss},
                { "Takeprofit", takeprofit }, { "Comment", comment }, { "Magic", magic } };

            return await SendCommand<int>(MessageType.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
        }

        public async Task<int> OrderSend(string symbol, TradeOperation cmd, double volume, double price, int slippage, double stoploss, double takeprofit
                    , string comment)
        {
            Loger.Debug($"OrderSend: symbol = {symbol}, cmd = {cmd}, volume = {volume}, price = {price}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}, comment = {comment}");

            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Cmd", cmd },
                { "Volume", volume }, { "Price", price }, { "Slippage", slippage }, { "Stoploss", stoploss},
                { "Takeprofit", takeprofit }, { "Comment", comment } };

            return await SendCommand<int>(MessageType.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
        }

        public async Task<int> OrderSend(string symbol, TradeOperation cmd, double volume, double price, int slippage, double stoploss, double takeprofit)
        {
            Loger.Debug($"OrderSend: symbol = {symbol}, cmd = {cmd}, volume = {volume}, price = {price}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}");

            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Cmd", cmd },
                { "Volume", volume }, { "Price", price }, { "Slippage", slippage }, { "Stoploss", stoploss},
                { "Takeprofit", takeprofit } };

            return await SendCommand<int>(MessageType.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
        }

        public async Task<int> OrderSend(string symbol, TradeOperation cmd, double volume, string price, int slippage, double stoploss, double takeprofit)
        {
            Loger.Debug($"OrderSend: symbol = {symbol}, cmd = {cmd}, volume = {volume}, price = {price}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}");

            return double.TryParse(price, out double dPrice) ?
                await OrderSend(symbol, cmd, volume, dPrice, slippage, stoploss, takeprofit) : 0;
        }

        public async Task<int> OrderSendBuy(string symbol, double volume, int slippage)
        {
            Loger.Debug($"OrderSendBuy: symbol = {symbol}, volume = {volume}, slippage = {slippage}");

            return await OrderSendBuy(symbol, volume, slippage, 0, 0, null, 0);
        }

        public async Task<int> OrderSendSell(string symbol, double volume, int slippage)
        {
            return await OrderSendSell(symbol, volume, slippage, 0, 0, null, 0);
        }

        public async Task<int> OrderSendBuy(string symbol, double volume, int slippage, double stoploss, double takeprofit)
        {
            return await OrderSendBuy(symbol, volume, slippage, stoploss, takeprofit, null, 0);
        }

        public async Task<int> OrderSendSell(string symbol, double volume, int slippage, double stoploss, double takeprofit)
        {
            return await OrderSendSell(symbol, volume, slippage, stoploss, takeprofit, null, 0);
        }

        public async Task<int> OrderSendBuy(string symbol, double volume, int slippage, double stoploss, double takeprofit, string? comment, int magic)
        {
            Loger.Debug($"OrderSendBuy: symbol = {symbol}, volume = {volume}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}, comment = {comment}, magic = {magic}");

            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Cmd", (int)TradeOperation.OP_BUY },
                { "Volume", volume }, { "Slippage", slippage }, { "Stoploss", stoploss},
                { "Takeprofit", takeprofit }, { "Magic", magic } };
            if (string.IsNullOrEmpty(comment) == false)
                cmdParams["Comment"] = comment;
            return await SendCommand<int>(MessageType.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
        }

        public async Task<int> OrderSendSell(string symbol, double volume, int slippage, double stoploss, double takeprofit, string? comment, int magic)
        {
            Loger.Debug($"OrderSendSell: symbol = {symbol}, volume = {volume}, slippage = {slippage}, stoploss = {stoploss}, takeprofit = {takeprofit}, comment = {comment}, magic = {magic}");

            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Cmd", (int)TradeOperation.OP_SELL },
                { "Volume", volume }, { "Slippage", slippage }, { "Stoploss", stoploss},
                { "Takeprofit", takeprofit }, { "Magic", magic } };
            if (string.IsNullOrEmpty(comment) == false)
                cmdParams["Comment"] = comment;
            return await SendCommand<int>(MessageType.Trade, TradeCommand.OrderSend.ToInt(), cmdParams);
        }

        public async Task<bool> OrderClose(int ticket, double lots, double price, int slippage, Color color)
        {
            Loger.Debug($"OrderClose: ticket = {ticket}, lots = {lots}, price = {price}, slippage = {slippage}, color = {color}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "Lots", lots },
                { "Price", price }, { "Slippage", slippage }, { "ArrowColor", color} };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderClose.ToInt(), cmdParams);
        }

        public async Task<bool> OrderClose(int ticket, double lots, double price, int slippage)
        {
            Loger.Debug($"OrderClose: ticket = {ticket}, lots = {lots}, price = {price}, slippage = {slippage}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "Lots", lots },
                { "Price", price }, { "Slippage", slippage } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderClose.ToInt(), cmdParams);
        }

        public async Task<bool> OrderClose(int ticket, double lots, int slippage)
        {
            Loger.Debug($"OrderClose: ticket = {ticket}, lots = {lots}, slippage = {slippage}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "Lots", lots },
                { "Slippage", slippage } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderClose.ToInt(), cmdParams);
        }

        public async Task<bool> OrderClose(int ticket, int slippage)
        {
            Loger.Debug($"OrderClose: ticket = {ticket}, slippage = {slippage}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "Slippage", slippage } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderClose.ToInt(), cmdParams);
        }

        public async Task<bool> OrderCloseBy(int ticket, int opposite, Color color)
        {
            Loger.Debug($"OrderCloseBy: ticket = {ticket}, opposite = {opposite}, color = {color}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "Opposite", opposite },
                { "ColorValue",  Mt4ApiColorConverter.ConvertToMtColor(color) } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderCloseBy.ToInt(), cmdParams);
        }

        public async Task<bool> OrderCloseBy(int ticket, int opposite)
        {
            Loger.Debug($"OrderCloseBy: ticket = {ticket}, opposite = {opposite}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket }, { "Opposite", opposite } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderCloseBy.ToInt(), cmdParams);
        }

        public async Task<bool> OrderDelete(int ticket, Color color)
        {
            Loger.Debug($"OrderDelete: ticket = {ticket}, color = {color}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket },
                { "ArrowColor", Mt4ApiColorConverter.ConvertToMtColor(color) } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderDelete.ToInt(), cmdParams);
        }

        public async Task<bool> OrderDelete(int ticket)
        {
            Loger.Debug($"OrderDelete: ticket = {ticket}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderDelete.ToInt(), cmdParams);
        }

        public async Task<bool> OrderModify(int ticket, double price, double stoploss, double takeprofit, DateTime expiration, Color arrowColor)
        {
            Loger.Debug($"OrderModify: ticket = {ticket}, price = {price}, stoploss = {stoploss}, takeprofit = {takeprofit}, expiration = {expiration}, arrowColor = {arrowColor}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket },
                { "Price", price }, { "Stoploss", stoploss}, { "Takeprofit", takeprofit },
                { "Expiration", MtTimeConverter.ConvertToMtTime(expiration) },
                { "ArrowColor", Mt4ApiColorConverter.ConvertToMtColor(arrowColor) } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderModify.ToInt(), cmdParams);
        }

        public async Task<bool> OrderModify(int ticket, double price, double stoploss, double takeprofit, DateTime expiration)
        {
            Loger.Debug($"OrderModify: ticket = {ticket}, price = {price}, stoploss = {stoploss}, takeprofit = {takeprofit}, expiration = {expiration}");

            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket },
                { "Price", price }, { "Stoploss", stoploss}, { "Takeprofit", takeprofit },
                { "Expiration", MtTimeConverter.ConvertToMtTime(expiration) } };
            return await SendCommand<bool>(MessageType.Trade, TradeCommand.OrderModify.ToInt(), cmdParams);
        }

        public async Task OrderPrint()
        {
            await SendCommand<object>(MessageType.Order, OrderCommand.OrderPrint.ToInt());
        }

        public async Task<bool> OrderSelect(int index, OrderSelectMode select, OrderSelectSource pool)
        {

            Dictionary<string, object> cmdParams = new() { { "Index", index },
                { "Select", (int)select }, { "Pool", (int)pool} };
            return await SendCommand<bool>(MessageType.Order, OrderCommand.OrderSelect.ToInt(), cmdParams);
        }

        public async Task<bool> OrderSelect(int index, OrderSelectMode select)
        {
            return await OrderSelect(index, select, OrderSelectSource.MODE_TRADES);
        }

        public async Task<int> OrdersHistoryTotal()
        {
            return await SendCommand<int>(MessageType.Order, OrderCommand.OrdersHistoryTotal.ToInt());
        }

        public async Task<int> OrdersTotal()
        {
            return await SendCommand<int>(MessageType.Order, OrderCommand.OrdersTotal.ToInt());
        }

        #endregion
    }
}
