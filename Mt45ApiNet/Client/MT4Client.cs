using Mt45ApiNet.MtApi4;
using Mt45ApiNet.MtApi4.Events;
using Mt45ApiNet.MtApi4.MtProtocol;
using Mt45ApiNet.MtModel;
using Mt45ApiNet.MtModel.Event;
using NewLife;
using NewLife.Log;
using NewLife.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TouchSocket.Sockets;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// MT4客户端 - 基础方法
    /// </summary>
    public partial class MT4Client : MTClient
    {
        public IMtLogger Loger;

        #region 账号信息

        public override long LocalAccountID { get; set; } = 0;

        public override long AccountID
        {
            get
            {
                try
                {
                    var account = AccountNumber().Result;
                    if (LocalAccountID == 0)
                    {
                        LocalAccountID = account;
                    }
                    return account;
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }

        public override string Server { get { return AccountServer().Result; } }

        public override bool Connected { get { return ConnectionState == MtConnectionState.Connected; } }

        #endregion

        #region 构造函数

        public MT4Client(string host, int port, IMtLogger loger = null)
        {
            Host = host;
            Port = port;
            Loger = loger == null ? new MtLoger() : loger;
            initClient();
        }

        #endregion

        #region 基础方法

        private void initClient()
        {
            //事件初始化
        }

        private void InitConnect()
        {
            //GetAllSymbolNames();
        }

        private void OnDisConnect()
        {
            XTrace.WriteLine($"{LocalAccountID} 断开连接");
            DisconnectEvent();
        }

        public async Task<bool> Connect()
        {
            BeginConnect(Host, Port);

            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(300);
                if (Connected)
                {
                    return true;
                }
            }

            return false;
        }

        public override void DisConnect()
        {
            BeginDisconnect();
        }

        #endregion

        #region 事件处理

        private void ConnectionChanged(object sender, MtConnectionEventArgs e)
        {
            switch (e.Status)
            {
                case MtConnectionState.Disconnected:
                    OnDisConnect();
                    Loger.Info(e.ConnectionMessage);
                    break;
                case MtConnectionState.Connecting:
                    Loger.Info(e.ConnectionMessage);
                    break;
                case MtConnectionState.Connected:
                    InitConnect();
                    Loger.Info(e.ConnectionMessage);
                    break;
                case MtConnectionState.Failed:
                    Loger.Warn(e.ConnectionMessage);
                    break;
                default:
                    break;
            }
        }

        private void OnQuote(object sender, string symbol, double bid, double ask)
        {
            Loger.Info($"onQuote: {symbol} - {ask} - {bid}");
        }

        private void OnTrade(object sender, AvailabilityOrdersEventArgs e)
        {
            var open = e.Opened;
            var close = e.Closed;

            foreach (var item in open)
            {
                OrderOpenEvent(item);
            }

            foreach (var item in close)
            {
                OrderCloseEvent(item);
            }
        }

        #endregion

        #region 货币

        public List<string> SymbolNames { get; set; } = new List<string>();

        public async Task GetAllSymbolNames()
        {
            SymbolNames.Clear();
            var total = await SymbolsTotal(true);
            for (int i = 0; i < total; i++)
            {
                var symbol = await SymbolName(i, false);
                if (!string.IsNullOrEmpty(symbol) && !SymbolNames.Contains(symbol))
                {
                    SymbolNames.Add(symbol);
                }
            }
        }

        #endregion

        #region 交易

        public override MtOrder OpenOrder(MtOrder order)
        {
            try
            {
                var ticket = OrderSend(order.Symbol, order.Operation, order.Lots, order.OpenPrice, 1000, order.StopLoss, order.TakeProfit, order.Comment, order.MagicNumber).GetAwaiter().GetResult();
                if (ticket >= 0)
                {
                    return GetOrder(ticket, OrderSelectMode.SELECT_BY_TICKET, OrderSelectSource.MODE_TRADES).GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                XTrace.WriteLine($"{AccountID} : {order.Symbol}-{order.Operation}-{order.Lots} 开仓错误 {ex.Message}");
            }
            return null;
        }

        public override bool CloseOrder(long ticket_long)
        {
            try
            {
                var ticket = Convert.ToInt32(ticket_long);
                var order = GetOrder(ticket, OrderSelectMode.SELECT_BY_TICKET, OrderSelectSource.MODE_TRADES).GetAwaiter().GetResult();
                if (order != null && OrderClose(ticket, 1000).GetAwaiter().GetResult())
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                XTrace.WriteLine($"{AccountID} : {ticket_long} 平仓错误 {ex.Message}");
            }
            return false;
        }

        public void CloseOrderAll()
        {
            OrderCloseAll();
        }

        #endregion

        #region 底层方法

        private MtConnectionState _connectionState = MtConnectionState.Disconnected;
        private int _executorHandle;
        private MtSocketClient? _socketClient;
        private readonly object _locker = new object();
        public const int NULL = 0;
        public const int EMPTY = -1;

        #endregion

        #region 连接方法

        public void BeginConnect(string host, int port)
        {
            Loger.Info($"BeginConnect: host = {host}, port = {port}");
            Task.Factory.StartNew(() => Connect(host, port));
        }

        public void BeginConnect(int port)
        {
            Loger.Info($"BeginConnect: localhost, port = {port}");
            Task.Factory.StartNew(() => Connect("localhost", port));
        }

        public void BeginDisconnect()
        {
            Loger.Info("BeginDisconnect called.");
            Task.Factory.StartNew(() => Disconnect(false));
        }

        #endregion

        #region 属性

        public MtConnectionState ConnectionState
        {
            get
            {
                lock (_locker)
                {
                    return _connectionState;
                }
            }
        }

        public int ExecutorHandle
        {
            get
            {
                lock (_locker)
                {
                    return _executorHandle;
                }
            }
            set
            {
                lock (_locker)
                {
                    _executorHandle = value;
                }
            }
        }

        public MtSocketClient? SocketClient
        {
            get
            {
                lock (_locker)
                {
                    return _socketClient;
                }
            }
        }

        #endregion

        #region Private Methods

        private async Task Connect(string host, int port)
        {
            lock (_locker)
            {
                if (_connectionState == MtConnectionState.Connected
                    || _connectionState == MtConnectionState.Connecting)
                {
                    return;
                }

                _connectionState = MtConnectionState.Connecting;
            }

            string message = $"Connecting to {host}:{port}";
            ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(MtConnectionState.Connecting, message));

            var client = new MtSocketClient(host, port);
            client.ConnectionFailed += Client_OnConnectionFailed;
            client.Disconnected += Client_Disconnected;
            client.MtMessageReceived += Client_MessageReceived;

            try
            {
                await client.Connect();
                Loger.Info($"Connected to {host}:{port}");
                lock (_locker)
                {
                    _socketClient = client;
                    _connectionState = MtConnectionState.Connected;
                }
                ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(MtConnectionState.Connected, $"Connected to {host}:{port}"));
            }
            catch (Exception e)
            {
                Loger.Warn($"Failed connection to {host}:{port}. {e.Message}");
                lock (_locker)
                {
                    _connectionState = MtConnectionState.Failed;
                }
                ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(MtConnectionState.Failed, e.Message));
            }
        }

        private void Disconnect(bool failed)
        {
            var state = failed ? MtConnectionState.Failed : MtConnectionState.Disconnected;
            var message = failed ? "Connection Failed" : "Disconnected";

            MtSocketClient? client;

            lock (_locker)
            {
                if (_connectionState == MtConnectionState.Disconnected
                    || _connectionState == MtConnectionState.Failed)
                    return;

                _connectionState = state;
                client = _socketClient;
                _socketClient = null;
                _executorHandle = 0;
            }

            client?.Disconnect();

            Loger.Info(message);

            ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(state, message));
        }

        private async Task<T?> SendCommand<T>(MessageType messageType, int commandID, object? payload = null)
        {
            try
            {
                if (_socketClient == null)
                {
                    Loger.Warn("SendCommand: No connection");
                    throw new Exception("No connection");
                }

                var payloadJson = payload == null ? string.Empty : JsonSerializer.Serialize(payload);
                Loger.Debug($"SendCommand: sending '{messageType} - {commandID} - {payloadJson}'");

                var messageID = await _socketClient.SendCommand(messageType.ToInt(), commandID, payloadJson);

                MessageTask[messageID] = null;

                var result = await WaitResponse<T>(messageID);

                if (result == null)
                {
                    Loger.Warn("SendCommand: Failed to get response");
                    throw new Mt5ExecutionException(Mt4ErrorCode.MtApiCustomError, "Response from MetaTrader is null");
                }

                if (result.ErrorCode != 0)
                {
                    if (string.IsNullOrEmpty(result.ErrorMessage))
                    {
                        result.ErrorMessage = ((Mt4ErrorCode)result.ErrorCode).ToString();
                    }
                    var erroinfo = $"SendCommand Response Error :  {result.ErrorCode}-{result.ErrorMessage} . MessageID : {messageID}";
                    Loger.Warn(erroinfo);
                    throw new Mt5ExecutionException((Mt4ErrorCode)result.ErrorCode, erroinfo);
                }

                return result.Value == null ? default : result.Value;
            }
            catch (Exception ex)
            {
                Loger.Error(ex.Message);
            }

            return default;
        }

        private void Client_OnConnectionFailed(object? sender, EventArgs e)
        {
            Loger.Info("Received connection failed");
            Disconnect(true);
        }

        private void Client_Disconnected(object? sender, EventArgs e)
        {
            Loger.Info("Received normal disconnection");
            Disconnect(false);
        }

        #endregion

        #region 事件定义

        public event EventHandler<MtQuoteEventArgs>? QuoteUpdate;
        public event EventHandler<MtConnectionEventArgs>? ConnectionStateChanged;
        public event EventHandler<TimeBarArgs>? OnLastTimeBar;
        public event EventHandler<Mt4ChartEventArgs>? OnChartEvent;
        public event EventHandler<Mt4OrderEventArgs>? OnOrderOpen;
        public event EventHandler<Mt4OrderEventArgs>? OnOrderClose;
        public event EventHandler<Mt4OrderEventArgs>? OnOrderModify;
        public event EventHandler<Mt4OrderEventArgs>? OnOrderDelete;

        #endregion

        #region 消息处理

        private Dictionary<int, MtMessage> MessageTask = new Dictionary<int, MtMessage>();

        private void Client_MessageReceived(object? sender, MtMessage message)
        {
            if (message.MessageID != 0 && MessageTask.ContainsKey(message.MessageID))
            {
                MessageTask[message.MessageID] = message;
                return;
            }

            switch ((MessageType)message.MessageType)
            {
                case MessageType.Event:
                    ProcessEventMessage(message);
                    break;
                case MessageType.Sys:
                case MessageType.Account:
                case MessageType.Market:
                case MessageType.Order:
                case MessageType.Trade:
                case MessageType.Chart:
                case MessageType.Indicators:
                case MessageType.Testing:
                case MessageType.Custom:
                default:
                    break;
            }
        }

        private void ProcessEventMessage(MtMessage message)
        {
            Loger.Info($"recived event : {(MessageType)message.MessageType} - {message.CommandID} - {message.Payload}");

            var eventCommand = (EventCommand)message.CommandID;

            switch (eventCommand)
            {
                case EventCommand.OnTick:
                    ProcessQuoteEventMessage(message);
                    break;
                case EventCommand.OnOrderOpen:
                case EventCommand.OnOrderClose:
                case EventCommand.OnOrderModify:
                case EventCommand.OnOrderDelete:
                    ProcessOrderEventMessage(message, eventCommand);
                    break;
                case EventCommand.OnNewBar:
                    break;
                case EventCommand.OnRisk:
                    break;
                default:
                    Loger.Warn($"Unhandled event command: {eventCommand}");
                    break;
            }
        }

        private void ProcessQuoteEventMessage(MtMessage message)
        {
            if (!string.IsNullOrEmpty(message.Payload))
            {
                try
                {
                    var quote = JsonSerializer.Deserialize<MtTick>(message.Payload);
                    QuoteUpdate?.Invoke(this, new MtQuoteEventArgs(quote));
                }
                catch (Exception ex)
                {
                    Loger.Error($"Failed to parse quote event payload: {ex.Message}");
                }
            }
        }

        private void ProcessOrderEventMessage(MtMessage message, EventCommand eventCommand)
        {
            int[] tickets = Array.Empty<int>();

            if (!string.IsNullOrEmpty(message.Payload))
            {
                try
                {
                    using var doc = JsonDocument.Parse(message.Payload);
                    if (doc.RootElement.TryGetProperty("Tickets", out var ticketsElement))
                    {
                        tickets = ticketsElement.EnumerateArray().Select(t => t.GetInt32()).ToArray();
                    }
                }
                catch (Exception ex)
                {
                    Loger.Error($"Failed to parse event payload: {ex.Message}");
                }
            }

            var eventArgs = new Mt4OrderEventArgs(eventCommand, tickets);

            switch (eventCommand)
            {
                case EventCommand.OnOrderOpen:
                    OnOrderOpen?.Invoke(this, eventArgs);
                    break;
                case EventCommand.OnOrderClose:
                    OnOrderClose?.Invoke(this, eventArgs);
                    break;
                case EventCommand.OnOrderModify:
                    OnOrderModify?.Invoke(this, eventArgs);
                    break;
                case EventCommand.OnOrderDelete:
                    OnOrderDelete?.Invoke(this, eventArgs);
                    break;
            }
        }

        private async Task<MtResponse<T>> WaitResponse<T>(int messageID)
        {
            if (!MessageTask.ContainsKey(messageID))
            {
                return default;
            }

            for (int i = 0; i < 1000; i++)
            {
                if (MessageTask[messageID] != null)
                {
                    var message = MessageTask[messageID];
                    MessageTask.Remove(messageID);
                    var response = JsonSerializer.Deserialize<MtResponse<T>>(message.Payload);
                    return response;
                }

                await Task.Delay(10);
            }

            return default;
        }

        #endregion
    }
}
