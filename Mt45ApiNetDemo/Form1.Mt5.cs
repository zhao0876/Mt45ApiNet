using Mt45ApiNet;
using Mt45ApiNet.Client;
using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNetDemo
{
    public partial class Form1 : Form
    {

        #region Connect
        private async void button_connect_mt5_Click(object sender, EventArgs e)
        {
            var host = textBox_ip_mt5.Text;
            var port = textBox_port_mt5.Text;
            if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(port))
            {
                XTrace.WriteLine("input IP first");
                return;
            }

            if (!int.TryParse(port, out var intport) || intport < 0)
            {
                XTrace.WriteLine("input port first");
                return;
            }

            MT5 = new MT5Client(host, intport);
            MT5.OnOrderOpen += MT5_OnOrderOpen;
            MT5.OnPendingOrderOpen += MT5_OnPendingOrderOpen;
            MT5.OnPendingOrderFill += MT5_OnPendingOrderFill;
            MT5.OnOrderClose += MT5_OnOrderClose;
            MT5.OnOrderModify += MT5_OnOrderModify;
            MT5.OnOrderDelete += MT5_OnOrderDelete;
            MT5.OnNewBar += MT5_OnNewBar;
            MT5.QuoteUpdate += MT5_QuoteUpdate;

            // Configure client logging
            MT5.Loger.IsLog(checkBox_clientlog5.Checked);
            if (Enum.TryParse<MTLoglevel>(comboBox_clientloglevel5.SelectedItem?.ToString(), out var clientLevel))
            {
                MT5.Loger.LogLevel(clientLevel);
            }

            // Configure socket logging
            if (MT5.SocketClient != null)
            {
                MT5.SocketClient.Loger.IsLog(checkBox_socketlog5.Checked);
                if (Enum.TryParse<MTLoglevel>(comboBox_socketloglevel5.SelectedItem?.ToString(), out var socketLevel))
                {
                    MT5.SocketClient.Loger.LogLevel(socketLevel);
                }
            }

            await MT5.Connect();

            XTrace.WriteLine($"MT5 Connect state {MT5.Connected}");
        }


        private void button_disconnect_mt5_Click(object sender, EventArgs e)
        {
            if (MT5 == null || !MT5.Connected)
            {
                return;
            }

            MT5.DisConnect();

        }


        private bool CheckMt5Connect()
        {
            return MT5 != null && MT5.Connected;
        }
        #endregion

    }
}