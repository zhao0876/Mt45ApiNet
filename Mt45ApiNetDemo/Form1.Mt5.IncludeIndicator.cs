using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;

namespace Mt45ApiNetDemo
{
    partial class Form1
    {
        private string GetIncludeIndSymbol()
        {
            var symbol = textBox_IncludeInd_Symbol5.Text;
            if (string.IsNullOrEmpty(symbol)) { Log("input symbol first"); return null; }
            return symbol;
        }

        private ENUM_TIMEFRAMES GetIncludeIndPeriod()
        {
            var periodStr = comboBox_IncludeInd_Period5.Text;
            if (string.IsNullOrEmpty(periodStr)) return ENUM_TIMEFRAMES.PERIOD_CURRENT;
            if (Enum.TryParse(typeof(ENUM_TIMEFRAMES), periodStr, out var period)) return (ENUM_TIMEFRAMES)period;
            return ENUM_TIMEFRAMES.PERIOD_CURRENT;
        }

        private int GetIncludeIndInt(TextBox tb, int defaultVal = 0)
        {
            if (!string.IsNullOrEmpty(tb.Text) && int.TryParse(tb.Text, out var val)) return val;
            return defaultVal;
        }

        private double GetIncludeIndDouble(TextBox tb, double defaultVal = 0)
        {
            if (!string.IsNullOrEmpty(tb.Text) && double.TryParse(tb.Text, out var val)) return val;
            return defaultVal;
        }

        private ENUM_MA_METHOD GetIncludeIndMaMethod()
        {
            var str = comboBox_IncludeInd_MaMethod5.Text;
            if (!string.IsNullOrEmpty(str) && Enum.TryParse(typeof(ENUM_MA_METHOD), str, out var val)) return (ENUM_MA_METHOD)val;
            return ENUM_MA_METHOD.MODE_SMA;
        }

        private void LogCreateResult(string name, IncludeIndicatorCreateResult? result)
        {
            if (result != null)
                Log($"MT5.{name}: RetVal={result.RetVal}, Index={result.Index}, Handle={result.Handle}");
            else
                Log($"MT5.{name}: failed");
        }

        private async void button_IncludeInd_Release5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var idx = GetIncludeIndInt(textBox_IncludeInd_IndicatorIndex5);
            var result = await MT5.IncludeIndicatorRelease(idx);
            Log($"MT5.IncludeIndicatorRelease({idx}): {result}");
        }

        private async void button_IncludeInd_Refresh5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var idx = GetIncludeIndInt(textBox_IncludeInd_IndicatorIndex5);
            var result = await MT5.IncludeIndicatorRefresh(idx);
            Log($"MT5.IncludeIndicatorRefresh({idx}): {result}");
        }

        private async void button_IncludeInd_GetData5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var dataLine = comboBox_IncludeInd_DataLine5.Text;
            if (string.IsNullOrEmpty(dataLine)) { Log("select data line first"); return; }
            var indIdx = GetIncludeIndInt(textBox_IncludeInd_IndicatorIndex5);
            var idx = GetIncludeIndInt(textBox_IncludeInd_Index5);
            double? result = dataLine switch
            {
                "ADX_Main" => await MT5.IncludeADXMain(indIdx, idx),
                "ADX_Plus" => await MT5.IncludeADXPlus(indIdx, idx),
                "ADX_Minus" => await MT5.IncludeADXMinus(indIdx, idx),
                "ADXWilder_Main" => await MT5.IncludeADXWilderMain(indIdx, idx),
                "ADXWilder_Plus" => await MT5.IncludeADXWilderPlus(indIdx, idx),
                "ADXWilder_Minus" => await MT5.IncludeADXWilderMinus(indIdx, idx),
                "Bands_Base" => await MT5.IncludeBandsBase(indIdx, idx),
                "Bands_Upper" => await MT5.IncludeBandsUpper(indIdx, idx),
                "Bands_Lower" => await MT5.IncludeBandsLower(indIdx, idx),
                "Envelopes_Upper" => await MT5.IncludeEnvelopesUpper(indIdx, idx),
                "Envelopes_Lower" => await MT5.IncludeEnvelopesLower(indIdx, idx),
                "Ichimoku_TenkanSen" => await MT5.IncludeIchimokuTenkanSen(indIdx, idx),
                "Ichimoku_KijunSen" => await MT5.IncludeIchimokuKijunSen(indIdx, idx),
                "Ichimoku_SenkouSpanA" => await MT5.IncludeIchimokuSenkouSpanA(indIdx, idx),
                "Ichimoku_SenkouSpanB" => await MT5.IncludeIchimokuSenkouSpanB(indIdx, idx),
                "Ichimoku_ChinkouSpan" => await MT5.IncludeIchimokuChinkouSpan(indIdx, idx),
                "MA_Main" => await MT5.IncludeMAMain(indIdx, idx),
                "SAR_Main" => await MT5.IncludeSARMain(indIdx, idx),
                "StdDev_Main" => await MT5.IncludeStdDevMain(indIdx, idx),
                "DEMA_Main" => await MT5.IncludeDEMAMain(indIdx, idx),
                "TEMA_Main" => await MT5.IncludeTEMAMain(indIdx, idx),
                "FrAMA_Main" => await MT5.IncludeFrAMAMain(indIdx, idx),
                "AMA_Main" => await MT5.IncludeAMAMain(indIdx, idx),
                "VIDyA_Main" => await MT5.IncludeVIDyAMain(indIdx, idx),
                "ATR_Main" => await MT5.IncludeATRMain(indIdx, idx),
                "BearsPower_Main" => await MT5.IncludeBearsPowerMain(indIdx, idx),
                "BullsPower_Main" => await MT5.IncludeBullsPowerMain(indIdx, idx),
                "CCI_Main" => await MT5.IncludeCCIMain(indIdx, idx),
                "Chaikin_Main" => await MT5.IncludeChaikinMain(indIdx, idx),
                "DeMarker_Main" => await MT5.IncludeDeMarkerMain(indIdx, idx),
                "Force_Main" => await MT5.IncludeForceMain(indIdx, idx),
                "MACD_Main" => await MT5.IncludeMACDMain(indIdx, idx),
                "MACD_Signal" => await MT5.IncludeMACDSignal(indIdx, idx),
                "Momentum_Main" => await MT5.IncludeMomentumMain(indIdx, idx),
                "OsMA_Main" => await MT5.IncludeOsMAMain(indIdx, idx),
                "RSI_Main" => await MT5.IncludeRSIMain(indIdx, idx),
                "RVI_Main" => await MT5.IncludeRVIMain(indIdx, idx),
                "RVI_Signal" => await MT5.IncludeRVISignal(indIdx, idx),
                "Stochastic_Main" => await MT5.IncludeStochasticMain(indIdx, idx),
                "Stochastic_Signal" => await MT5.IncludeStochasticSignal(indIdx, idx),
                "WPR_Main" => await MT5.IncludeWPRMain(indIdx, idx),
                "TriX_Main" => await MT5.IncludeTriXMain(indIdx, idx),
                "AC_Main" => await MT5.IncludeACMain(indIdx, idx),
                "Alligator_Jaw" => await MT5.IncludeAlligatorJaw(indIdx, idx),
                "Alligator_Teeth" => await MT5.IncludeAlligatorTeeth(indIdx, idx),
                "Alligator_Lips" => await MT5.IncludeAlligatorLips(indIdx, idx),
                "AO_Main" => await MT5.IncludeAOMain(indIdx, idx),
                "Fractals_Upper" => await MT5.IncludeFractalsUpper(indIdx, idx),
                "Fractals_Lower" => await MT5.IncludeFractalsLower(indIdx, idx),
                "Gator_Upper" => await MT5.IncludeGatorUpper(indIdx, idx),
                "Gator_Lower" => await MT5.IncludeGatorLower(indIdx, idx),
                "BWMFI_Main" => await MT5.IncludeBWMFIMain(indIdx, idx),
                "AD_Main" => await MT5.IncludeADMain(indIdx, idx),
                "MFI_Main" => await MT5.IncludeMFIMain(indIdx, idx),
                "OBV_Main" => await MT5.IncludeOBVMain(indIdx, idx),
                "Volumes_Main" => await MT5.IncludeVolumesMain(indIdx, idx),
                _ => null
            };
            Log($"MT5.GetData({dataLine}, indIdx={indIdx}, idx={idx}): {result}");
        }

        private async void button_IncludeInd_ADX_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var result = await MT5.IncludeADXCreate(symbol, period, maPeriod);
            LogCreateResult("IncludeADXCreate", result);
        }

        private async void button_IncludeInd_ADXWilder_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var result = await MT5.IncludeADXWilderCreate(symbol, period, maPeriod);
            LogCreateResult("IncludeADXWilderCreate", result);
        }

        private async void button_IncludeInd_Bands_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 20);
            var maShift = GetIncludeIndInt(textBox_IncludeInd_MaShift5);
            var deviation = GetIncludeIndDouble(textBox_IncludeInd_Deviation5, 2.0);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeBandsCreate(symbol, period, maPeriod, maShift, deviation, applied);
            LogCreateResult("IncludeBandsCreate", result);
        }

        private async void button_IncludeInd_Envelopes_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 20);
            var maShift = GetIncludeIndInt(textBox_IncludeInd_MaShift5);
            var maMethod = GetIncludeIndMaMethod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var deviation = GetIncludeIndDouble(textBox_IncludeInd_Deviation5, 0.1);
            var result = await MT5.IncludeEnvelopesCreate(symbol, period, maPeriod, maShift, maMethod, applied, deviation);
            LogCreateResult("IncludeEnvelopesCreate", result);
        }

        private async void button_IncludeInd_Ichimoku_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var tenkanSen = GetIncludeIndInt(textBox_IncludeInd_TenkanSen5, 9);
            var kijunSen = GetIncludeIndInt(textBox_IncludeInd_KijunSen5, 26);
            var senkouSpanB = GetIncludeIndInt(textBox_IncludeInd_SenkouSpanB5, 52);
            var result = await MT5.IncludeIchimokuCreate(symbol, period, tenkanSen, kijunSen, senkouSpanB);
            LogCreateResult("IncludeIchimokuCreate", result);
        }

        private async void button_IncludeInd_MA_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var maShift = GetIncludeIndInt(textBox_IncludeInd_MaShift5);
            var maMethod = GetIncludeIndMaMethod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeMACreate(symbol, period, maPeriod, maShift, maMethod, applied);
            LogCreateResult("IncludeMACreate", result);
        }

        private async void button_IncludeInd_SAR_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var step = GetIncludeIndDouble(textBox_IncludeInd_Step5, 0.02);
            var maximum = GetIncludeIndDouble(textBox_IncludeInd_Maximum5, 0.2);
            var result = await MT5.IncludeSARCreate(symbol, period, step, maximum);
            LogCreateResult("IncludeSARCreate", result);
        }

        private async void button_IncludeInd_StdDev_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 20);
            var maShift = GetIncludeIndInt(textBox_IncludeInd_MaShift5);
            var maMethod = GetIncludeIndMaMethod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeStdDevCreate(symbol, period, maPeriod, maShift, maMethod, applied);
            LogCreateResult("IncludeStdDevCreate", result);
        }

        private async void button_IncludeInd_DEMA_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var indShift = GetIncludeIndInt(textBox_IncludeInd_IndShift5);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeDEMACreate(symbol, period, maPeriod, indShift, applied);
            LogCreateResult("IncludeDEMACreate", result);
        }

        private async void button_IncludeInd_TEMA_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var indShift = GetIncludeIndInt(textBox_IncludeInd_IndShift5);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeTEMACreate(symbol, period, maPeriod, indShift, applied);
            LogCreateResult("IncludeTEMACreate", result);
        }

        private async void button_IncludeInd_FrAMA_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var indShift = GetIncludeIndInt(textBox_IncludeInd_IndShift5);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeFrAMACreate(symbol, period, maPeriod, indShift, applied);
            LogCreateResult("IncludeFrAMACreate", result);
        }

        private async void button_IncludeInd_AMA_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var fastEma = GetIncludeIndInt(textBox_IncludeInd_FastEmaPeriod5, 2);
            var slowEma = GetIncludeIndInt(textBox_IncludeInd_SlowEmaPeriod5, 30);
            var indShift = GetIncludeIndInt(textBox_IncludeInd_IndShift5);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeAMACreate(symbol, period, maPeriod, fastEma, slowEma, indShift, applied);
            LogCreateResult("IncludeAMACreate", result);
        }

        private async void button_IncludeInd_VIDyA_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var cmoPeriod = GetIncludeIndInt(textBox_IncludeInd_SlowEmaPeriod5, 9);
            var emaPeriod = GetIncludeIndInt(textBox_IncludeInd_FastEmaPeriod5, 14);
            var indShift = GetIncludeIndInt(textBox_IncludeInd_IndShift5);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeVIDyACreate(symbol, period, cmoPeriod, emaPeriod, indShift, applied);
            LogCreateResult("IncludeVIDyACreate", result);
        }

        private async void button_IncludeInd_ATR_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var result = await MT5.IncludeATRCreate(symbol, period, maPeriod);
            LogCreateResult("IncludeATRCreate", result);
        }

        private async void button_IncludeInd_BearsPower_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 13);
            var result = await MT5.IncludeBearsPowerCreate(symbol, period, maPeriod);
            LogCreateResult("IncludeBearsPowerCreate", result);
        }

        private async void button_IncludeInd_BullsPower_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 13);
            var result = await MT5.IncludeBullsPowerCreate(symbol, period, maPeriod);
            LogCreateResult("IncludeBullsPowerCreate", result);
        }

        private async void button_IncludeInd_CCI_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeCCICreate(symbol, period, maPeriod, applied);
            LogCreateResult("IncludeCCICreate", result);
        }

        private async void button_IncludeInd_Chaikin_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var fastMa = GetIncludeIndInt(textBox_IncludeInd_FastEmaPeriod5, 3);
            var slowMa = GetIncludeIndInt(textBox_IncludeInd_SlowEmaPeriod5, 10);
            var maMethod = GetIncludeIndMaMethod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeChaikinCreate(symbol, period, fastMa, slowMa, maMethod, applied);
            LogCreateResult("IncludeChaikinCreate", result);
        }

        private async void button_IncludeInd_DeMarker_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var result = await MT5.IncludeDeMarkerCreate(symbol, period, maPeriod);
            LogCreateResult("IncludeDeMarkerCreate", result);
        }

        private async void button_IncludeInd_Force_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 13);
            var maMethod = GetIncludeIndMaMethod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeForceCreate(symbol, period, maPeriod, maMethod, applied);
            LogCreateResult("IncludeForceCreate", result);
        }

        private async void button_IncludeInd_MACD_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var fastEma = GetIncludeIndInt(textBox_IncludeInd_FastEmaPeriod5, 12);
            var slowEma = GetIncludeIndInt(textBox_IncludeInd_SlowEmaPeriod5, 26);
            var signal = GetIncludeIndInt(textBox_IncludeInd_SignalPeriod5, 9);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeMACDCreate(symbol, period, fastEma, slowEma, signal, applied);
            LogCreateResult("IncludeMACDCreate", result);
        }

        private async void button_IncludeInd_Momentum_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeMomentumCreate(symbol, period, maPeriod, applied);
            LogCreateResult("IncludeMomentumCreate", result);
        }

        private async void button_IncludeInd_OsMA_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var fastEma = GetIncludeIndInt(textBox_IncludeInd_FastEmaPeriod5, 12);
            var slowEma = GetIncludeIndInt(textBox_IncludeInd_SlowEmaPeriod5, 26);
            var signal = GetIncludeIndInt(textBox_IncludeInd_SignalPeriod5, 9);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeOsMACreate(symbol, period, fastEma, slowEma, signal, applied);
            LogCreateResult("IncludeOsMACreate", result);
        }

        private async void button_IncludeInd_RSI_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeRSICreate(symbol, period, maPeriod, applied);
            LogCreateResult("IncludeRSICreate", result);
        }

        private async void button_IncludeInd_RVI_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var result = await MT5.IncludeRVICreate(symbol, period, maPeriod);
            LogCreateResult("IncludeRVICreate", result);
        }

        private async void button_IncludeInd_Stochastic_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var kperiod = GetIncludeIndInt(textBox_IncludeInd_Kperiod5, 5);
            var dperiod = GetIncludeIndInt(textBox_IncludeInd_Dperiod5, 3);
            var slowing = GetIncludeIndInt(textBox_IncludeInd_Slowing5, 3);
            var maMethod = GetIncludeIndMaMethod();
            var priceField = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeStochasticCreate(symbol, period, kperiod, dperiod, slowing, maMethod, priceField);
            LogCreateResult("IncludeStochasticCreate", result);
        }

        private async void button_IncludeInd_WPR_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var calcPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var result = await MT5.IncludeWPRCreate(symbol, period, calcPeriod);
            LogCreateResult("IncludeWPRCreate", result);
        }

        private async void button_IncludeInd_TriX_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeTriXCreate(symbol, period, maPeriod, applied);
            LogCreateResult("IncludeTriXCreate", result);
        }

        private async void button_IncludeInd_AC_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var result = await MT5.IncludeACCreate(symbol, period);
            LogCreateResult("IncludeACCreate", result);
        }

        private async void button_IncludeInd_Alligator_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var jawPeriod = GetIncludeIndInt(textBox_IncludeInd_JawPeriod5, 13);
            var jawShift = GetIncludeIndInt(textBox_IncludeInd_JawShift5, 8);
            var teethPeriod = GetIncludeIndInt(textBox_IncludeInd_TeethPeriod5, 8);
            var teethShift = GetIncludeIndInt(textBox_IncludeInd_TeethShift5, 5);
            var lipsPeriod = GetIncludeIndInt(textBox_IncludeInd_LipsPeriod5, 5);
            var lipsShift = GetIncludeIndInt(textBox_IncludeInd_LipsShift5, 3);
            var maMethod = GetIncludeIndMaMethod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeAlligatorCreate(symbol, period, jawPeriod, jawShift, teethPeriod, teethShift, lipsPeriod, lipsShift, maMethod, applied);
            LogCreateResult("IncludeAlligatorCreate", result);
        }

        private async void button_IncludeInd_AO_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var result = await MT5.IncludeAOCreate(symbol, period);
            LogCreateResult("IncludeAOCreate", result);
        }

        private async void button_IncludeInd_Fractals_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var result = await MT5.IncludeFractalsCreate(symbol, period);
            LogCreateResult("IncludeFractalsCreate", result);
        }

        private async void button_IncludeInd_Gator_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var jawPeriod = GetIncludeIndInt(textBox_IncludeInd_JawPeriod5, 13);
            var jawShift = GetIncludeIndInt(textBox_IncludeInd_JawShift5, 8);
            var teethPeriod = GetIncludeIndInt(textBox_IncludeInd_TeethPeriod5, 8);
            var teethShift = GetIncludeIndInt(textBox_IncludeInd_TeethShift5, 5);
            var lipsPeriod = GetIncludeIndInt(textBox_IncludeInd_LipsPeriod5, 5);
            var lipsShift = GetIncludeIndInt(textBox_IncludeInd_LipsShift5, 3);
            var maMethod = GetIncludeIndMaMethod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeGatorCreate(symbol, period, jawPeriod, jawShift, teethPeriod, teethShift, lipsPeriod, lipsShift, maMethod, applied);
            LogCreateResult("IncludeGatorCreate", result);
        }

        private async void button_IncludeInd_BWMFI_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeBWMFICreate(symbol, period, applied);
            LogCreateResult("IncludeBWMFICreate", result);
        }

        private async void button_IncludeInd_AD_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeADCreate(symbol, period, applied);
            LogCreateResult("IncludeADCreate", result);
        }

        private async void button_IncludeInd_MFI_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var maPeriod = GetIncludeIndInt(textBox_IncludeInd_MaPeriod5, 14);
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeMFICreate(symbol, period, maPeriod, applied);
            LogCreateResult("IncludeMFICreate", result);
        }

        private async void button_IncludeInd_OBV_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeOBVCreate(symbol, period, applied);
            LogCreateResult("IncludeOBVCreate", result);
        }

        private async void button_IncludeInd_Volumes_Create5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = GetIncludeIndSymbol(); if (symbol == null) return;
            var period = GetIncludeIndPeriod();
            var applied = GetIncludeIndInt(textBox_IncludeInd_Applied5);
            var result = await MT5.IncludeVolumesCreate(symbol, period, applied);
            LogCreateResult("IncludeVolumesCreate", result);
        }
    }
}