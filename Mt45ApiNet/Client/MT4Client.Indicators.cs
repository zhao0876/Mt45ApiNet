using Mt45ApiNet.MtApi4;
using Mt45ApiNet.MtApi4.MtProtocol.ICustomRequest;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 技术指标相关方法
    /// </summary>
    public partial class MT4Client
    {
        #region Technical Indicators
        public async Task<double> iAC(string symbol, ENUM_TIMEFRAMES timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", (int)timeframe }, { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iAC.ToInt(), cmdParams);
        }

        public async Task<double> iAD(string symbol, int timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iAD.ToInt(), cmdParams);
        }

        public async Task<double> iAlligator(string symbol, int timeframe, int jawPeriod, int jawShift, int teethPeriod, int teethShift, int lipsPeriod, int lipsShift, int maMethod, int appliedPrice, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "JawPeriod", jawPeriod },
                { "JawShift", jawShift }, { "TeethPeriod", teethPeriod },
                { "TeethShift", teethShift }, { "LipsPeriod", lipsPeriod },
                { "LipsShift", lipsShift }, { "MaMethod", maMethod },
                { "AppliedPrice", appliedPrice }, { "Mode", mode },
                { "Shift", shift } };

            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iAlligator.ToInt(), cmdParams);
        }

        public async Task<double> iADX(string symbol, int timeframe, int period, int appliedPrice, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "AppliedPrice", appliedPrice }, { "Mode", mode },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iADX.ToInt(), cmdParams);
        }

        public async Task<double> iATR(string symbol, int timeframe, int period, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },  { "Period", period },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iATR.ToInt(), cmdParams);
        }

        public async Task<double> iAO(string symbol, int timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iAO.ToInt(), cmdParams);
        }

        public async Task<double> iBearsPower(string symbol, int timeframe, int period, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iBearsPower.ToInt(), cmdParams);
        }

        public async Task<double> iBands(string symbol, int timeframe, int period, int deviation, int bandsShift, int appliedPrice, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "Deviation", deviation }, { "BandsShift", bandsShift },
                { "AppliedPrice", appliedPrice }, { "Mode", mode },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iBands.ToInt(), cmdParams);
        }

        public async Task<double> iBandsOnArray(double[] array, int total, int period, int deviation, int bandsShift, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Total", total },
                { "Period", period }, { "Deviation", deviation },
                { "BandsShift", bandsShift }, { "Mode", mode },
                { "Data", array ?? [] },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iBandsOnArray.ToInt(), cmdParams);
        }

        public async Task<double> iBullsPower(string symbol, int timeframe, int period, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { {  "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iBullsPower.ToInt(), cmdParams);
        }

        public async Task<double> iCCI(string symbol, int timeframe, int period, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { {  "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iCCI.ToInt(), cmdParams);
        }

        public async Task<double> iCCIOnArray(double[] array, int total, int period, int shift)
        {
            Dictionary<string, object> cmdParams = new() { {  "Total", total },
                { "Period", period },
                { "Data", array ?? [] },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iCCIOnArray.ToInt(), cmdParams);
        }

        public async Task<double> iCustom(string symbol, int timeframe, string name, int[] parameters, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Name", name }, { "Mode", mode },
                { "Shift", shift }, { "ParamsType", (int)ParametersType.Int },
                { "Params", new ArrayList(parameters) } };

            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iCustom.ToInt(), cmdParams);
        }

        public async Task<double> iCustom(string symbol, int timeframe, string name, double[] parameters, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Name", name }, { "Mode", mode },
                { "Shift", shift }, { "ParamsType", (int)ParametersType.Double },
                { "Params", new ArrayList(parameters) } };

            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iCustom.ToInt(), cmdParams);
        }

        public async Task<double> iCustom(string symbol, int timeframe, string name, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Name", name }, { "Mode", mode },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iCustom.ToInt(), cmdParams);
        }

        public async Task<double> iDeMarker(string symbol, int timeframe, int period, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iDeMarker.ToInt(), cmdParams);
        }

        public async Task<double> iEnvelopes(string symbol, int timeframe, int maPeriod, int maMethod, int maShift, int appliedPrice, double deviation, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "MaPeriod", maPeriod },
                { "MaMethod", maMethod }, { "MaShift", maShift },
                { "AppliedPrice", appliedPrice }, { "Deviation", deviation },
                { "Mode", mode }, { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iEnvelopes.ToInt(), cmdParams);
        }

        public async Task<double> iEnvelopesOnArray(double[] array, int total, int maPeriod, int maMethod, int maShift, double deviation, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Total", total },
                { "MaPeriod", maPeriod }, { "MaMethod", maMethod },
                { "MaShift", maShift }, { "Deviation", deviation },
                { "Mode", mode }, { "Shift", shift },
                { "Data", array ?? [] } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iEnvelopesOnArray.ToInt(), cmdParams);
        }

        public async Task<double> iForce(string symbol, int timeframe, int period, int maMethod, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "MaMethod", maMethod }, { "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iForce.ToInt(), cmdParams);
        }

        public async Task<double> iFractals(string symbol, int timeframe, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Mode", mode },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iFractals.ToInt(), cmdParams);
        }

        public async Task<double> iGator(string symbol, int timeframe, int jawPeriod, int jawShift, int teethPeriod, int teethShift, int lipsPeriod, int lipsShift, int maMethod, int appliedPrice, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "JawPeriod", jawPeriod },
                { "JawShift", jawShift }, { "TeethPeriod", teethPeriod },
                { "TeethShift", teethShift }, { "LipsPeriod", lipsPeriod },
                { "LipsShift", lipsShift }, { "MaMethod", maMethod },
                { "AppliedPrice", appliedPrice },
                { "Mode", mode }, { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iGator.ToInt(), cmdParams);
        }

        public async Task<double> iIchimoku(string symbol, int timeframe, int tenkanSen, int kijunSen, int senkouSpanB, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "TenkanSen", tenkanSen },
                { "KijunSen", kijunSen },
                { "SenkouSpanB", senkouSpanB },
                { "Mode", mode }, { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iIchimoku.ToInt(), cmdParams);
        }

        public async Task<double> iBWMFI(string symbol, int timeframe, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iBWMFI.ToInt(), cmdParams);
        }

        public async Task<double> iMomentum(string symbol, int timeframe, int period, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "AppliedPrice", appliedPrice }, { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iMomentum.ToInt(), cmdParams);
        }

        public async Task<double> iMomentumOnArray(double[] array, int total, int period, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Total", total },
                { "Period", period },
                { "Shift", shift }, { "Data", array ?? [] } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iMomentumOnArray.ToInt(), cmdParams);
        }

        public async Task<double> iMFI(string symbol, int timeframe, int period, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iMFI.ToInt(), cmdParams);
        }

        public async Task<double> iMA(string symbol, int timeframe, int period, int maShift, int maMethod, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe }, { "Period", period },
                { "MaShift", maShift },
                { "MaMethod", maMethod },
                {  "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iMA.ToInt(), cmdParams);
        }

        public async Task<double> iMAOnArray(double[] array, int total, int period, int maShift, int maMethod, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Total", total },
                { "Period", period },
                { "MaShift", maShift },
                { "MaMethod", maMethod },
                { "Shift", shift },
                { "Data", array ?? [] } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iMAOnArray.ToInt(), cmdParams);
        }

        public async Task<double> iOsMA(string symbol, int timeframe, int fastEmaPeriod, int slowEmaPeriod, int signalPeriod, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "FastEmaPeriod", fastEmaPeriod },
                { "SlowEmaPeriod", slowEmaPeriod },
                { "SignalPeriod", signalPeriod },
                {  "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iOsMA.ToInt(), cmdParams);
        }

        public async Task<double> iMACD(string symbol, int timeframe, int fastEmaPeriod, int slowEmaPeriod, int signalPeriod, int appliedPrice, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "FastEmaPeriod", fastEmaPeriod },
                { "SlowEmaPeriod", slowEmaPeriod },
                { "SignalPeriod", signalPeriod },
                { "AppliedPrice", appliedPrice },
                { "Mode", mode },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iMACD.ToInt(), cmdParams);
        }

        public async Task<double> iOBV(string symbol, int timeframe, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iOBV.ToInt(), cmdParams);
        }

        public async Task<double> iSAR(string symbol, int timeframe, double step, double maximum, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "Step", step },
                { "Maximum", maximum },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iSAR.ToInt(), cmdParams);
        }

        public async Task<double> iRSI(string symbol, int timeframe, int period, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "Period", period },
                { "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iRSI.ToInt(), cmdParams);
        }

        public async Task<double> iRSIOnArray(double[] array, int total, int period, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Total", total },
                { "Period", period },
                { "Shift", shift },
                { "Data", array ?? [] } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iMomentumOnArray.ToInt(), cmdParams);
        }

        public async Task<double> iRVI(string symbol, int timeframe, int period, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "Period", period },
                { "Mode", mode },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iRVI.ToInt(), cmdParams);
        }

        public async Task<double> iStdDev(string symbol, int timeframe, int maPeriod, int maShift, int maMethod, int appliedPrice, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "MaPeriod", maPeriod },
                { "MaShift", maShift },
                { "MaMethod", maMethod },
                { "AppliedPrice", appliedPrice },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iStdDev.ToInt(), cmdParams);
        }

        public async Task<double> iStdDevOnArray(double[] array, int total, int maPeriod, int maShift, int maMethod, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Total", total },
                { "MaPeriod", maPeriod },
                { "MaShift", maShift },
                { "MaMethod", maMethod },
                { "Shift", shift },
                { "Data", array ?? [] } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iStdDevOnArray.ToInt(), cmdParams);
        }

        public async Task<double> iStochastic(string symbol, int timeframe, int pKperiod, int pDperiod, int slowing, int method, int priceField, int mode, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "Kperiod", pKperiod },
                { "Dperiod", pDperiod },
                { "Slowing", slowing },
                { "Method", method },
                { "PriceField", priceField },
                { "Mode", mode },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iStochastic.ToInt(), cmdParams);
        }

        public async Task<double> iWPR(string symbol, int timeframe, int period, int shift)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol },
                { "Timeframe", timeframe },
                { "Period", period },
                { "Shift", shift } };
            return await SendCommand<double>(MessageType.Indicators, IndicatorsCommand.iWPR.ToInt(), cmdParams);
        }
        #endregion
    }
}
