using Mt45ApiNet.MtApi4;
using Mt45ApiNet.MtModel;
using NewLife.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using TouchSocket;
using TouchSocket.Core;
using TouchSocket.Sockets;
using TcpClient = TouchSocket.Sockets.TcpClient;



namespace Mt45ApiNet
{
    public class MtSocketClient
    {

        public event EventHandler<EventArgs>? ConnectionFailed;
        public event EventHandler<EventArgs>? Disconnected;
        public event EventHandler<MtMessage>? MtMessageReceived;

        private readonly TcpClient ws_;
        private readonly string host_;
        private readonly int port_;
        private readonly byte[] buf_ = new byte[10000];
        private readonly Queue<MtMessage> pendingMessages_ = [];

        private readonly Thread receiveThread_;
        private readonly Thread sendThread_;
        private readonly EventWaitHandle sendWaiter_ = new AutoResetEvent(false);

        private int _nextCommandId = 1;
        private int nextCommandId { get { return _nextCommandId++; } }
        private readonly Dictionary<int, CommandTask> tasks_ = [];

        public IMtLogger Loger;



        Encoding encoding;
        private readonly List<byte> messageBuffer_ = new List<byte>();
        private const int MaxBufferSize = 1024 * 1024; // 1MB buffer limit
        public MtSocketClient(string host, int port, IMtLogger loger = null)
        {
            Loger = loger == null ? new MtLoger() : loger;

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            encoding = Encoding.GetEncoding("gbk");

            host_ = host;
            port_ = port;


            ws_ = new TcpClient();
            ws_.Received += OnReceive;
            ws_.Connected += OnConnected;
            ws_.Closed += OnDisConnected;
        }

        private async Task Send(string text)
        {
            if (ws_ == null || !ws_.Online)
            {
                Loger.Error($"MtSocketClient.Send: socket not online");
                return;
            }
            await ws_.SendAsync(text + "\r\n");

            Loger.Debug($"MtSocketClient.Send: {text}");

        }
        public async Task Send(MtMessage message)
        {

            var msg = message.Serialize();

            await Send(msg);

        }


        public async Task<int> SendCommand(int messageType, int commandID, string payload)
        {

            MtMessage command = new MtMessage
            {
                MessageType= messageType,
                CommandID= commandID,
                MessageID=nextCommandId,
                Payload= payload
            };
            await Send(command);


            //由外部处理返回的数据
            return command.MessageID;

            //var response = commandTask.WaitResponse(10000); // 10 sec
            //lock (tasks_)
            //{
            //    tasks_.Remove(commandId);
            //}

            //return response;
        }

        private Task OnConnected(object client, ConnectedEventArgs e)
        {
            Task.Factory.StartNew(CheckConnect);
            return EasyTask.CompletedTask;
        }

        private Task OnDisConnected(object client, ClosedEventArgs e)
        {
            Disconnected?.Invoke(this, EventArgs.Empty);
            return EasyTask.CompletedTask;
        }

        private Task OnReceive(object client, ReceivedDataEventArgs args)
        {
            var state = args.State;

            var text = args.Memory.Span.ToString(encoding);



            // Add received bytes to buffer
            messageBuffer_.AddRange(args.Memory.Span.ToArray());
            Loger.Debug($"MtSocketClient.OnReceive: Received {args.Memory.Length} bytes, buffer now {messageBuffer_.Count} bytes");


            if (messageBuffer_.Count == 0)
            {
                Loger.Warn("MtSocketClient.OnReceive: Invalid message (null or empty)");
                return Task.CompletedTask;
            }

            // Check buffer overflow
            if (messageBuffer_.Count > MaxBufferSize)
            {
                Loger.Error("MtSocketClient.OnReceive: Buffer overflow, clearing buffer");
                messageBuffer_.Clear();
                return Task.CompletedTask;
            }

            // Process all complete messages
            byte[] delimiter = encoding.GetBytes("\r\n");
            int delimiterIndex;
            while ((delimiterIndex = FindDelimiterIndex(messageBuffer_, delimiter)) != -1)
            {
                // Extract complete message bytes
                byte[] messageBytes = messageBuffer_.GetRange(0, delimiterIndex).ToArray();
                // Remove processed message and delimiter from buffer
                messageBuffer_.RemoveRange(0, delimiterIndex + delimiter.Length);
                // Convert to string and process
                string completeMessage = encoding.GetString(messageBytes);
                Loger.Debug($"MtSocketClient.OnReceive: Processing complete message: {completeMessage}");
                ProcessMessage(completeMessage);
            }

            return EasyTask.CompletedTask;
        }

        private int FindDelimiterIndex(List<byte> buffer, byte[] delimiter)
        {
            if (buffer.Count < delimiter.Length)
                return -1;

            for (int i = 0; i <= buffer.Count - delimiter.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < delimiter.Length; j++)
                {
                    if (buffer[i + j] != delimiter[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match)
                    return i;
            }
            return -1;
        }

        private Task ProcessMessage(string msg)
        {

            var pieces = msg.Split("|");

            if (pieces.Length != 4
                || string.IsNullOrEmpty(pieces[0])
                || string.IsNullOrEmpty(pieces[1])
                || string.IsNullOrEmpty(pieces[2]))
            {
                Loger.Warn("MtSocketClient.OnReceive: Invalid message format.");
                return Task.CompletedTask;
            }

            MtMessage mtMessage = new MtMessage();

            int parseValue = 0;

            if (int.TryParse(pieces[0],out parseValue))
            {
                mtMessage.MessageType = parseValue;
            }
            else
            {
                Loger.Error($"MtSocketClient.OnReceive: Parse MessageType failed. {pieces[0]} ");
                return Task.CompletedTask;
            }

            if (int.TryParse(pieces[1], out parseValue))
            {
                mtMessage.CommandID = parseValue;
            }
            else
            {
                Loger.Error($"MtSocketClient.OnReceive: Parse CommandType failed. {pieces[1]} ");
                return Task.CompletedTask;
            }

            if (int.TryParse(pieces[2], out parseValue))
            {
                mtMessage.MessageID = parseValue;
            }
            else
            {
                Loger.Error($"MtSocketClient.OnReceive: Parse MessageID failed. {pieces[2]}");
                return Task.CompletedTask;
            }

            mtMessage.Payload = pieces[3];

            MtMessageReceived?.Invoke(this,mtMessage);

            return EasyTask.CompletedTask;




        }



        public async Task Connect()
        {
            Loger.Debug($"MtSocketClient.Connect: started to {host_}:{port_}");

            try
            {
                //await ws_.ConnectAsync($"{host_}:{port_}", 2000);

                var config = new TouchSocketConfig();
                config.SetRemoteIPHost($"tcp://{host_}:{port_}");
                  config.ConfigurePlugins(a =>
                  {
                      a.UseReconnection<TcpClient>(options =>
                      {
                          options.PollingInterval = TimeSpan.FromSeconds(1);
                      });

                  });
                  config.ConfigureContainer(a =>
                  {
                      //a.AddConsoleLogger();//添加一个日志注入
                  });


                await ws_.SetupAsync(config);
                await ws_.ConnectAsync();
            }
            catch (Exception ex)
            {
                Loger.Error($"MtSocketClient.Connect failed: {ex.Message}");
                throw new Exception($"Failed connection to {host_}:{port_}");
            }
            Loger.Debug($"MtSocketClient.Connect: success.");
        }

        public async void Disconnect()
        {
            Loger.Debug($"MtSocketClient.Disconnect: {host_}:{port_}");

            try
            {
                if (ws_.Online)
                    await ws_.CloseAsync();
                ws_.Dispose();
            }
            catch (Exception ex)
            {
                Loger.Warn($"MtSocketClient.Disconnect: {ex.Message}");
            }
            Loger.Debug($"MtSocketClient.Disconnect: success");

            

        }


        private void CheckConnect()
        {

            //while (true)
            //{
            //    Thread.Sleep(1000);
            //    if (ws_ == null || !ws_.Online)
            //    {
            //  //      OnDisConnected(this, new ClosedEventArgs(false, "lost connect"));
            //        return;
            //    }

                

            //}
        }




    }






    internal class CommandTask
    {
        private readonly EventWaitHandle responseWaiter_ = new AutoResetEvent(false);
        private string? response_;
        private readonly object locker_ = new();

        public string? WaitResponse(int time)
        {
            responseWaiter_.WaitOne(time);
            lock (locker_)
            {
                return response_;
            }
        }

        public void SetResponse(string result)
        {
            lock (locker_)
            {
                response_ = result;
            }
            responseWaiter_.Set();
        }
    }

    public class MtMessageEventArgs(MtMessage msg) 
    {
        public MtMessage Message { get; } = msg;
    }



}
