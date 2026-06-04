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
        #region System

        private async void button_GetLastError5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.GetLastError();
            Log($"MT5.GetLastError: {result}");
        }

        private async void button_ResetLastError5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            await MT5.ResetLastError();
            Log($"MT5.ResetLastError: completed");
        }

        private async void button_Print5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var message = textBox_Print5.Text;
            if (string.IsNullOrEmpty(message))
            {
                Log("input message first");
                return;
            }
            var result = await MT5.Print(message);
            Log($"MT5.Print: {result}");
        }

        private async void button_Alert5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var message = textBox_Alert5.Text;
            if (string.IsNullOrEmpty(message))
            {
                Log("input message first");
                return;
            }
            await MT5.Alert(message);
            Log($"MT5.Alert: completed");
        }

        private async void button_TimeCurrent5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.TimeCurrent();
            Log($"MT5.TimeCurrent: {result}");
        }

        private async void button_TimeTradeServer5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.TimeTradeServer();
            Log($"MT5.TimeTradeServer: {result}");
        }

        private async void button_TimeLocal5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.TimeLocal();
            Log($"MT5.TimeLocal: {result}");
        }

        private async void button_TimeGMT5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.TimeGMT();
            Log($"MT5.TimeGMT: {result}");
        }

        private async void button_TerminalInfoString5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_TerminalInfoString5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select TerminalInfoString mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_TERMINAL_INFO_STRING), propIdStr, out var propId))
            {
                Log("wrong TerminalInfoString mode");
                return;
            }
            var result = await MT5.TerminalInfoString((ENUM_TERMINAL_INFO_STRING)propId);
            Log($"MT5.TerminalInfoString({propIdStr}): {result}");
        }

        private async void button_TerminalInfoInteger5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_TerminalInfoInteger5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select TerminalInfoInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_TERMINAL_INFO_INTEGER), propIdStr, out var propId))
            {
                Log("wrong TerminalInfoInteger mode");
                return;
            }
            var result = await MT5.TerminalInfoInteger((ENUM_TERMINAL_INFO_INTEGER)propId);
            Log($"MT5.TerminalInfoInteger({propIdStr}): {result}");
        }

        private async void button_TerminalInfoDouble5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var propIdStr = comboBox_TerminalInfoDouble5.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select TerminalInfoDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(ENUM_TERMINAL_INFO_DOUBLE), propIdStr, out var propId))
            {
                Log("wrong TerminalInfoDouble mode");
                return;
            }
            var result = await MT5.TerminalInfoDouble((ENUM_TERMINAL_INFO_DOUBLE)propId);
            Log($".TerminalInfoDouble({propIdStr}): {result}");
        }

        private async void button_GlobalVariableCheck5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var name = textBox_GlobalVariableName5.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT5.GlobalVariableCheck(name);
            Log($"MT5.GlobalVariableCheck({name}): {result}");
        }

        private async void button_GlobalVariableTime5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var name = textBox_GlobalVariableName5.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT5.GlobalVariableTime(name);
            Log($"MT5.GlobalVariableTime({name}): {result}");
        }

        private async void button_GlobalVariableDel5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var name = textBox_GlobalVariableName5.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT5.GlobalVariableDel(name);
            Log($"MT5.GlobalVariableDel({name}): {result}");
        }

        private async void button_GlobalVariableGet5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var name = textBox_GlobalVariableName5.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT5.GlobalVariableGet(name);
            Log($"MT5.GlobalVariableGet({name}): {result}");
        }

        private async void button_GlobalVariableName5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (!int.TryParse(textBox_GlobalVariableIndex5.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT5.GlobalVariableName(index);
            Log($"MT5.GlobalVariableName({index}): {result}");
        }

        private async void button_GlobalVariableSet5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var name = textBox_GlobalVariableName5.Text;

            if (!double.TryParse(textBox_GlobalVariableValue5.Text, out var value))
            {
                Log("GlobalVariable Value must be double");
                return;
            }

            var result = await MT5.GlobalVariableSet(name, value);
            Log($"MT5.GlobalVariableSet({name}, {value}): {result}");
        }

        private async void button_GlobalVariablesFlush5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            await MT5.GlobalVariablesFlush();
            Log($"MT5.GlobalVariablesFlush: completed");
        }

        private async void button_GlobalVariableTemp5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var name = textBox_GlobalVariableName5.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT5.GlobalVariableTemp(name);
            Log($"MT5.GlobalVariableTemp({name}): {result}");
        }

        private async void button_GlobalVariableSetOnCondition5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var name = textBox_GlobalVariableName5.Text;

            if (!double.TryParse(textBox_GlobalVariableValue5.Text, out var value))
            {
                Log("GlobalVariable Value must be double");
                return;
            }

            if (!double.TryParse(textBox_GlobalVariableCheckValue5.Text, out var checkValue))
            {
                Log("GlobalVariable CheckValue must be double");
                return;
            }

            var result = await MT5.GlobalVariableSetOnCondition(name, value, checkValue);
            Log($"MT5.GlobalVariableSetOnCondition({name}, {value}, {checkValue}): {result}");
        }

        private async void button_GlobalVariablesDeleteAll5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var prefix = textBox_GlobalVariableName5.Text;
            var result = await MT5.GlobalVariablesDeleteAll(prefix);
            Log($"MT5.GlobalVariablesDeleteAll({prefix}): {result}");
        }

        private async void button_GlobalVariablesTotal5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var result = await MT5.GlobalVariablesTotal();
            Log($"MT5.GlobalVariablesTotal: {result}");
        }

        #endregion
    }
}