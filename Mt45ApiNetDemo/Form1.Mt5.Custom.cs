namespace Mt45ApiNetDemo
{
    partial class Form1
    {
        private async void button_Subscribe5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var symbol = textBox_custom_param_symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            var result = await MT5.Subscribe(symbol);
            Log($"MT5.Subscribe: {result}");
        }

        private async void button_UnSubscribe5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var symbol = textBox_custom_param_symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }

            var result = await MT5.UnSubscribe(symbol);
            Log($"MT5.UnSubscribe: {result}");
        }

        private async void button_UnSubscribeAll5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var result = await MT5.UnSubscribeAll();
            Log($"MT5.UnSubscribeAll: {result}");
        }

        private async void button_Subscribed5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var result = await MT5.Subscribed();
            Log($"MT5.Subscribed: count  {result?.Count ?? 0}");
            if (result?.Count > 0)
            {
                var detail = string.Join(",", result);
                Log(detail);
            }
        }

        private async void button_GetQuote5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;
            var symbol = textBox_custom_param_symbol5.Text;
            if (string.IsNullOrEmpty(symbol))
            {
                Log("input symbol first");
                return;
            }
            var result = await MT5.GetQuote(symbol);
            Log($"MT5.GetQuote: {symbol}  {result?.Ask} : {result?.Bid}");
        }
    }
}