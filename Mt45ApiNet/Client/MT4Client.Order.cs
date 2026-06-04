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
    /// 订单相关方法
    /// </summary>
    public partial class MT4Client
    {
        #region Order

        public async Task<double> OrderClosePrice()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderClosePrice.ToInt());
        }

        public async Task<double> OrderClosePrice(int ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket } };
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderClosePriceByTicket.ToInt(), cmdParams);
        }

        public async Task<DateTime> OrderCloseTime()
        {
            var commandResponse =await SendCommand<int>(MessageType.Order, OrderCommand.OrderCloseTime.ToInt());
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<string?> OrderComment()
        {
            return await SendCommand<string>(MessageType.Order, OrderCommand.OrderComment.ToInt());
        }

        public async Task<double> OrderCommission()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderCommission.ToInt());
        }

        public async Task<DateTime> OrderExpiration()
        {
            var commandResponse =await SendCommand<int>(MessageType.Order, OrderCommand.OrderExpiration.ToInt());
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<double> OrderLots()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderLots.ToInt());
        }

        public async Task<int> OrderMagicNumber()
        {
            return await SendCommand<int>(MessageType.Order, OrderCommand.OrderMagicNumber.ToInt());
        }

        public async Task<double> OrderOpenPrice()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderOpenPrice.ToInt());
        }

        public async Task<double> OrderOpenPrice(int ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket } };
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderOpenPriceByTicket.ToInt(), cmdParams);
        }

        public async Task<DateTime> OrderOpenTime()
        {
            var commandResponse =await SendCommand<int>(MessageType.Order, OrderCommand.OrderOpenTime.ToInt());
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<double> OrderProfit()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderProfit.ToInt());
        }

        public async Task<double> OrderStopLoss()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderStopLoss.ToInt());
        }

        public async Task<string?> OrderSymbol()
        {
            return  await SendCommand<string>(MessageType.Order, OrderCommand.OrderSymbol.ToInt());
        }

        public async Task<double> OrderTakeProfit()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderTakeProfit.ToInt());
        }

        public async Task<int> OrderTicket()
        {
            return await SendCommand<int>(MessageType.Order, OrderCommand.OrderTicket.ToInt());
        }

        public async Task<TradeOperation> OrderType()
        {
            return (TradeOperation) await SendCommand<int>(MessageType.Order, OrderCommand.OrderType.ToInt());
        }

        public async Task<double> OrderSwap()
        {
            return await SendCommand<double>(MessageType.Order, OrderCommand.OrderSwap.ToInt());
        }

        #endregion
    }
}
