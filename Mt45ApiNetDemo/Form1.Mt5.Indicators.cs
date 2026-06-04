namespace Mt45ApiNetDemo
{
    partial class Form1
    {
        private int _indicatorHandle5 = 0;

        private async void button_IndicatorCreate5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.IndicatorCreate(symbol, timeframe, Mt45ApiNet.MtApi5.ENUM_INDICATOR.IND_MA);
            _indicatorHandle5 = handle;
            Log($"IndicatorCreate: handle = {handle}");
        }

        private async void button_IndicatorRelease5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (_indicatorHandle5 == 0) return;
            var result = await MT5.IndicatorRelease(_indicatorHandle5);
            Log($"IndicatorRelease: {result}");
            _indicatorHandle5 = 0;
        }

        private async void button_CopyBuffer5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            if (_indicatorHandle5 == 0) return;
            var (count, buffer) = await MT5.CopyBuffer(_indicatorHandle5, 0, 0, 10);
            Log($"CopyBuffer: count = {count}, values = {string.Join(", ", buffer.Take(5))}");
        }

        private async void button_iAC5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iAC(symbol, timeframe);
            Log($"iAC: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iAD5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iAD(symbol, timeframe, Mt45ApiNet.MtApi5.ENUM_APPLIED_VOLUME.VOLUME_TICK);
            Log($"iAD: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iADX5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iADX(symbol, timeframe, period);
            Log($"iADX: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iADXWilder5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iADXWilder(symbol, timeframe, period);
            Log($"iADXWilder: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iAlligator5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iAlligator(symbol, timeframe, 13, 8, 5, 8, 5, 3, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_SMMA, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_MEDIAN);
            Log($"iAlligator: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iAMA5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iAMA(symbol, timeframe, period, 2, 30, 0, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iAMA: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iAO5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iAO(symbol, timeframe);
            Log($"iAO: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iATR5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iATR(symbol, timeframe, period);
            Log($"iATR: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iBearsPower5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 13;
            var handle = await MT5.iBearsPower(symbol, timeframe, period);
            Log($"iBearsPower: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iBands5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 20;
            var shift = int.TryParse(textBox_Indicators5_shift.Text, out int s) ? s : 0;
            var deviation = double.TryParse(textBox_Indicators5_deviation.Text, out double d) ? d : 2.0;
            var handle = await MT5.iBands(symbol, timeframe, period, shift, deviation, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iBands: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iBullsPower5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 13;
            var handle = await MT5.iBullsPower(symbol, timeframe, period);
            Log($"iBullsPower: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iCCI5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iCCI(symbol, timeframe, period, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_TYPICAL);
            Log($"iCCI: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iChaikin5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iChaikin(symbol, timeframe, 3, 10, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_EMA, Mt45ApiNet.MtApi5.ENUM_APPLIED_VOLUME.VOLUME_TICK);
            Log($"iChaikin: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iCustom5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var name = textBox_Indicators5_name.Text;
            var handle = await MT5.iCustom(symbol, timeframe, name, new double[] { });
            Log($"iCustom: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iDEMA5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var shift = int.TryParse(textBox_Indicators5_shift.Text, out int s) ? s : 0;
            var handle = await MT5.iDEMA(symbol, timeframe, period, shift, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iDEMA: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iDeMarker5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iDeMarker(symbol, timeframe, period);
            Log($"iDeMarker: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iEnvelopes5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var shift = int.TryParse(textBox_Indicators5_shift.Text, out int s) ? s : 0;
            var deviation = double.TryParse(textBox_Indicators5_deviation.Text, out double d) ? d : 0.1;
            var handle = await MT5.iEnvelopes(symbol, timeframe, period, shift, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_SMA, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE, deviation);
            Log($"iEnvelopes: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iForce5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 13;
            var handle = await MT5.iForce(symbol, timeframe, period, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_SMA, Mt45ApiNet.MtApi5.ENUM_APPLIED_VOLUME.VOLUME_TICK);
            Log($"iForce: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iFractals5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iFractals(symbol, timeframe);
            Log($"iFractals: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iFrAMA5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var shift = int.TryParse(textBox_Indicators5_shift.Text, out int s) ? s : 0;
            var handle = await MT5.iFrAMA(symbol, timeframe, period, shift, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iFrAMA: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iGator5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iGator(symbol, timeframe, 13, 8, 5, 8, 5, 3, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_SMMA, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_MEDIAN);
            Log($"iGator: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iIchimoku5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iIchimoku(symbol, timeframe, 9, 26, 52);
            Log($"iIchimoku: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iBWMFI5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iBWMFI(symbol, timeframe, Mt45ApiNet.MtApi5.ENUM_APPLIED_VOLUME.VOLUME_TICK);
            Log($"iBWMFI: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iMomentum5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iMomentum(symbol, timeframe, period, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iMomentum: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iMFI5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iMFI(symbol, timeframe, period, Mt45ApiNet.MtApi5.ENUM_APPLIED_VOLUME.VOLUME_TICK);
            Log($"iMFI: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iMA5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var shift = int.TryParse(textBox_Indicators5_shift.Text, out int s) ? s : 0;
            var handle = await MT5.iMA(symbol, timeframe, period, shift, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_SMA, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iMA: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iOsMA5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iOsMA(symbol, timeframe, 12, 26, 9, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iOsMA: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iMACD5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iMACD(symbol, timeframe, 12, 26, 9, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iMACD: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iOBV5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iOBV(symbol, timeframe, Mt45ApiNet.MtApi5.ENUM_APPLIED_VOLUME.VOLUME_TICK);
            Log($"iOBV: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iSAR5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iSAR(symbol, timeframe, 0.02, 0.2);
            Log($"iSAR: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iRSI5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iRSI(symbol, timeframe, period, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iRSI: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iRVI5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 10;
            var handle = await MT5.iRVI(symbol, timeframe, period);
            Log($"iRVI: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iStdDev5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 20;
            var shift = int.TryParse(textBox_Indicators5_shift.Text, out int s) ? s : 0;
            var handle = await MT5.iStdDev(symbol, timeframe, period, shift, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_SMA, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iStdDev: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iStochastic5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iStochastic(symbol, timeframe, 5, 3, 3, Mt45ApiNet.MtApi5.ENUM_MA_METHOD.MODE_SMA, Mt45ApiNet.MtApi5.ENUM_STO_PRICE.STO_LOWHIGH);
            Log($"iStochastic: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iTEMA5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var shift = int.TryParse(textBox_Indicators5_shift.Text, out int s) ? s : 0;
            var handle = await MT5.iTEMA(symbol, timeframe, period, shift, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iTEMA: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iTriX5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iTriX(symbol, timeframe, period, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iTriX: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iWPR5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var period = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 14;
            var handle = await MT5.iWPR(symbol, timeframe, period);
            Log($"iWPR: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iVIDyA5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var cmoPeriod = int.TryParse(textBox_Indicators5_arry.Text, out int p) ? p : 9;
            var handle = await MT5.iVIDyA(symbol, timeframe, cmoPeriod, 12, 0, Mt45ApiNet.MtApi5.ENUM_APPLIED_PRICE.PRICE_CLOSE);
            Log($"iVIDyA: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private async void button_iVolumes5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_Indicators5_symbol.Text;
            var timeframe = GetTimeframe5(comboBox_Indicators5_Timeframe.SelectedIndex);
            var handle = await MT5.iVolumes(symbol, timeframe, Mt45ApiNet.MtApi5.ENUM_APPLIED_VOLUME.VOLUME_TICK);
            Log($"iVolumes: handle = {handle}");
            if (handle > 0) _indicatorHandle5 = handle;
        }

        private Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES GetTimeframe5(int selectedIndex)
        {
            return selectedIndex switch
            {
                0 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_CURRENT,
                1 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_M1,
                2 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_M5,
                3 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_M15,
                4 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_M30,
                5 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_H1,
                6 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_H4,
                7 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_D1,
                8 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_W1,
                9 => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_MN1,
                _ => Mt45ApiNet.MtApi5.ENUM_TIMEFRAMES.PERIOD_CURRENT
            };
        }
    }
}