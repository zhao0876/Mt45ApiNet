using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 指标相关方法 - IndicatorsCommand
    /// </summary>
    public partial class MT5Client
    {
        #region 指标

        public async Task<int> IndicatorCreate(string? symbol, ENUM_TIMEFRAMES period, ENUM_INDICATOR indicatorType, List<Mt5MqlParam>? parameters = null)
        {
            Dictionary<string, object> cmdParams = new() { { "Period", (int)period }, { "IndicatorType", (int)indicatorType } };
            if (symbol != null)
                cmdParams["Symbol"] = symbol;
            if (parameters != null)
                cmdParams["Parameters"] = parameters;
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.IndicatorCreate.ToInt(), cmdParams);
        }

        public async Task<bool> IndicatorRelease(int indicatorHandle)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorHandle", indicatorHandle } };
            return await SendCommand<bool>((int)MessageType5.Indicators, IndicatorsCommand.IndicatorRelease.ToInt(), cmdParams);
        }

        public async Task<(int Count, double[] Buffer)> CopyBuffer(int indicatorHandle, int bufferNum, int startPos, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorHandle", indicatorHandle },
                { "BufferNum", bufferNum }, { "StartPos", startPos }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Indicators, IndicatorsCommand.CopyBuffer.ToInt(), cmdParams);
            var buffer = response?.ToArray() ?? [];
            return (response?.Count ?? 0, buffer);
        }

        public async Task<(int Count, double[] Buffer)> CopyBuffer(int indicatorHandle, int bufferNum, DateTime startTime, int count)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorHandle", indicatorHandle },
                { "BufferNum", bufferNum }, { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) }, { "Count", count } };
            var response = await SendCommand<List<double>>((int)MessageType5.Indicators, IndicatorsCommand.CopyBuffer1.ToInt(), cmdParams);
            var buffer = response?.ToArray() ?? [];
            return (response?.Count ?? 0, buffer);
        }

        public async Task<(int Count, double[] Buffer)> CopyBufferByTime(int indicatorHandle, int bufferNum, DateTime startTime, DateTime stopTime)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorHandle", indicatorHandle },
                { "BufferNum", bufferNum }, { "StartTime", MtTimeConverter.ConvertToMtTime(startTime) },
                 { "StopTime", MtTimeConverter.ConvertToMtTime(stopTime) } };
            var response = await SendCommand<List<double>>((int)MessageType5.Indicators, IndicatorsCommand.CopyBuffer2.ToInt(), cmdParams);
            var buffer = response?.ToArray() ?? [];
            return (response?.Count ?? 0, buffer);
        }

        public async Task<int> iAC(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iAC.ToInt(), cmdParams);
        }

        public async Task<int> iAD(string symbol, ENUM_TIMEFRAMES period, ENUM_APPLIED_VOLUME appliedVolume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "AppliedVolume", (int)appliedVolume } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iAD.ToInt(), cmdParams);
        }

        public async Task<int> iADX(string symbol, ENUM_TIMEFRAMES period, int adxPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "AdxPeriod", adxPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iADX.ToInt(), cmdParams);
        }

        public async Task<int> iADXWilder(string symbol, ENUM_TIMEFRAMES period, int adxPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "AdxPeriod", adxPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iADXWilder.ToInt(), cmdParams);
        }

        public async Task<int> iAlligator(string symbol, ENUM_TIMEFRAMES period, int jawPeriod, int jawShift, int teethPeriod,
            int teethShift, int lipsPeriod, int lipsShift, ENUM_MA_METHOD maMethod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "JawPeriod", jawPeriod }, { "JawShift", jawShift }, { "TeethPeriod", teethPeriod },
                { "TeethShift", teethShift }, { "LipsPeriod", lipsPeriod }, { "LipsShift", lipsShift },
                { "MaMethod", (int)maMethod }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iAlligator.ToInt(), cmdParams);
        }

        public async Task<int> iAMA(string symbol, ENUM_TIMEFRAMES period, int amaPeriod, int fastMaPeriod, int slowMaPeriod, int amaShift, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "AmaPeriod", amaPeriod }, { "FastMaPeriod", fastMaPeriod }, { "SlowMaPeriod", slowMaPeriod },
                { "AmaShift", amaShift }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iAMA.ToInt(), cmdParams);
        }

        public async Task<int> iAO(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iAO.ToInt(), cmdParams);
        }

        public async Task<int> iATR(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iATR.ToInt(), cmdParams);
        }

        public async Task<int> iBearsPower(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iBearsPower.ToInt(), cmdParams);
        }

        public async Task<int> iBands(string symbol, ENUM_TIMEFRAMES period, int bandsPeriod, int bandsShift, double deviation, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "BandsPeriod", bandsPeriod }, { "BandsShift", bandsShift }, { "Deviation", deviation },
                { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iBands.ToInt(), cmdParams);
        }

        public async Task<int> iBullsPower(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iBullsPower.ToInt(), cmdParams);
        }

        public async Task<int> iCCI(string symbol, ENUM_TIMEFRAMES period, int maPeriod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iCCI.ToInt(), cmdParams);
        }

        public async Task<int> iChaikin(string symbol, ENUM_TIMEFRAMES period, int fastMaPeriod, int slowMaPeriod, ENUM_MA_METHOD maMethod, ENUM_APPLIED_VOLUME appliedVolume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "FastMaPeriod", fastMaPeriod }, { "SlowMaPeriod", slowMaPeriod },
                { "MaMethod", (int)maMethod }, { "AppliedVolume", (int)appliedVolume } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iChaikin.ToInt(), cmdParams);
        }

        public async Task<int> iCustom(string symbol, ENUM_TIMEFRAMES period, string name, double[] parameters)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "Name", name ?? string.Empty },
                { "Parameters", parameters }, { "ParamsType", 0 } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iCustom.ToInt(), cmdParams);
        }

        public async Task<int> iCustom(string symbol, ENUM_TIMEFRAMES period, string name, int[] parameters)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "Name", name ?? string.Empty }, { "Parameters", parameters },
                { "ParamsType", 1 } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iCustom.ToInt(), cmdParams);
        }

        public async Task<int> iDEMA(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iDEMA.ToInt(), cmdParams);
        }

        public async Task<int> iDeMarker(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iDeMarker.ToInt(), cmdParams);
        }

        public async Task<int> iEnvelopes(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_MA_METHOD maMethod, ENUM_APPLIED_PRICE appliedPrice, double deviation)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "MaMethod", (int)maMethod },
                { "AppliedPrice", (int)appliedPrice }, { "Deviation", deviation } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iEnvelopes.ToInt(), cmdParams);
        }

        public async Task<int> iForce(string symbol, ENUM_TIMEFRAMES period, int maPeriod, ENUM_MA_METHOD maMethod, ENUM_APPLIED_VOLUME appliedVolume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "MaMethod", (int)maMethod }, { "AppliedVolume", (int)appliedVolume } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iForce.ToInt(), cmdParams);
        }

        public async Task<int> iFractals(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iFractals.ToInt(), cmdParams);
        }

        public async Task<int> iFrAMA(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iFrAMA.ToInt(), cmdParams);
        }

        public async Task<int> iGator(string symbol, ENUM_TIMEFRAMES period, int jawPeriod, int jawShift, int teethPeriod,
            int teethShift, int lipsPeriod, int lipsShift, ENUM_MA_METHOD maMethod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "JawPeriod", jawPeriod }, { "JawShift", jawShift }, { "TeethPeriod", teethPeriod },
                { "TeethShift", teethShift }, { "LipsPeriod", lipsPeriod }, { "LipsShift", lipsShift },
                { "MaMethod", (int)maMethod }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iGator.ToInt(), cmdParams);
        }

        public async Task<int> iIchimoku(string symbol, ENUM_TIMEFRAMES period, int tenkanSen, int kijunSen, int senkouSpanB)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "TenkanSen", tenkanSen }, { "KijunSen", kijunSen }, { "SenkouSpanB", senkouSpanB } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iIchimoku.ToInt(), cmdParams);
        }

        public async Task<int> iBWMFI(string symbol, ENUM_TIMEFRAMES period, ENUM_APPLIED_VOLUME appliedVolume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "AppliedVolume", (int)appliedVolume } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iBWMFI.ToInt(), cmdParams);
        }

        public async Task<int> iMomentum(string symbol, ENUM_TIMEFRAMES period, int momPeriod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MomPeriod", momPeriod }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iMomentum.ToInt(), cmdParams);
        }

        public async Task<int> iMFI(string symbol, ENUM_TIMEFRAMES period, int maPeriod, ENUM_APPLIED_VOLUME appliedVolume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "AppliedVolume", (int)appliedVolume } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iMFI.ToInt(), cmdParams);
        }

        public async Task<int> iMA(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_MA_METHOD maMethod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "MaMethod", (int)maMethod }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iMA.ToInt(), cmdParams);
        }

        public async Task<int> iOsMA(string symbol, ENUM_TIMEFRAMES period, int fastEmaPeriod, int slowEmaPeriod, int signalPeriod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "FastEmaPeriod", fastEmaPeriod }, { "SlowEmaPeriod", slowEmaPeriod }, { "SignalPeriod", signalPeriod },
                { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iOsMA.ToInt(), cmdParams);
        }

        public async Task<int> iMACD(string symbol, ENUM_TIMEFRAMES period, int fastEmaPeriod, int slowEmaPeriod, int signalPeriod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "FastEmaPeriod", fastEmaPeriod }, { "SlowEmaPeriod", slowEmaPeriod }, { "SignalPeriod", signalPeriod },
                { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iMACD.ToInt(), cmdParams);
        }

        public async Task<int> iOBV(string symbol, ENUM_TIMEFRAMES period, ENUM_APPLIED_VOLUME appliedVolume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "AppliedVolume", (int)appliedVolume } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iOBV.ToInt(), cmdParams);
        }

        public async Task<int> iSAR(string symbol, ENUM_TIMEFRAMES period, double step, double maximum)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "Step", step }, { "Maximum", maximum } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iSAR.ToInt(), cmdParams);
        }

        public async Task<int> iRSI(string symbol, ENUM_TIMEFRAMES period, int maPeriod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iRSI.ToInt(), cmdParams);
        }

        public async Task<int> iRVI(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iRVI.ToInt(), cmdParams);
        }

        public async Task<int> iStdDev(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_MA_METHOD maMethod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "MaMethod", (int)maMethod },
                { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iStdDev.ToInt(), cmdParams);
        }

        public async Task<int> iStochastic(string symbol, ENUM_TIMEFRAMES period, int Kperiod, int Dperiod, int slowing, ENUM_MA_METHOD maMethod, ENUM_STO_PRICE priceField)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "Kperiod", Kperiod }, { "Dperiod", Dperiod }, { "Slowing", slowing },
                { "MaMethod", (int)maMethod }, { "PriceField", (int)priceField } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iStochastic.ToInt(), cmdParams);
        }

        public async Task<int> iTEMA(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iTEMA.ToInt(), cmdParams);
        }

        public async Task<int> iTriX(string symbol, ENUM_TIMEFRAMES period, int maPeriod, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "MaPeriod", maPeriod }, { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iTriX.ToInt(), cmdParams);
        }

        public async Task<int> iWPR(string symbol, ENUM_TIMEFRAMES period, int calcPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "CalcPeriod", calcPeriod } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iWPR.ToInt(), cmdParams);
        }

        public async Task<int> iVIDyA(string symbol, ENUM_TIMEFRAMES period, int cmoPeriod, int emaPeriod, int maShift, ENUM_APPLIED_PRICE appliedPrice)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty }, { "Period", (int)period },
                { "CmoPeriod", cmoPeriod }, { "EmaPeriod", emaPeriod }, { "MaShift", maShift },
                { "AppliedPrice", (int)appliedPrice } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iVIDyA.ToInt(), cmdParams);
        }

        public async Task<int> iVolumes(string symbol, ENUM_TIMEFRAMES period, ENUM_APPLIED_VOLUME appliedVolume)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol ?? string.Empty },
                { "Period", (int)period }, { "AppliedVolume", (int)appliedVolume } };
            return await SendCommand<int>((int)MessageType5.Indicators, IndicatorsCommand.iVolumes.ToInt(), cmdParams);
        }

        #endregion
    }
}
