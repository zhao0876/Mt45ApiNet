using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using Mt45ApiNet.MtModel.Event;
using NewLife;
using NewLife.Log;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TouchSocket.Core;
using TouchSocket.Sockets;

namespace Mt45ApiNet.Client
{
    public partial class MT5Client : MTClient
    {
        public IMtLogger Loger;
        public MT5Client(string host, int port, IMtLogger loger = null)
        {
            Host = host;
            Port = port;
            Loger = loger == null ? new MtLoger() : loger;
            initClient();
        }
        #region 账号信息

        public override long LocalAccountID { get; set; } = 0;

        public override long AccountID
        {
            get
            {
                try
                {
                    var account = AccountInfoInteger(ENUM_ACCOUNT_INFO_INTEGER.ACCOUNT_LOGIN).Result;
                    if (LocalAccountID == 0)
                    {
                        LocalAccountID = account;
                    }
                    return account;
                }
                catch (Exception ex)
                {
                    return 0;
                }
            }
        }

        public override string Server { get { return AccountInfoString(ENUM_ACCOUNT_INFO_STRING.ACCOUNT_SERVER).Result ?? ""; } }

        #endregion

        public override bool Connected { get { return ConnectionState == MtConnectionState.Connected; } }

        private MtSocketClient? _socketClient;
        private readonly object _locker = new object();
        private MtConnectionState _connectionState = MtConnectionState.Disconnected;
        private Dictionary<int, MtMessage> MessageTask = new Dictionary<int, MtMessage>();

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


        #region 基础方法
        private void initClient()
        {
        }

        private async void InitConnect()
        {
            await GetAllSymbolNames();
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

        #region 连接相关

        public MtConnectionState ConnectionState
        {
            get
            {
                lock (_locker)
                {
                    return _connectionState;
                }
            }
            set
            {
                lock (_locker)
                {
                    _connectionState = value;
                }
            }
        }

        public void BeginConnect(string host, int port)
        {
            Loger.Info($"BeginConnect: host = {host}, port = {port}");
            Task.Factory.StartNew(async () =>
            {
                try
                {
                    await Connect(host, port);
                }
                catch (Exception)
                {
                }
            });
        }

        public void BeginConnect(int port)
        {
            Loger.Info($"BeginConnect: localhost, port = {port}");
            Task.Factory.StartNew(async () =>
            {
                try
                {
                    await Connect("localhost", port);
                }
                catch (Exception)
                {
                }
            });
        }

        public void BeginDisconnect()
        {
            Loger.Info("BeginDisconnect called.");
            Task.Factory.StartNew(() => Disconnect(false));
        }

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

            ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(MtConnectionState.Connecting, $"Connecting to {host}:{port}"));

            try
            {
                _socketClient = new MtSocketClient(host, port);
                _socketClient.MtMessageReceived += Client_MessageReceived;
                _socketClient.Disconnected += Client_Disconnected;
                _socketClient.ConnectionFailed += Client_OnConnectionFailed;

                await _socketClient.Connect();

                lock (_locker)
                {
                    _connectionState = MtConnectionState.Connected;
                }

                ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(MtConnectionState.Connected, $"Connected to {host}:{port}"));
                InitConnect();
            }
            catch (Exception ex)
            {
                lock (_locker)
                {
                    _connectionState = MtConnectionState.Failed;
                }
                ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(MtConnectionState.Failed, $"Connection failed: {ex.Message}"));
            }
        }

        private void Disconnect(bool failed)
        {
            lock (_locker)
            {
                _connectionState = MtConnectionState.Disconnected;
            }

            _socketClient?.Disconnect();
            _socketClient = null;

            var state = failed ? MtConnectionState.Failed : MtConnectionState.Disconnected;
            var message = failed ? "Connection failed" : "Disconnected";

            Loger.Info(message);

            ConnectionStateChanged?.Invoke(this, new MtConnectionEventArgs(state, message));
        }

        private void Client_MessageReceived(object? sender, MtMessage msg)
        {
            try
            {
                lock (MessageTask)
                {
                    if (msg.MessageID != 0 && MessageTask.ContainsKey(msg.MessageID))
                    {
                        MessageTask[msg.MessageID] = msg;
                        return;
                    }
                }

                // Process other message types here if needed
                switch ((MessageType5)msg.MessageType)
                {
                    case MessageType5.Event:
                        ProcessEventMessage(msg);
                        break;
                    default:
                        Loger.Warn($"Unhandled message type: {msg.MessageType}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Loger.Error($"Client_MtMessageReceived error: {ex.Message}");
            }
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

        internal async Task<T?> SendCommand<T>(int messageType, int commandID, object? payload = null)
        {
            return await SendCommand<T>((MessageType5)messageType, commandID, payload);
        }

        internal async Task<T?> SendCommand<T>(MessageType5 messageType, int commandID, object? payload = null)
        {
            try
            {
                var client = _socketClient;
                if (client == null)
                {
                    Loger.Warn("SendCommand: No connection");
                    throw new Exception("No connection");
                }

                var payloadJson = payload == null ? string.Empty : JsonSerializer.Serialize(payload);
                Loger.Debug($"SendCommand: sending '{messageType} - {commandID} - {payloadJson}'");

                var messageID = await client.SendCommand((int)messageType, commandID, payloadJson);

                lock (MessageTask)
                {
                    MessageTask[messageID] = null;
                }

                var result = await WaitResponse<T>(messageID);

                if (result == null)
                {
                    Loger.Warn("SendCommand: Failed to get response");
                    throw new Mt5ExecutionException(Mt5ErrorCode.MtApiCustomError, "Response from MetaTrader is null");
                }

                if (result.ErrorCode != 0)
                {
                    if (string.IsNullOrEmpty(result.ErrorMessage))
                    {
                        result.ErrorMessage = ((Mt5ErrorCode)result.ErrorCode).ToString();
                    }
                    var erroinfo = $"SendCommand Response Error :  {result.ErrorCode}-{result.ErrorMessage} . MessageID : {messageID}";
                    Loger.Warn(erroinfo);
                    throw new Mt5ExecutionException((Mt5ErrorCode)result.ErrorCode, erroinfo);
                }

                return result.Value == null ? default : result.Value;
            }
            catch (Exception ex)
            {
                Loger.Error(ex.Message);
            }

            return default;
        }

        private async Task<MtResponse<T>?> WaitResponse<T>(int messageID)
        {
            lock (MessageTask)
            {
                if (!MessageTask.ContainsKey(messageID))
                {
                    return default;
                }
            }

            for (int i = 0; i < 1000; i++)
            {
                lock (MessageTask)
                {
                    if (MessageTask[messageID] != null)
                    {
                        var message = MessageTask[messageID];
                        MessageTask.Remove(messageID);
                        var response = JsonSerializer.Deserialize<MtResponse<T>>(message.Payload);
                        return response;
                    }
                }

                await Task.Delay(10);
            }

            return default;
        }

        #endregion

        #region 事件

        public event EventHandler<MtConnectionEventArgs>? ConnectionStateChanged;
        public event EventHandler<Mt5QuoteEventArgs>? QuoteUpdate;
        public event EventHandler<Mt5OrderEventArgs>? OnOrderOpen;
        public event EventHandler<Mt5OrderEventArgs>? OnPendingOrderOpen;
        public event EventHandler<Mt5OrderEventArgs>? OnPendingOrderFill;
        public event EventHandler<Mt5OrderEventArgs>? OnOrderClose;
        public event EventHandler<Mt5OrderEventArgs>? OnOrderModify;
        public event EventHandler<Mt5OrderEventArgs>? OnOrderDelete;
        public event EventHandler<Mt5BarEventArgs>? OnNewBar;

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
            }
        }

        private void OnQuote(object sender, string symbol, double bid, double ask)
        {
            Loger.Info($"onQuote: {symbol} - {ask} - {bid}");
        }

        private void ProcessEventMessage(MtMessage message)
        {
            Loger.Info($"recived event : {(MessageType5)message.MessageType} - {message.CommandID} - {message.Payload}");

            var eventCommand = (EventCommand)message.CommandID;

            switch (eventCommand)
            {
                case EventCommand.OnTick:
                    ProcessQuoteEventMessage(message);
                    break;
                case EventCommand.OnOrderOpen:
                case EventCommand.OnPendingOrderOpen:
                case EventCommand.OnPendingOrderFill:
                case EventCommand.OnOrderClose:
                case EventCommand.OnOrderModify:
                case EventCommand.OnOrderDelete:
                    ProcessOrderEventMessage(message, eventCommand);
                    break;
                case EventCommand.OnNewBar:
                    ProcessBarEventMessage(message);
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
                    QuoteUpdate?.Invoke(this, new Mt5QuoteEventArgs(quote));
                }
                catch (Exception ex)
                {
                    Loger.Error($"Failed to parse quote event payload: {ex.Message}");
                }
            }
        }

        private void ProcessOrderEventMessage(MtMessage message, EventCommand eventCommand)
        {
            ulong ticket = 0;

            if (!string.IsNullOrEmpty(message.Payload))
            {
                try
                {
                    using var doc = JsonDocument.Parse(message.Payload);
                    if (doc.RootElement.TryGetProperty("Ticket", out var ticketsElement))
                    {
                        ticket = (ulong)ticketsElement.ToLong();
                    }
                    else
                    {
                        Loger.Error($"OrderEvent : Failed to parse Ticket Element");
                    }
                }
                catch (Exception ex)
                {
                    Loger.Error($"Failed to parse event payload: {ex.Message}");
                }
            }

            var eventArgs = new Mt5OrderEventArgs(eventCommand, ticket);

            switch (eventCommand)
            {
                case EventCommand.OnOrderOpen:
                    OnOrderOpen?.Invoke(this, eventArgs);
                    break;
                case EventCommand.OnPendingOrderOpen:
                    OnPendingOrderOpen?.Invoke(this, eventArgs);
                    break;
                case EventCommand.OnPendingOrderFill:
                    OnPendingOrderFill?.Invoke(this, eventArgs);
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

        private void ProcessBarEventMessage(MtMessage message)
        {
            if (!string.IsNullOrEmpty(message.Payload))
            {
                try
                {
                    using var doc = JsonDocument.Parse(message.Payload);
                    var root = doc.RootElement;

                    var bar = new MtBar
                    {
                        Symbol = root.TryGetProperty("Symbol", out var symbolProp) ? symbolProp.GetString() ?? string.Empty : string.Empty,
                        TimeFrame = root.TryGetProperty("Timeframe", out var timeframeProp) ? timeframeProp.GetInt32() : 0
                    };

                    var rates = new MqlRates();

                    if (root.TryGetProperty("MtTime", out var mtTimeProp))
                        rates.MtTime = mtTimeProp.GetInt64();
                    if (root.TryGetProperty("Open", out var openProp))
                        rates.Open = openProp.GetDouble();
                    if (root.TryGetProperty("High", out var highProp))
                        rates.High = highProp.GetDouble();
                    if (root.TryGetProperty("Low", out var lowProp))
                        rates.Low = lowProp.GetDouble();
                    if (root.TryGetProperty("Close", out var closeProp))
                        rates.Close = closeProp.GetDouble();
                    if (root.TryGetProperty("TickVolume", out var tickVolumeProp))
                        rates.TickVolume = tickVolumeProp.GetInt64();
                    if (root.TryGetProperty("Spread", out var spreadProp))
                        rates.Spread = spreadProp.GetInt32();
                    if (root.TryGetProperty("RealVolume", out var realVolumeProp))
                        rates.RealVolume = realVolumeProp.GetInt64();

                    bar.Rates.Add(rates);

                    OnNewBar?.Invoke(this, new Mt5BarEventArgs(bar));
                }
                catch (Exception ex)
                {
                    Loger.Error($"Failed to parse bar event payload: {ex.Message}");
                }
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
            return null;
        }

        public override bool CloseOrder(long ticket)
        {
            return false;
        }

        public async Task CloseOrderAll()
        {
            //await  PositionCloseAll();
        }

        private MtOrder GetOrder(long deal)
        {
            var order = new MtOrder();
            return order;
        }

        #endregion
    }
}
