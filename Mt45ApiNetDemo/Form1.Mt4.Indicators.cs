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
        #region Indicators
        private async void button_iAlligator_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            var jawPeriod = 13;
            var jawShift = 8;
            var teethPeriod = 8;
            var teethShift = 5;
            var lipsPeriod = 5;
            var lipsShift = 3;
            var maMethod = 0;
            var appliedPrice = 0;
            var mode = 0;

            var result = await MT4.iAlligator(symbol, (int)enumframe, jawPeriod, jawShift, teethPeriod, teethShift, lipsPeriod, lipsShift, maMethod, appliedPrice, mode, shift);
            Log($"MT4.iAlligator: {result}");
        }

        private async void button_iADX_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int appliedPrice = 0;
            int mode = 0;

            var result = await MT4.iADX(symbol, (int)enumframe, period, appliedPrice, mode, shift);
            Log($"MT4.iADX: {result}");
        }

        private async void button_iIchimoku_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int tenkanSen = 9;
            int kijunSen = 26;
            int senkouSpanB = 52;
            int mode = 0;

            var result = await MT4.iIchimoku(symbol, (int)enumframe, tenkanSen, kijunSen, senkouSpanB, mode, shift);
            Log($"MT4.iIchimoku: {result}");
        }

        private async void button_iMA_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int maShift = 0;
            int maMethod = 0;
            int appliedPrice = 0;

            var result = await MT4.iMA(symbol, (int)enumframe, period, maShift, maMethod, appliedPrice, shift);
            Log($"MT4.iMA: {result}");
        }

        private void button_iMAOnArray_Click(object sender, EventArgs e)
        {
            Log("iMAOnArray clicked");
        }

        private async void button_iEnvelopes_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int maPeriod = 14;
            int maMethod = 0;
            int maShift = 0;
            int appliedPrice = 0;
            double deviation = 0.0;
            int mode = 0;

            var result = await MT4.iEnvelopes(symbol, (int)enumframe, maPeriod, maMethod, maShift, appliedPrice, deviation, mode, shift);
            Log($"MT4.iEnvelopes: {result}");
        }

        private void button_iEnvelopesOnArray_Click(object sender, EventArgs e)
        {
            Log("iEnvelopesOnArray clicked");
        }

        private async void button_iRSI_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int appliedPrice = 0;

            var result = await MT4.iRSI(symbol, (int)enumframe, period, appliedPrice, shift);
            Log($"MT4.iRSI: {result}");
        }

        private void button_iRSIOnArray_Click(object sender, EventArgs e)
        {
            Log("iRSIOnArray clicked");
        }

        private async void button_iStochastic_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int pKperiod = 5;
            int pDperiod = 3;
            int slowing = 3;
            int method = 0;
            int priceField = 0;
            int mode = 0;

            var result = await MT4.iStochastic(symbol, (int)enumframe, pKperiod, pDperiod, slowing, method, priceField, mode, shift);
            Log($"MT4.iStochastic: {result}");
        }

        private async void button_iWPR_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;

            var result = await MT4.iWPR(symbol, (int)enumframe, period, shift);
            Log($"MT4.iWPR: {result}");
        }

        private async void button_iCCI_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int appliedPrice = 0;

            var result = await MT4.iCCI(symbol, (int)enumframe, period, appliedPrice, shift);
            Log($"MT4.iCCI: {result}");
        }

        private void button_iCCIOnArray_Click(object sender, EventArgs e)
        {
            Log("iCCIOnArray clicked");
        }

        private async void button_iDeMarker_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;

            var result = await MT4.iDeMarker(symbol, (int)enumframe, period, shift);
            Log($"MT4.iDeMarker: {result}");
        }

        private async void button_iMomentum_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int appliedPrice = 0;

            var result = await MT4.iMomentum(symbol, (int)enumframe, period, appliedPrice, shift);
            Log($"MT4.iMomentum: {result}");
        }

        private void button_iMomentumOnArray_Click(object sender, EventArgs e)
        {
            Log("iMomentumOnArray clicked");
        }

        private async void button_iRVI_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int mode = 0;

            var result = await MT4.iRVI(symbol, (int)enumframe, period, mode, shift);
            Log($"MT4.iRVI: {result}");
        }

        private async void button_iBearsPower_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int appliedPrice = 0;

            var result = await MT4.iBearsPower(symbol, (int)enumframe, period, appliedPrice, shift);
            Log($"MT4.iBearsPower: {result}");
        }

        private async void button_iBullsPower_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int appliedPrice = 0;

            var result = await MT4.iBullsPower(symbol, (int)enumframe, period, appliedPrice, shift);
            Log($"MT4.iBullsPower: {result}");
        }

        private async void button_iForce_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;
            int maMethod = 0;
            int appliedPrice = 0;

            var result = await MT4.iForce(symbol, (int)enumframe, period, maMethod, appliedPrice, shift);
            Log($"MT4.iForce: {result}");
        }

        private async void button_iMFI_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;

            var result = await MT4.iMFI(symbol, (int)enumframe, period, shift);
            Log($"MT4.iMFI: {result}");
        }

        private async void button_iBWMFI_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            var result = await MT4.iBWMFI(symbol, (int)enumframe, shift);
            Log($"MT4.iBWMFI: {result}");
        }

        private async void button_iATR_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 14;

            var result = await MT4.iATR(symbol, (int)enumframe, period, shift);
            Log($"MT4.iATR: {result}");
        }

        private async void button_iBands_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int period = 20;
            int deviation = 2;
            int bandsShift = 0;
            int appliedPrice = 0;
            int mode = 0;

            var result = await MT4.iBands(symbol, (int)enumframe, period, deviation, bandsShift, appliedPrice, mode, shift);
            Log($"MT4.iBands: {result}");
        }

        private void button_iBandsOnArray_Click(object sender, EventArgs e)
        {
            Log("iBandsOnArray clicked");
        }

        private async void button_iStdDev_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int maPeriod = 20;
            int maShift = 0;
            int maMethod = 0;
            int appliedPrice = 0;

            var result = await MT4.iStdDev(symbol, (int)enumframe, maPeriod, maShift, maMethod, appliedPrice, shift);
            Log($"MT4.iStdDev: {result}");
        }

        private void button_iStdDevOnArray_Click(object sender, EventArgs e)
        {
            Log("iStdDevOnArray clicked");
        }

        private async void button_iAD_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            var result = await MT4.iAD(symbol, (int)enumframe, shift);
            Log($"MT4.iAD: {result}");
        }

        private async void button_iOBV_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int appliedPrice = 0;

            var result = await MT4.iOBV(symbol, (int)enumframe, appliedPrice, shift);
            Log($"MT4.iOBV: {result}");
        }

        private async void button_iAC_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shift = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            if (!int.TryParse(shift, out var intshift))
            {
                intshift = 1;
                //Log("input shift first");
                //return;
            }

            var result = await MT4.iAC(symbol, (ENUM_TIMEFRAMES)enumframe, intshift);
            Log($"MT4.iAC: {result}");
        }

        private async void button_iAO_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            var result = await MT4.iAO(symbol, (int)enumframe, shift);
            Log($"MT4.iAO: {result}");
        }

        private async void button_iGator_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int jawPeriod = 13;
            int jawShift = 8;
            int teethPeriod = 8;
            int teethShift = 5;
            int lipsPeriod = 5;
            int lipsShift = 3;
            int maMethod = 0;
            int appliedPrice = 0;
            int mode = 0;

            var result = await MT4.iGator(symbol, (int)enumframe, jawPeriod, jawShift, teethPeriod, teethShift, lipsPeriod, lipsShift, maMethod, appliedPrice, mode, shift);
            Log($"MT4.iGator: {result}");
        }

        private async void button_iFractals_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int mode = 0;

            var result = await MT4.iFractals(symbol, (int)enumframe, mode, shift);
            Log($"MT4.iFractals: {result}");
        }

        private async void button_iSAR_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            double step = 0.02;
            double maximum = 0.2;

            var result = await MT4.iSAR(symbol, (int)enumframe, step, maximum, shift);
            Log($"MT4.iSAR: {result}");
        }

        private async void button_iMACD_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int fastEmaPeriod = 12;
            int slowEmaPeriod = 26;
            int signalPeriod = 9;
            int appliedPrice = 0;
            int mode = 0;

            var result = await MT4.iMACD(symbol, (int)enumframe, fastEmaPeriod, slowEmaPeriod, signalPeriod, appliedPrice, mode, shift);
            Log($"MT4.iMACD: {result}");
        }

        private async void button_iOsMA_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            int shift = 1;
            int.TryParse(shiftText, out shift);

            int fastEmaPeriod = 12;
            int slowEmaPeriod = 26;
            int signalPeriod = 9;
            int appliedPrice = 0;

            var result = await MT4.iOsMA(symbol, (int)enumframe, fastEmaPeriod, slowEmaPeriod, signalPeriod, appliedPrice, shift);
            Log($"MT4.iOsMA: {result}");
        }

        private async void button_iCustom_Click(object sender, EventArgs e)
        {
            if (!CheckMt4Connect()) return;
            var symbol = textBox_Indicators_param_symbol.Text;
            var timeframe = comboBox_Indicators_param_Timeframe.Text;
            var shiftText = textBox_Indicators_param_shift.Text;
            var name = textBox_Indicators_param_name.Text;

            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            if (!Enum.TryParse(typeof(ENUM_TIMEFRAMES), timeframe, out var enumframe))
            {
                Log("select timeframe first");
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                Log("input name first");
                return;
            }

            int shift = 0;
            int.TryParse(shiftText, out shift);

            var result = await MT4.iCustom(symbol, (int)enumframe, name, 0, shift);
            Log($"MT4.iCustom - {name}: {result}");
        }

        #endregion
    }
}
