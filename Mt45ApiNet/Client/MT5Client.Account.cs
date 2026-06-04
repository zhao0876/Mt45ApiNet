using Mt45ApiNet.MtApi5;
using NewLife;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 账号信息相关方法 - AccountCommand
    /// </summary>
    public partial class MT5Client
    {
        #region 账户信息

        public async Task<double> AccountInfoDouble(ENUM_ACCOUNT_INFO_DOUBLE propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", propertyId } };
            return await SendCommand<double>((int)MessageType5.Account, AccountCommand.AccountInfoDouble.ToInt(), cmdParams);
        }

        public async Task<long> AccountInfoInteger(ENUM_ACCOUNT_INFO_INTEGER propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", propertyId } };
            return await SendCommand<long>((int)MessageType5.Account, AccountCommand.AccountInfoInteger.ToInt(), cmdParams);
        }

        public async Task<string?> AccountInfoString(ENUM_ACCOUNT_INFO_STRING propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", propertyId } };
            return await SendCommand<string>((int)MessageType5.Account, AccountCommand.AccountInfoString.ToInt(), cmdParams);
        }

        #endregion
    }
}
