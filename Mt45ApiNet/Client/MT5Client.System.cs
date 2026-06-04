using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 系统命令相关方法 - SysCommand
    /// </summary>
    public partial class MT5Client
    {
        #region System

        public async Task<int> GetLastError()
        {
            return await SendCommand<int>((int)MessageType5.Sys, (int)SysCommand.GetLastError);
        }

        public async Task<bool> ResetLastError()
        {
            return await SendCommand<bool>((int)MessageType5.Sys, (int)SysCommand.ResetLastError);
        }

        public async Task<bool> Print(string message)
        {
            Dictionary<string, object> cmdParams = new() { { "PrintMsg", message ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Sys, (int)SysCommand.Print, cmdParams);
        }

        public async Task Alert(string message)
        {
            Dictionary<string, object> cmdParams = new() { { "Message", message ?? string.Empty } };
            _ = await SendCommand<object>((int)MessageType5.Sys, (int)SysCommand.Alert, cmdParams);
        }

        public async Task<DateTime> TimeCurrent()
        {
            var response = await SendCommand<long>((int)MessageType5.Sys, (int)SysCommand.TimeCurrent);
            return MtTimeConverter.ConvertToTime(response);
        }

        public async Task<DateTime> TimeTradeServer()
        {
            var response = await SendCommand<long>((int)MessageType5.Sys, (int)SysCommand.TimeTradeServer);
            return MtTimeConverter.ConvertToTime(response);
        }

        public async Task<DateTime> TimeLocal()
        {
            var response = await SendCommand<long>((int)MessageType5.Sys, (int)SysCommand.TimeLocal);
            return MtTimeConverter.ConvertToTime(response);
        }

        public async Task<DateTime> TimeGMT()
        {
            var response = await SendCommand<long>((int)MessageType5.Sys, (int)SysCommand.TimeGMT);
            return MtTimeConverter.ConvertToTime(response);
        }

        public async Task<string?> TerminalInfoString(ENUM_TERMINAL_INFO_STRING propertyId)
        {
            Dictionary<string, int> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<string>((int)MessageType5.Sys, (int)SysCommand.TerminalInfoString, cmdParams);
        }

        public async Task<int> TerminalInfoInteger(ENUM_TERMINAL_INFO_INTEGER propertyId)
        {
            Dictionary<string, int> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<int>((int)MessageType5.Sys, (int)SysCommand.TerminalInfoInteger, cmdParams);
        }

        public async Task<double> TerminalInfoDouble(ENUM_TERMINAL_INFO_DOUBLE propertyId)
        {
            Dictionary<string, int> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<double>((int)MessageType5.Sys, (int)SysCommand.TerminalInfoDouble, cmdParams);
        }

        public async Task<bool> GlobalVariableCheck(string name)
        {
            Dictionary<string, string> cmdParams = new() { { "Name", name ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableCheck, cmdParams);
        }

        public async Task<DateTime> GlobalVariableTime(string name)
        {
            Dictionary<string, string> cmdParams = new() { { "Name", name ?? string.Empty } };
            var res = await SendCommand<long>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableTime, cmdParams);
            return MtTimeConverter.ConvertToTime(res);
        }

        public async Task<bool> GlobalVariableDel(string name)
        {
            Dictionary<string, string> cmdParams = new() { { "Name", name ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableDel, cmdParams);
        }

        public async Task<double> GlobalVariableGet(string name)
        {
            Dictionary<string, string> cmdParams = new() { { "Name", name ?? string.Empty } };
            return await SendCommand<double>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableGet, cmdParams);
        }

        public async Task<string?> GlobalVariableName(int index)
        {
            Dictionary<string, int> cmdParams = new() { { "Index", index } };
            return await SendCommand<string>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableName, cmdParams);
        }

        public async Task<DateTime> GlobalVariableSet(string name, double value)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name ?? string.Empty }, { "Value", value } };
            var res = await SendCommand<long>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableSet, cmdParams);
            return MtTimeConverter.ConvertToTime(res);
        }

        public async Task GlobalVariablesFlush()
        {
            _ = await SendCommand<object>((int)MessageType5.Sys, (int)SysCommand.GlobalVariablesFlush);
        }

        public async Task<bool> GlobalVariableTemp(string name)
        {
            Dictionary<string, string> cmdParams = new() { { "Name", name ?? string.Empty } };
            return await SendCommand<bool>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableTemp, cmdParams);
        }

        public async Task<bool> GlobalVariableSetOnCondition(string name, double value, double checkValue)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name ?? string.Empty },
                { "Value", value }, { "CheckValue", checkValue } };
            return await SendCommand<bool>((int)MessageType5.Sys, (int)SysCommand.GlobalVariableSetOnCondition, cmdParams);
        }

        public async Task<int> GlobalVariablesDeleteAll(string prefixName = "", DateTime? limitData = null)
        {
            Dictionary<string, object> cmdParams = new() { { "PrefixName", prefixName ?? string.Empty },
                { "LimitData", MtTimeConverter.ConvertToMtTime(limitData) } };
            return await SendCommand<int>((int)MessageType5.Sys, (int)SysCommand.GlobalVariablesDeleteAll, cmdParams);
        }

        public async Task<int> GlobalVariablesTotal()
        {
            return await SendCommand<int>((int)MessageType5.Sys, (int)SysCommand.GlobalVariablesTotal);
        }

        #endregion
    }
}
