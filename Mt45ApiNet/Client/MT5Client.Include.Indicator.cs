using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// Include指标相关方法 - IncludeIndicatorCommand
    /// </summary>
    public partial class MT5Client
    {
        #region IncludeIndicator - 通用命令

        public async Task<bool> IncludeIndicatorRelease(int indicatorIndex)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorIndex", indicatorIndex } };
            var response = await SendCommand<FuncResult<object>>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.IndicatorRelease.ToInt(), cmdParams);
            return response?.RetVal ?? false;
        }

        public async Task<bool> IncludeIndicatorRefresh(int indicatorIndex)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorIndex", indicatorIndex } };
            var response = await SendCommand<FuncResult<object>>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Refresh.ToInt(), cmdParams);
            return response?.RetVal ?? false;
        }

        #endregion

        #region IncludeIndicator - 趋势指标 (Trend)

        //--- ADX
        public async Task<IncludeIndicatorCreateResult?> IncludeADXCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.ADX_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeADXMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.ADX_Main, indicatorIndex, index);

        public async Task<double?> IncludeADXPlus(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.ADX_Plus, indicatorIndex, index);

        public async Task<double?> IncludeADXMinus(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.ADX_Minus, indicatorIndex, index);

        //--- ADXWilder
        public async Task<IncludeIndicatorCreateResult?> IncludeADXWilderCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.ADXWilder_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeADXWilderMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.ADXWilder_Main, indicatorIndex, index);

        public async Task<double?> IncludeADXWilderPlus(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.ADXWilder_Plus, indicatorIndex, index);

        public async Task<double?> IncludeADXWilderMinus(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.ADXWilder_Minus, indicatorIndex, index);

        //--- Bands
        public async Task<IncludeIndicatorCreateResult?> IncludeBandsCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, double deviation, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "Deviation", deviation }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Bands_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeBandsBase(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Bands_Base, indicatorIndex, index);

        public async Task<double?> IncludeBandsUpper(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Bands_Upper, indicatorIndex, index);

        public async Task<double?> IncludeBandsLower(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Bands_Lower, indicatorIndex, index);

        //--- Envelopes
        public async Task<IncludeIndicatorCreateResult?> IncludeEnvelopesCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_MA_METHOD maMethod, int applied, double deviation)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "MaMethod", (int)maMethod }, { "Applied", applied }, { "Deviation", deviation } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Envelopes_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeEnvelopesUpper(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Envelopes_Upper, indicatorIndex, index);

        public async Task<double?> IncludeEnvelopesLower(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Envelopes_Lower, indicatorIndex, index);

        //--- Ichimoku
        public async Task<IncludeIndicatorCreateResult?> IncludeIchimokuCreate(string symbol, ENUM_TIMEFRAMES period, int tenkanSen, int kijunSen, int senkouSpanB)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "TenkanSen", tenkanSen }, { "KijunSen", kijunSen }, { "SenkouSpanB", senkouSpanB } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Ichimoku_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeIchimokuTenkanSen(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Ichimoku_TenkanSen, indicatorIndex, index);

        public async Task<double?> IncludeIchimokuKijunSen(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Ichimoku_KijunSen, indicatorIndex, index);

        public async Task<double?> IncludeIchimokuSenkouSpanA(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Ichimoku_SenkouSpanA, indicatorIndex, index);

        public async Task<double?> IncludeIchimokuSenkouSpanB(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Ichimoku_SenkouSpanB, indicatorIndex, index);

        public async Task<double?> IncludeIchimokuChinkouSpan(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Ichimoku_ChinkouSpan, indicatorIndex, index);

        //--- MA
        public async Task<IncludeIndicatorCreateResult?> IncludeMACreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_MA_METHOD maMethod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "MaMethod", (int)maMethod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.MA_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeMAMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.MA_Main, indicatorIndex, index);

        //--- SAR
        public async Task<IncludeIndicatorCreateResult?> IncludeSARCreate(string symbol, ENUM_TIMEFRAMES period, double step, double maximum)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "Step", step }, { "Maximum", maximum } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.SAR_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeSARMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.SAR_Main, indicatorIndex, index);

        //--- StdDev
        public async Task<IncludeIndicatorCreateResult?> IncludeStdDevCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int maShift, ENUM_MA_METHOD maMethod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "MaShift", maShift }, { "MaMethod", (int)maMethod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.StdDev_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeStdDevMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.StdDev_Main, indicatorIndex, index);

        //--- DEMA
        public async Task<IncludeIndicatorCreateResult?> IncludeDEMACreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int indShift, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "IndShift", indShift }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.DEMA_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeDEMAMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.DEMA_Main, indicatorIndex, index);

        //--- TEMA
        public async Task<IncludeIndicatorCreateResult?> IncludeTEMACreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int indShift, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "IndShift", indShift }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.TEMA_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeTEMAMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.TEMA_Main, indicatorIndex, index);

        //--- FrAMA
        public async Task<IncludeIndicatorCreateResult?> IncludeFrAMACreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int indShift, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "IndShift", indShift }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.FrAMA_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeFrAMAMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.FrAMA_Main, indicatorIndex, index);

        //--- AMA
        public async Task<IncludeIndicatorCreateResult?> IncludeAMACreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int fastEmaPeriod, int slowEmaPeriod, int indShift, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "FastEmaPeriod", fastEmaPeriod }, { "SlowEmaPeriod", slowEmaPeriod }, { "IndShift", indShift }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.AMA_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeAMAMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.AMA_Main, indicatorIndex, index);

        //--- VIDyA
        public async Task<IncludeIndicatorCreateResult?> IncludeVIDyACreate(string symbol, ENUM_TIMEFRAMES period, int cmoPeriod, int emaPeriod, int indShift, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "CmoPeriod", cmoPeriod }, { "EmaPeriod", emaPeriod }, { "IndShift", indShift }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.VIDyA_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeVIDyAMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.VIDyA_Main, indicatorIndex, index);

        #endregion

        #region IncludeIndicator - 振荡指标 (Oscillators)

        //--- ATR
        public async Task<IncludeIndicatorCreateResult?> IncludeATRCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.ATR_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeATRMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.ATR_Main, indicatorIndex, index);

        //--- BearsPower
        public async Task<IncludeIndicatorCreateResult?> IncludeBearsPowerCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.BearsPower_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeBearsPowerMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.BearsPower_Main, indicatorIndex, index);

        //--- BullsPower
        public async Task<IncludeIndicatorCreateResult?> IncludeBullsPowerCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.BullsPower_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeBullsPowerMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.BullsPower_Main, indicatorIndex, index);

        //--- CCI
        public async Task<IncludeIndicatorCreateResult?> IncludeCCICreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.CCI_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeCCIMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.CCI_Main, indicatorIndex, index);

        //--- Chaikin
        public async Task<IncludeIndicatorCreateResult?> IncludeChaikinCreate(string symbol, ENUM_TIMEFRAMES period, int fastMaPeriod, int slowMaPeriod, ENUM_MA_METHOD maMethod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "FastMaPeriod", fastMaPeriod }, { "SlowMaPeriod", slowMaPeriod }, { "MaMethod", (int)maMethod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Chaikin_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeChaikinMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Chaikin_Main, indicatorIndex, index);

        //--- DeMarker
        public async Task<IncludeIndicatorCreateResult?> IncludeDeMarkerCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.DeMarker_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeDeMarkerMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.DeMarker_Main, indicatorIndex, index);

        //--- Force
        public async Task<IncludeIndicatorCreateResult?> IncludeForceCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, ENUM_MA_METHOD maMethod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "MaMethod", (int)maMethod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Force_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeForceMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Force_Main, indicatorIndex, index);

        //--- MACD
        public async Task<IncludeIndicatorCreateResult?> IncludeMACDCreate(string symbol, ENUM_TIMEFRAMES period, int fastEmaPeriod, int slowEmaPeriod, int signalPeriod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "FastEmaPeriod", fastEmaPeriod }, { "SlowEmaPeriod", slowEmaPeriod }, { "SignalPeriod", signalPeriod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.MACD_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeMACDMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.MACD_Main, indicatorIndex, index);

        public async Task<double?> IncludeMACDSignal(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.MACD_Signal, indicatorIndex, index);

        //--- Momentum
        public async Task<IncludeIndicatorCreateResult?> IncludeMomentumCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Momentum_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeMomentumMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Momentum_Main, indicatorIndex, index);

        //--- OsMA
        public async Task<IncludeIndicatorCreateResult?> IncludeOsMACreate(string symbol, ENUM_TIMEFRAMES period, int fastEmaPeriod, int slowEmaPeriod, int signalPeriod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "FastEmaPeriod", fastEmaPeriod }, { "SlowEmaPeriod", slowEmaPeriod }, { "SignalPeriod", signalPeriod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.OsMA_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeOsMAMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.OsMA_Main, indicatorIndex, index);

        //--- RSI
        public async Task<IncludeIndicatorCreateResult?> IncludeRSICreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.RSI_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeRSIMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.RSI_Main, indicatorIndex, index);

        //--- RVI
        public async Task<IncludeIndicatorCreateResult?> IncludeRVICreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.RVI_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeRVIMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.RVI_Main, indicatorIndex, index);

        public async Task<double?> IncludeRVISignal(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.RVI_Signal, indicatorIndex, index);

        //--- Stochastic
        public async Task<IncludeIndicatorCreateResult?> IncludeStochasticCreate(string symbol, ENUM_TIMEFRAMES period, int kperiod, int dperiod, int slowing, ENUM_MA_METHOD maMethod, int priceField)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "Kperiod", kperiod }, { "Dperiod", dperiod }, { "Slowing", slowing }, { "MaMethod", (int)maMethod }, { "PriceField", priceField } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Stochastic_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeStochasticMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Stochastic_Main, indicatorIndex, index);

        public async Task<double?> IncludeStochasticSignal(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Stochastic_Signal, indicatorIndex, index);

        //--- WPR
        public async Task<IncludeIndicatorCreateResult?> IncludeWPRCreate(string symbol, ENUM_TIMEFRAMES period, int calcPeriod)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "CalcPeriod", calcPeriod } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.WPR_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeWPRMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.WPR_Main, indicatorIndex, index);

        //--- TriX
        public async Task<IncludeIndicatorCreateResult?> IncludeTriXCreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.TriX_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeTriXMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.TriX_Main, indicatorIndex, index);

        #endregion

        #region IncludeIndicator - 比尔威廉姆斯指标 (Bill Williams)

        //--- AC
        public async Task<IncludeIndicatorCreateResult?> IncludeACCreate(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.AC_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeACMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.AC_Main, indicatorIndex, index);

        //--- Alligator
        public async Task<IncludeIndicatorCreateResult?> IncludeAlligatorCreate(string symbol, ENUM_TIMEFRAMES period, int jawPeriod, int jawShift, int teethPeriod, int teethShift, int lipsPeriod, int lipsShift, ENUM_MA_METHOD maMethod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "JawPeriod", jawPeriod }, { "JawShift", jawShift }, { "TeethPeriod", teethPeriod }, { "TeethShift", teethShift }, { "LipsPeriod", lipsPeriod }, { "LipsShift", lipsShift }, { "MaMethod", (int)maMethod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Alligator_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeAlligatorJaw(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Alligator_Jaw, indicatorIndex, index);

        public async Task<double?> IncludeAlligatorTeeth(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Alligator_Teeth, indicatorIndex, index);

        public async Task<double?> IncludeAlligatorLips(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Alligator_Lips, indicatorIndex, index);

        //--- AO
        public async Task<IncludeIndicatorCreateResult?> IncludeAOCreate(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.AO_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeAOMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.AO_Main, indicatorIndex, index);

        //--- Fractals
        public async Task<IncludeIndicatorCreateResult?> IncludeFractalsCreate(string symbol, ENUM_TIMEFRAMES period)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Fractals_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeFractalsUpper(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Fractals_Upper, indicatorIndex, index);

        public async Task<double?> IncludeFractalsLower(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Fractals_Lower, indicatorIndex, index);

        //--- Gator
        public async Task<IncludeIndicatorCreateResult?> IncludeGatorCreate(string symbol, ENUM_TIMEFRAMES period, int jawPeriod, int jawShift, int teethPeriod, int teethShift, int lipsPeriod, int lipsShift, ENUM_MA_METHOD maMethod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "JawPeriod", jawPeriod }, { "JawShift", jawShift }, { "TeethPeriod", teethPeriod }, { "TeethShift", teethShift }, { "LipsPeriod", lipsPeriod }, { "LipsShift", lipsShift }, { "MaMethod", (int)maMethod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Gator_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeGatorUpper(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Gator_Upper, indicatorIndex, index);

        public async Task<double?> IncludeGatorLower(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Gator_Lower, indicatorIndex, index);

        //--- BWMFI
        public async Task<IncludeIndicatorCreateResult?> IncludeBWMFICreate(string symbol, ENUM_TIMEFRAMES period, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.BWMFI_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeBWMFIMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.BWMFI_Main, indicatorIndex, index);

        #endregion

        #region IncludeIndicator - 成交量指标 (Volumes)

        //--- AD
        public async Task<IncludeIndicatorCreateResult?> IncludeADCreate(string symbol, ENUM_TIMEFRAMES period, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.AD_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeADMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.AD_Main, indicatorIndex, index);

        //--- MFI
        public async Task<IncludeIndicatorCreateResult?> IncludeMFICreate(string symbol, ENUM_TIMEFRAMES period, int maPeriod, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "MaPeriod", maPeriod }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.MFI_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeMFIMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.MFI_Main, indicatorIndex, index);

        //--- OBV
        public async Task<IncludeIndicatorCreateResult?> IncludeOBVCreate(string symbol, ENUM_TIMEFRAMES period, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.OBV_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeOBVMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.OBV_Main, indicatorIndex, index);

        //--- Volumes
        public async Task<IncludeIndicatorCreateResult?> IncludeVolumesCreate(string symbol, ENUM_TIMEFRAMES period, int applied)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol }, { "Period", (int)period }, { "Applied", applied } };
            return await SendCommand<IncludeIndicatorCreateResult>(MessageType5.IncludeIndicator, IncludeIndicatorCommand.Volumes_Create.ToInt(), cmdParams);
        }

        public async Task<double?> IncludeVolumesMain(int indicatorIndex, int index) => await GetIndicatorData(IncludeIndicatorCommand.Volumes_Main, indicatorIndex, index);

        #endregion

        #region IncludeIndicator - 私有辅助方法

        private async Task<double?> GetIndicatorData(IncludeIndicatorCommand command, int indicatorIndex, int index)
        {
            Dictionary<string, object> cmdParams = new() { { "IndicatorIndex", indicatorIndex }, { "Index", index } };
            var response = await SendCommand<IncludeIndicatorDataResult>(MessageType5.IncludeIndicator, command.ToInt(), cmdParams);
            return response?.Value;
        }

        #endregion
    }
}
