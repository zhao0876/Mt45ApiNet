using Mt45ApiNet;
using Mt45ApiNet.Client;
using Mt45ApiNet.MtApi4;
using NewLife.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNetDemo
{
    public partial class Form1
    {
        #region Account
        private async void button_Name_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountName();

            Log($"MT4.AccountName : {result}");
        }


        private async void button_Number_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountNumber();

            Log($"MT4.AccountNumber : {result}");
        }

        private async void button_Server_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountServer();

            Log($"MT4.AccountServer : {result}");
        }

        private async void button_Company_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountCompany();

            Log($"MT4.AccountCompany : {result}");
        }

        private async void button_Currency_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountCurrency();

            Log($"MT4.AccountCurrency : {result}");
        }

        private async void button_Leverage_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountLeverage();

            Log($"MT4.AccountLeverage : {result}");
        }

        private async void button_Balance_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountBalance();

            Log($"MT4.AccountBalance : {result}");
        }

        private async void button_Credit_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountCredit();

            Log($"MT4.AccountCredit : {result}");
        }

        private async void button_Equity_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountEquity();

            Log($"MT4.AccountEquity : {result}");
        }

        private async void button_Profit_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountProfit();

            Log($"MT4.AccountProfit : {result}");
        }

        private async void button_Margin_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountMargin();

            Log($"MT4.AccountMargin : {result}");
        }

        private async void button_FreeMargin_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountFreeMargin();

            Log($"MT4.AccountFreeMargin : {result}");
        }

        private async void button_FreeMarginMode_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountFreeMarginMode();

            Log($"MT4.AccountFreeMarginMode : {result}");
        }

        private async void button_FreeMarginCheck_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }
            var symbol = textBox_FreeMarginCheck_Symbol.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol name first");
                return;

            }
            var result = await MT4.AccountFreeMarginCheck(symbol, TradeOperation.OP_BUY, 0.1);

            Log($"MT4.AccountFreeMarginCheck : {result}");
        }

        private async void button_StopoutLevel_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountStopoutLevel();

            Log($"MT4.AccountStopoutLevel : {result}");
        }

        private async void button_StopoutMode_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect())
            {
                return;
            }

            var result = await MT4.AccountStopoutMode();

            Log($"MT4.AccountStopoutMode : {result}");
        }

        #endregion
    }
}
