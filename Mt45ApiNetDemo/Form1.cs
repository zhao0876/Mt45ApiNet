using Mt45ApiNet;
using Mt45ApiNet.Client;
using Mt45ApiNet.MtApi4;
using NewLife;
using NewLife.Log;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mt45ApiNetDemo
{
    public partial class Form1 : Form
    {

        MT4Client MT4;
        MT5Client MT5;


        public Form1()
        {
            InitializeComponent();
            tabControl1.TabPages.Remove(tabPage_include_indicator);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            XTrace.WriteLine("");
            XTrace.UseWinFormControl(textBox_Log);

            comboBox_socketloglevel4.SelectedIndex = 0;
            comboBox_socketloglevel5.SelectedIndex = 0;
            comboBox_clientloglevel4.SelectedIndex = 0;
            comboBox_clientloglevel5.SelectedIndex = 0;

        }

        #region MT4 Log Control

        private void checkBox_clientlog4_CheckedChanged(object sender, EventArgs e)
        {
            if (MT4 != null)
            {
                MT4.Loger.IsLog(checkBox_clientlog4.Checked);
            }
        }

        private void comboBox_clientloglevel4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MT4 != null && Enum.TryParse<MTLoglevel>(comboBox_clientloglevel4.SelectedItem?.ToString(), out var level))
            {
                MT4.Loger.LogLevel(level);
            }
        }

        private void checkBox_socketlog4_CheckedChanged(object sender, EventArgs e)
        {
            if (MT4 != null)
            {
                MT4.SocketClient.Loger.IsLog(checkBox_socketlog4.Checked);
            }
        }

        private void comboBox_socketloglevel4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MT4?.SocketClient != null && Enum.TryParse<MTLoglevel>(comboBox_socketloglevel4.SelectedItem?.ToString(), out var level))
            {
                MT4.SocketClient.Loger.LogLevel(level);
            }
        }

        #endregion

        #region MT5 Log Control

        private void checkBox_clientlog5_CheckedChanged(object sender, EventArgs e)
        {
            if (MT5 != null)
            {
                MT5.Loger.IsLog(checkBox_clientlog5.Checked);
            }
        }

        private void comboBox_clientloglevel5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MT5 != null && Enum.TryParse<MTLoglevel>(comboBox_clientloglevel5.SelectedItem?.ToString(), out var level))
            {
                MT5.Loger.LogLevel(level);
            }
        }

        private void checkBox_socketlog5_CheckedChanged(object sender, EventArgs e)
        {
            if (MT5?.SocketClient != null)
            {
                MT5.SocketClient.Loger.IsLog(checkBox_socketlog5.Checked);
            }
        }

        private void comboBox_socketloglevel5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MT5?.SocketClient != null && Enum.TryParse<MTLoglevel>(comboBox_socketloglevel5.SelectedItem?.ToString(), out var level))
            {
                MT5.SocketClient.Loger.LogLevel(level);
            }
        }

        #endregion

        #region Common


        private void Log(string text)
        {
            XTrace.WriteLine(text);
        }

        #endregion









    }
}
