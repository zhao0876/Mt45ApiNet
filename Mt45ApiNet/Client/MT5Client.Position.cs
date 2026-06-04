using Mt45ApiNet.MtApi5;
using NewLife;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 持仓相关方法 - PositionCommand
    /// </summary>
    public partial class MT5Client
    {
        #region 订单

        public async Task<int> PositionsTotal()
        {
            return await SendCommand<int>((int)MessageType5.Position, PositionCommand.PositionsTotal.ToInt());
        }

        public async Task<string?> PositionGetSymbol(int index)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<string>((int)MessageType5.Position, PositionCommand.PositionGetSymbol.ToInt(), cmdParams);
        }

        public async Task<bool> PositionSelect(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Position, PositionCommand.PositionSelect.ToInt(), cmdParams);
        }

        public async Task<bool> PositionSelectByTicket(ulong ticket)
        {
            Dictionary<string, object> cmdParams = new() { { "Ticket", ticket } };
            return await SendCommand<bool>((int)MessageType5.Position, PositionCommand.PositionSelectByTicket.ToInt(), cmdParams);
        }

        public async Task<double> PositionGetDouble(ENUM_POSITION_PROPERTY_DOUBLE propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<double>((int)MessageType5.Position, PositionCommand.PositionGetDouble.ToInt(), cmdParams);
        }

        public async Task<long> PositionGetInteger(ENUM_POSITION_PROPERTY_INTEGER propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<long>((int)MessageType5.Position, PositionCommand.PositionGetInteger.ToInt(), cmdParams);
        }

        public async Task<string?> PositionGetString(ENUM_POSITION_PROPERTY_STRING propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<string>((int)MessageType5.Position, PositionCommand.PositionGetString.ToInt(), cmdParams);
        }

        public async Task<ulong> PositionGetTicket(int index)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<ulong>((int)MessageType5.Position, PositionCommand.PositionGetTicket.ToInt(), cmdParams);
        }

        #endregion
    }
}
