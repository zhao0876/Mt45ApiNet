using Mt45ApiNet.MtApi5;
using NewLife;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 订单相关方法 - OrderCommand
    /// </summary>
    public partial class MT5Client
    {
        #region 订单

        public async Task<int> OrdersTotal()
        {
            return await SendCommand<int>((int)MessageType5.Order, OrderCommand.OrdersTotal.ToInt());
        }

        public async Task<ulong> OrderGetTicket(int index)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<ulong>((int)MessageType5.Order, OrderCommand.OrderGetTicket.ToInt(), cmdParams);
        }

        public async Task<bool> OrderSelect(ulong ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket } };
            return await SendCommand<bool>((int)MessageType5.Order, OrderCommand.OrderSelect.ToInt(), cmdParams);
        }

        public async Task<double> OrderGetDouble(ENUM_ORDER_PROPERTY_DOUBLE propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<double>((int)MessageType5.Order, OrderCommand.OrderGetDouble.ToInt(), cmdParams);
        }

        public async Task<long> OrderGetInteger(ENUM_ORDER_PROPERTY_INTEGER propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<long>((int)MessageType5.Order, OrderCommand.OrderGetInteger.ToInt(), cmdParams);
        }

        public async Task<string?> OrderGetString(ENUM_ORDER_PROPERTY_STRING propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<string>((int)MessageType5.Order, OrderCommand.OrderGetString.ToInt(), cmdParams);
        }

        public async Task<double> OrderCalcMargin(ENUM_ORDER_TYPE action, string symbol, double volume, double price)
        {
            Dictionary<string, object> cmdParams = new() { { "Action", (int)action }, { "Symbol", symbol }, { "Volume", volume }, { "Price", price } };
            var result = await SendCommand<double>((int)MessageType5.Order, OrderCommand.OrderCalcMargin.ToInt(), cmdParams);
            return result;
        }

        public async Task<double> OrderCalcProfit(ENUM_ORDER_TYPE action, string symbol, double volume, double priceOpen, double priceClose)
        {
            Dictionary<string, object> cmdParams = new() { { "Action", (int)action }, { "Symbol", symbol }, { "Volume", volume }, { "PriceOpen", priceOpen }, { "PriceClose", priceClose } };
            var result = await SendCommand<double>((int)MessageType5.Order, OrderCommand.OrderCalcProfit.ToInt(), cmdParams);
            return result;
        }

        #endregion
    }
}
