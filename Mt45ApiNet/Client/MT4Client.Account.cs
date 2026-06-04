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
    /// 账户相关方法
    /// </summary>
    public partial class MT4Client
    {
        #region Account functions

        public async Task<double> AccountBalance()
        {
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountBalance.ToInt());
        }

        public async Task<double> AccountCredit()
        {
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountCredit.ToInt());
        }

        public async Task<string?> AccountCompany()
        {
            return await SendCommand<string>(MessageType.Account, AccountCommand.AccountCompany.ToInt());
        }

        public async Task<string?> AccountCurrency()
        {
            return await SendCommand<string>(MessageType.Account, AccountCommand.AccountCurrency.ToInt());
        }

        public async Task<double> AccountEquity()
        {
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountEquity.ToInt());
        }

        public async Task<double> AccountFreeMargin()
        {
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountFreeMargin.ToInt());
        }

        public async Task<double> AccountFreeMarginCheck(string symbol, TradeOperation cmd, double volume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Cmd", cmd }, { "Volume", volume } };
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountFreeMarginCheck.ToInt(), cmdParams);
        }

        public async Task<double> AccountFreeMarginMode()
        {
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountFreeMarginMode.ToInt());
        }

        public async Task<int> AccountLeverage()
        {
            return await SendCommand<int>(MessageType.Account, AccountCommand.AccountLeverage.ToInt());
        }

        public async Task<double> AccountMargin()
        {
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountMargin.ToInt());
        }

        public async Task< string?> AccountName()
        {
            return await SendCommand<string>(MessageType.Account, AccountCommand.AccountName.ToInt());
        }

        public async Task<int> AccountNumber()
        {
            return await SendCommand<int>(MessageType.Account, AccountCommand.AccountNumber.ToInt());
        }

        public async Task<double> AccountProfit()
        {
            return await SendCommand<double>(MessageType.Account, AccountCommand.AccountProfit.ToInt());
        }

        public async Task<string?> AccountServer()
        {
            return await SendCommand<string>(MessageType.Account, AccountCommand.AccountServer.ToInt());
        }

        public async Task<int> AccountStopoutLevel()
        {
            return await SendCommand<int>(MessageType.Account, AccountCommand.AccountStopoutLevel.ToInt());
        }

        public async Task<int> AccountStopoutMode()
        {
            return await SendCommand<int>(MessageType.Account, AccountCommand.AccountStopoutMode.ToInt());
        }

        public async Task<bool> ChangeAccount(string login, string password, string host)
        {
            Dictionary<string, object> cmdParams = new() { { "Login", login },
                { "Password", password }, { "Host", host } };
            return await SendCommand<bool>(MessageType.Custom, CustomCommand.ChangeAccount.ToInt(), cmdParams);
        }

        #endregion
    }
}
