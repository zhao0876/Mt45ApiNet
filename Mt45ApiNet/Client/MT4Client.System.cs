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
    /// 系统相关方法（IsXXX, TerminalXXX, GlobalVariableXXX, DateTime函数等）
    /// </summary>
    public partial class MT4Client
    {
        #region Checkup

        ///<summary>
        ///Returns the contents of the system variable _LastError.
        ///After the function call, the contents of _LastError are reset.
        ///</summary>
        ///<returns>
        ///Returns the value of the last error that occurred during the execution of an mql4 program.
        ///</returns>
        public async Task<int> GetLastError()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.GetLastError.ToInt());
        }

        ///<summary>
        ///Checks connection between client terminal and server.
        ///</summary>
        ///<returns>
        ///It returns true if connection to the server was successfully established, otherwise, it returns false.
        ///</returns>
        public async Task<bool> IsConnected()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsConnected.ToInt());
        }

        ///<summary>
        ///Checks if the Expert Advisor runs on a demo account.
        ///</summary>
        ///<returns>
        ///Returns true if the Expert Advisor runs on a demo account, otherwise returns false.
        ///</returns>
        public async Task<bool> IsDemo()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsDemo.ToInt());
        }

        ///<summary>
        ///Checks if the DLL function call is allowed for the Expert Advisor.
        ///</summary>
        ///<returns>
        ///Returns true if the DLL function call is allowed for the Expert Advisor, otherwise returns false.
        ///</returns>
        public async Task<bool> IsDllsAllowed()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsDllsAllowed.ToInt());
        }

        ///<summary>
        ///Checks if Expert Advisors are enabled for running.
        ///</summary>
        ///<returns>
        ///Returns true if Expert Advisors are enabled for running, otherwise returns false.
        ///</returns>
        public async Task<bool> IsExpertEnabled()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsExpertEnabled.ToInt());
        }

        ///<summary>
        ///Checks if the Expert Advisor can call library function.
        ///</summary>
        ///<returns>
        ///Returns true if the Expert Advisor can call library function, otherwise returns false.
        ///</returns>
        public async Task<bool> IsLibrariesAllowed()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsLibrariesAllowed.ToInt());
        }

        ///<summary>
        ///Checks if Expert Advisor runs in the Strategy Tester optimization mode.
        ///</summary>
        ///<returns>
        ///Returns true if Expert Advisor runs in the Strategy Tester optimization mode, otherwise returns false.
        ///</returns>
        public async Task<bool> IsOptimization()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsOptimization.ToInt());
        }

        ///<summary>
        ///Checks the forced shutdown of an mql4 program.
        ///</summary>
        ///<returns>
        ///Returns true, if the _StopFlag system variable contains a value other than 0. 
        ///A nonzero value is written into _StopFlag, if a mql4 program has been commanded to complete its operation. 
        ///In this case, you must immediately terminate the program, otherwise the program will be completed 
        ///forcibly from the outside after 3 seconds.
        ///</returns>
        public async Task<bool> IsStopped()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsStopped.ToInt());
        }

        ///<summary>
        ///Checks if the Expert Advisor runs in the testing mode.
        ///</summary>
        ///<returns>
        ///Returns true if the Expert Advisor runs in the testing mode, otherwise returns false.
        ///</returns>
        public async Task<bool> IsTesting()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsTesting.ToInt());
        }

        ///<summary>
        ///Checks if the Expert Advisor is allowed to trade and trading context is not busy.
        ///</summary>
        ///<returns>
        ///Returns true if the Expert Advisor is allowed to trade and trading context is not busy, otherwise returns false.
        ///</returns>
        public async Task<bool> IsTradeAllowed()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsTradeAllowed.ToInt());
        }

        ///<summary>
        ///Returns the information about trade context.
        ///</summary>
        ///<returns>
        ///Returns true if a thread for trading is occupied by another Expert Advisor, otherwise returns false.
        ///</returns>
        public async Task<bool> IsTradeContextBusy()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsTradeContextBusy.ToInt());
        }

        ///<summary>
        ///Checks if the Expert Advisor is tested in visual mode.
        ///</summary>
        ///<returns>
        ///Returns true if the Expert Advisor is tested with checked "Visual Mode" button, otherwise returns false.
        ///</returns>
        public async Task<bool> IsVisualMode()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.IsVisualMode.ToInt());
        }

        ///<summary>
        ///Returns the code of a reason for deinitialization.
        ///</summary>
        ///<returns>
        ///Returns the value of _UninitReason which is formed before OnDeinit() is called. 
        ///Value depends on the reasons that led to deinitialization.
        ///</returns>
        public async Task<int> UninitializeReason()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.UninitializeReason.ToInt());
        }

        ///<summary>
        ///Print the error description.
        ///</summary>
        public async Task<string?> ErrorDescription(int errorCode)
        {
            Dictionary<string, object> cmdParams = new() { { "ErrorCode", errorCode } };
            return await SendCommand<string>(MessageType.Sys, SysCommand.ErrorDescription.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the value of a corresponding property of the mql4 program environment. 
        ///</summary>
        ///<param name="propertyId">Identifier of a property. Can be one of the values of the ENUM_TERMINAL_INFO_STRING enumeration.</param>
        ///<returns>
        ///Value of string type.
        ///</returns>
        public async Task<string?> TerminalInfoString(ENUM_TERMINAL_INFO_STRING propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<string>(MessageType.Sys, SysCommand.TerminalInfoString.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the value of a corresponding property of the mql4 program environment.
        ///</summary>
        ///<param name="propertyId">Identifier of a property. Can be one of the values of the ENUM_TERMINAL_INFO_INTEGER enumeration.</param>
        ///<returns>
        ///Value of int type.
        ///</returns>
        public async Task<int> TerminalInfoInteger(EnumTerminalInfoInteger propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TerminalInfoInteger.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the value of a corresponding property of the mql4 program environment.
        ///</summary>
        ///<param name="propertyId">Identifier of a property. Can be one of the values of the ENUM_TERMINAL_INFO_DOUBLE enumeration.</param>
        ///<returns>
        ///Value of double type.
        ///</returns>
        public async Task<double> TerminalInfoDouble(EnumTerminalInfoDouble propertyId)
        {
            Dictionary<string, object> cmdParams = new() { { "PropertyId", (int)propertyId } };
            return await SendCommand<double>(MessageType.Sys, SysCommand.TerminalInfoDouble.ToInt(), cmdParams);
        }

        ///<summary>
        ///Returns the name of company owning the client terminal.
        ///</summary>
        ///<returns>
        ///The name of company owning the client terminal.
        ///</returns>
        public async Task<string?> TerminalCompany()
        {
            return await SendCommand<string>(MessageType.Sys, SysCommand.TerminalCompany.ToInt());
        }

        ///<summary>
        ///Returns client terminal name.
        ///</summary>
        ///<returns>
        ///Client terminal name.
        ///</returns>
        public async Task<string?> TerminalName()
        {
            return await SendCommand<string>(MessageType.Sys, SysCommand.TerminalName.ToInt());
        }

        ///<summary>
        ///Returns the directory, from which the client terminal was launched.
        ///</summary>
        ///<returns>
        ///The directory, from which the client terminal was launched.
        ///</returns>
        public async Task<string?> TerminalPath()
        {
            return await SendCommand<string>(MessageType.Sys, SysCommand.TerminalPath.ToInt());
        }

        #endregion

        #region Common Function

        public async Task<int> GetTickCount()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.GetTickCount.ToInt());
        }

        public async Task Print(string msg)
        {
            Dictionary<string, object> cmdParams = new() { { "Msg", msg } };
            await SendCommand<object>(MessageType.Sys, SysCommand.Print.ToInt(), cmdParams);
        }

        public async Task<bool> SendFTP(string filename)
        {
            Dictionary<string, object> cmdParams = new() { { "Filename", filename } };
            return await SendCommand<bool>(MessageType.Sys, SysCommand.SendFTP.ToInt(), cmdParams);
        }

        public async Task<bool> SendFTPA(string filename, string ftpPath)
        {
            Dictionary<string, object> cmdParams = new() { { "Filename", filename },
                { "FtpPath", ftpPath } };
            return await SendCommand<bool>(MessageType.Sys, SysCommand.SendFTPA.ToInt(), cmdParams);
        }

        public async Task<bool> SendMail(string subject, string someText)
        {
            Dictionary<string, object> cmdParams = new() { { "Subject", subject },
                { "SomeText", someText } };
            return await SendCommand<bool>(MessageType.Sys, SysCommand.SendMail.ToInt(), cmdParams);
        }

        public async Task Sleep(int milliseconds)
        {
            Dictionary<string, object> cmdParams = new() { { "Milliseconds", milliseconds } };
            await SendCommand<object>(MessageType.Sys, SysCommand.Sleep.ToInt(), cmdParams);
        }

        public async Task<bool> RefreshRates()
        {
            return await SendCommand<bool>(MessageType.Sys, SysCommand.RefreshRates.ToInt(), null);
        }

        #endregion

        #region Date and Time Functions

        public async Task<int> Day()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.Day.ToInt());
        }

        public async Task<int> DayOfWeek()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.DayOfWeek.ToInt());
        }

        public async Task<int> DayOfYear()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.DayOfYear.ToInt());
        }

        public async Task<int> Hour()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.Hour.ToInt());
        }

        public async Task<int> Minute()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.Minute.ToInt());
        }

        public async Task<int> Month()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.Month.ToInt());
        }

        public async Task<int> Seconds()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.Seconds.ToInt());
        }

        public async Task<DateTime> TimeCurrent()
        {
            var commandResponse = await SendCommand<int>(MessageType.Sys, SysCommand.TimeCurrent.ToInt());
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<DateTime> TimeGMT()
        {
            var commandResponse = await SendCommand<int>(MessageType.Sys, SysCommand.TimeGMT.ToInt());
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<int> TimeDay(DateTime date)
        {
            Dictionary<string, object> cmdParams = new() { { "Date", MtTimeConverter.ConvertToMtTime(date) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeDay.ToInt(), cmdParams);
        }

        public async Task<int> TimeDayOfWeek(DateTime date)
        {
            Dictionary<string, object> cmdParams = new() { { "Date", MtTimeConverter.ConvertToMtTime(date) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeDayOfWeek.ToInt(), cmdParams);
        }

        public async Task<int> TimeDayOfYear(DateTime date)
        {
            Dictionary<string, object> cmdParams = new() { { "Date", MtTimeConverter.ConvertToMtTime(date) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeDayOfYear.ToInt(), cmdParams);
        }

        public async Task<int> TimeHour(DateTime time)
        {
            Dictionary<string, object> cmdParams = new() { { "Time", MtTimeConverter.ConvertToMtTime(time) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeHour.ToInt(), cmdParams);
        }

        public async Task<DateTime> TimeLocal()
        {
            var commandResponse = await SendCommand<int>(MessageType.Sys, SysCommand.TimeLocal.ToInt());
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<int> TimeMinute(DateTime time)
        {
            Dictionary<string, object> cmdParams = new() { { "Time", MtTimeConverter.ConvertToMtTime(time) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeMinute.ToInt(), cmdParams);
        }

        public async Task<int> TimeMonth(DateTime time)
        {
            Dictionary<string, object> cmdParams = new() { { "Time", MtTimeConverter.ConvertToMtTime(time) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeMonth.ToInt(), cmdParams);
        }

        public async Task<int> TimeSeconds(DateTime time)
        {
            Dictionary<string, object> cmdParams = new() { { "Time", MtTimeConverter.ConvertToMtTime(time) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeSeconds.ToInt(), cmdParams);
        }

        public async Task<int> TimeYear(DateTime time)
        {
            Dictionary<string, object> cmdParams = new() { { "Time", MtTimeConverter.ConvertToMtTime(time) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.TimeYear.ToInt(), cmdParams);
        }

        public async Task<int> Year(DateTime time)
        {
            Dictionary<string, object> cmdParams = new() { { "Time", MtTimeConverter.ConvertToMtTime(time) } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.Year.ToInt(), cmdParams);
        }

        #endregion

        #region Global Variables Functions
        public async Task<bool> GlobalVariableCheck(string name)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name } };
            return await SendCommand<bool>(MessageType.Sys, SysCommand.GlobalVariableCheck.ToInt(), cmdParams);
        }

        public async Task<bool> GlobalVariableDel(string name)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name } };
            return await SendCommand<bool>(MessageType.Sys, SysCommand.GlobalVariableDel.ToInt(), cmdParams);
        }

        public async Task<double> GlobalVariableGet(string name)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name } };
            return await SendCommand<double>(MessageType.Sys, SysCommand.GlobalVariableGet.ToInt(), cmdParams);
        }

        public async Task<string?> GlobalVariableName(int index)
        {
            Dictionary<string, object> cmdParams = new() { { "Index", index } };
            return await SendCommand<string>(MessageType.Sys, SysCommand.GlobalVariableName.ToInt(), cmdParams);
        }

        public async Task<DateTime> GlobalVariableSet(string name, double value)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name }, { "Value", value } };
            var commandResponse = await SendCommand<int>(MessageType.Sys, SysCommand.GlobalVariableSet.ToInt(), cmdParams);
            return MtTimeConverter.ConvertToTime(commandResponse);
        }

        public async Task<bool> GlobalVariableSetOnCondition(string name, double value, double checkValue)
        {
            Dictionary<string, object> cmdParams = new() { { "Name", name }, { "Value", value },
                { "CheckValue", checkValue } };
            return await SendCommand<bool>(MessageType.Sys, SysCommand.GlobalVariableSetOnCondition.ToInt(), cmdParams);
        }

        public async Task<int> GlobalVariablesDeleteAll(string prefixName)
        {
            Dictionary<string, object> cmdParams = new() { { "PrefixName", prefixName } };
            return await SendCommand<int>(MessageType.Sys, SysCommand.GlobalVariablesDeleteAll.ToInt(), cmdParams);
        }

        public async Task<int> GlobalVariablesTotal()
        {
            return await SendCommand<int>(MessageType.Sys, SysCommand.GlobalVariablesTotal.ToInt(), null);
        }

        #endregion
    }
}
