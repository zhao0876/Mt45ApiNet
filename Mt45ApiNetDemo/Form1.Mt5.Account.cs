using Mt45ApiNet;
using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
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

        private async void button_AccountInfoString5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_AccountInfoString5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select AccountInfoString mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ACCOUNT_INFO_STRING), propIdStr, out var propId))
            {
                Log("wrong AccountInfoString mode");
                return;
            }
            var result = await MT5.AccountInfoString((ENUM_ACCOUNT_INFO_STRING)propId);
            Log($"MT5.AccountInfoString({propIdStr}): {result}");
        }

        private async void button_AccountInfoInteger5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_AccountInfoInteger5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select AccountInfoInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ACCOUNT_INFO_INTEGER), propIdStr, out var propId))
            {
                Log("wrong AccountInfoInteger mode");
                return;
            }
            var result = await MT5.AccountInfoInteger((ENUM_ACCOUNT_INFO_INTEGER)propId);
            Log($"MT5.AccountInfoInteger({propIdStr}): {result}");
        }

        private async void button_AccountInfoDouble5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_AccountInfoDouble5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select AccountInfoDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_ACCOUNT_INFO_DOUBLE), propIdStr, out var propId))
            {
                Log("wrong AccountInfoDouble mode");
                return;
            }
            var result = await MT5.AccountInfoDouble((ENUM_ACCOUNT_INFO_DOUBLE)propId);
            Log($"MT5.AccountInfoDouble({propIdStr}): {result}");
        }

        #endregion
    }
}