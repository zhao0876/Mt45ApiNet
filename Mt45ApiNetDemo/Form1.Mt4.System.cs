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
        #region System
        private async void button_GetLastError_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.GetLastError();
            Log($"MT4.GetLastError: {result}");
        }

        private async void button_IsConnected_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsConnected();
            Log($"MT4.IsConnected: {result}");
        }

        private async void button_IsDemo_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsDemo();
            Log($"MT4.IsDemo: {result}");
        }

        private async void button_IsDllsAllowed_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsDllsAllowed();
            Log($"MT4.IsDllsAllowed: {result}");
        }

        private async void button_IsExpertEnabled_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsExpertEnabled();
            Log($"MT4.IsExpertEnabled: {result}");
        }

        private async void button_IsLibrariesAllowed_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsLibrariesAllowed();
            Log($"MT4.IsLibrariesAllowed: {result}");
        }

        private async void button_IsOptimization_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsOptimization();
            Log($"MT4.IsOptimization: {result}");
        }

        private async void button_IsStopped_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsStopped();
            Log($"MT4.IsStopped: {result}");
        }

        private async void button_IsTesting_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsTesting();
            Log($"MT4.IsTesting: {result}");
        }

        private async void button_IsTradeAllowed_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsTradeAllowed();
            Log($"MT4.IsTradeAllowed: {result}");
        }

        private async void button_IsTradeContextBusy_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsTradeContextBusy();
            Log($"MT4.IsTradeContextBusy: {result}");
        }

        private async void button_IsVisualMode_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.IsVisualMode();
            Log($"MT4.IsVisualMode: {result}");
        }

        private async void button_UninitializeReason_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.UninitializeReason();
            Log($"MT4.UninitializeReason: {result}");
        }

        private async void button_ErrorDescription_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var errorCodeStr = comboBox_ErrorDescription.Text;
            if (string.IsNullOrEmpty(errorCodeStr))
            {
                Log("select error code first");
                return;
            }



            if (!int.TryParse(errorCodeStr.Split("-").First(), out var errorCode))
            {
                Log("wrong error code");
                return;
            }
            var result = await MT4.ErrorDescription(errorCode);
            Log($"MT4.ErrorDescription({errorCodeStr}): {result}");
        }

        private async void button_TerminalCompany_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.TerminalCompany();
            Log($"MT4.TerminalCompany: {result}");
        }

        private async void button_TerminalName_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.TerminalName();
            Log($"MT4.TerminalName: {result}");
        }

        private async void button_TerminalPath_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.TerminalPath();
            Log($"MT4.TerminalPath: {result}");
        }

        private async void button_TerminalInfoString_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var propIdStr = comboBox_TerminalInfoString.Text;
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
            var result = await MT4.TerminalInfoString((ENUM_TERMINAL_INFO_STRING)propId);
            Log($"MT4.TerminalInfoString({propIdStr}): {result}");
        }

        private async void button_TerminalInfoInteger_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var propIdStr = comboBox_TerminalInfoInteger.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select TerminalInfoInteger mode first");
                return;
            }
            if (!Enum.TryParse(typeof(EnumTerminalInfoInteger), propIdStr, out var propId))
            {
                Log("wrong TerminalInfoInteger mode");
                return;
            }
            var result = await MT4.TerminalInfoInteger((EnumTerminalInfoInteger)propId);
            Log($"MT4.TerminalInfoInteger({propIdStr}): {result}");
        }

        private async void button_TerminalInfoDouble_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var propIdStr = comboBox_TerminalInfoDouble.Text;
            if (string.IsNullOrEmpty(propIdStr))
            {
                Log("select TerminalInfoDouble mode first");
                return;
            }
            if (!Enum.TryParse(typeof(EnumTerminalInfoDouble), propIdStr, out var propId))
            {
                Log("wrong TerminalInfoDouble mode");
                return;
            }
            var result = await MT4.TerminalInfoDouble((EnumTerminalInfoDouble)propId);
            Log($"MT4.TerminalInfoDouble({propIdStr}): {result}");
        }

        private async void button_GetTickCount_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.GetTickCount();
            Log($"MT4.GetTickCount: {result}");
        }

        private async void button_SendFTP_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var path = textBox_SendFTP_Path.Text;
            var address = textBox_SendFTP_Address.Text;
            if (string.IsNullOrEmpty(path))
            {
                Log("input path and ftp_address first");
                return;
            }

            if (string.IsNullOrEmpty(address))
            {
                var result = await MT4.SendFTP(path);
                Log($"MT4.SendFTP: {result}");
            }
            else
            {
                var result = await MT4.SendFTPA(path, address);
                Log($"MT4.SendFTP: {result}");
            }




        }

        private async void button_SendMail_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var subject = textBox_SendMail_Subject.Text;
            var body = textBox_SendMail_Body.Text;
            if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(body))
            {
                Log("input subject and body first");
                return;
            }
            var result = await MT4.SendMail(subject, body);
            Log($"MT4.SendMail: {result}");
        }

        private async void button_Sleep_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_Sleep_Milliseconds.Text, out var milliseconds) || milliseconds <= 0)
            {
                Log("input valid milliseconds first");
                return;
            }
            await MT4.Sleep(milliseconds);
            Log($"MT4.Sleep: completed");
        }

        private async void button_Day_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.Day();
            Log($"MT4.Day: {result}");
        }

        private async void button_DayOfWeek_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.DayOfWeek();
            Log($"MT4.DayOfWeek: {result}");
        }

        private async void button_DayOfYear_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.DayOfYear();
            Log($"MT4.DayOfYear: {result}");
        }

        private async void button_Hour_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.Hour();
            Log($"MT4.Hour: {result}");
        }

        private async void button_Minute_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.Minute();
            Log($"MT4.Minute: {result}");
        }

        private async void button_Month_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.Month();
            Log($"MT4.Month: {result}");
        }

        private async void button_Seconds_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.Seconds();
            Log($"MT4.Seconds: {result}");
        }

        private async void button_TimeCurrent_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.TimeCurrent();

            dateTimePicker_TimeParam.Value = result;
            Log($"MT4.TimeCurrent: {result}");
        }

        private async void button_TimeDay_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeDay(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeDay: {result}");
        }

        private async void button_TimeDayOfWeek_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeDayOfWeek(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeDayOfWeek: {result}");
        }

        private async void button_TimeDayOfYear_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeDayOfYear(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeDayOfYear: {result}");
        }

        private async void button_TimeHour_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeHour(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeHour: {result}");
        }

        private async void button_TimeLocal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.TimeLocal();
            dateTimePicker_TimeParam.Value = result;
            Log($"MT4.TimeLocal: {result}");
        }

        private async void button_TimeMinute_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeMinute(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeMinute: {result}");
        }

        private async void button_TimeMonth_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeMonth(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeMonth: {result}");
        }

        private async void button_TimeSeconds_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeSeconds(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeSeconds: {result}");
        }

        private async void button_TimeYear_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.TimeYear(dateTimePicker_TimeParam.Value);
            Log($"MT4.TimeYear: {result}");
        }

        private async void button_Year_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;

            var result = await MT4.Year(dateTimePicker_TimeParam.Value);
            Log($"MT4.Year: {result}");
        }

        private async void button_TimeGMT_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.TimeGMT();
            dateTimePicker_TimeParam.Value = result;
            Log($"MT4.TimeGMT: {result}");
        }

        private async void button_GlobalVariableCheck_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_GlobalVariableName.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT4.GlobalVariableCheck(name);
            Log($"MT4.GlobalVariableCheck({name}): {result}");
        }

        private async void button_GlobalVariableDel_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_GlobalVariableName.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT4.GlobalVariableDel(name);
            Log($"MT4.GlobalVariableDel({name}): {result}");
        }

        private async void button_GlobalVariableGet_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var name = textBox_GlobalVariableName.Text;
            if (string.IsNullOrEmpty(name))
            {
                Log("input global variable name first");
                return;
            }
            var result = await MT4.GlobalVariableGet(name);
            Log($"MT4.GlobalVariableGet({name}): {result}");
        }

        private async void button_GlobalVariableName_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            if (!int.TryParse(textBox_GlobalVariableIndex.Text, out var index))
            {
                Log("input index first");
                return;
            }
            var result = await MT4.GlobalVariableName(index);
            Log($"MT4.GlobalVariableName({index}): {result}");
        }

        private async void button_GlobalVariableSet_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var text = textBox_GlobalVariableName.Text;

            if (!double.TryParse(textBox_GlobalVariableValue.Text, out var value))
            {
                Log("GlobalVariable Value must be double");
                return;
            }

            var result = await MT4.GlobalVariableSet(text, value);
            Log($"MT4.GlobalVariableSet({text}, {value}): {result}");
        }

        private async void button_GlobalVariableSetOnCondition_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var text = textBox_GlobalVariableName.Text;


            if (!double.TryParse(textBox_GlobalVariableValue.Text, out var value))
            {
                Log("GlobalVariable Value must be double");
                return;
            }

            if (!double.TryParse(textBox_GlobalVariableCehckValue.Text, out var checkValue))
            {
                Log("GlobalVariable Value must be double");
                return;
            }

            var result = await MT4.GlobalVariableSetOnCondition(text, value, checkValue);
            Log($"MT4.GlobalVariableSetOnCondition({text}, {value}, {checkValue}): {result}");
        }

        private async void button_GlobalVariablesDeleteAll_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var prefix = textBox_GlobalVariableName.Text;
            var result = await MT4.GlobalVariablesDeleteAll(prefix);
            Log($"MT4.GlobalVariablesDeleteAll({prefix}): {result}");
        }

        private async void button_GlobalVariablesTotal_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.GlobalVariablesTotal();
            Log($"MT4.GlobalVariablesTotal: {result}");
        }

        private async void button_RefreshRates_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var result = await MT4.RefreshRates();
            Log($"MT4.RefreshRates: {result}");
        }


        private async void button_Print_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var message = textBox_Print.Text;
            if (string.IsNullOrEmpty(message))
            {
                Log("input message first");
                return;
            }
            await MT4.Print(message);
            Log($"MT4.Print: {message}");
        }
        #endregion
    }
}
