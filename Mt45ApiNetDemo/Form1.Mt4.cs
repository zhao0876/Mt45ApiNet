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
    public partial class Form1 : Form
    {
        #region Connect
        private async void button_connect_mt4_Click(object sender, EventArgs e)
        {
            var host = textBox_ip_mt4.Text;
            var port = textBox_port_mt4.Text;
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

            MT4 = new MT4Client(host, intport);
            MT4.OnOrderOpen += MT4_OnOrderOpen;
            MT4.OnOrderClose += MT4_OnOrderClose;
            MT4.OnOrderModify += MT4_OnOrderModify;
            MT4.OnOrderDelete += MT4_OnOrderDelete;
            MT4.QuoteUpdate += MT4_QuoteUpdate;

            // Configure client logging
            MT4.Loger.IsLog(checkBox_clientlog4.Checked);
            if (Enum.TryParse<MTLoglevel>(comboBox_clientloglevel4.SelectedItem?.ToString(), out var clientLevel))
            {
                MT4.Loger.LogLevel(clientLevel);
            }

            // Configure socket logging
            if (MT4.SocketClient != null)
            {
                MT4.SocketClient.Loger.IsLog(checkBox_socketlog4.Checked);
                if (Enum.TryParse<MTLoglevel>(comboBox_socketloglevel4.SelectedItem?.ToString(), out var socketLevel))
                {
                    MT4.SocketClient.Loger.LogLevel(socketLevel);
                }
            }

            await MT4.Connect();

            XTrace.WriteLine($"MT4 Connect state {MT4.Connected}");
        }



        private void button_disconnect_mt4_Click(object sender, EventArgs e)
        {
            if (MT4 == null || !MT4.Connected)
            {
                return;
            }

            MT4.DisConnect();


        }


        private bool CheckMt4Connect()
        {
            return MT4 != null && MT4.Connected;
        }
        #endregion
    }
}
