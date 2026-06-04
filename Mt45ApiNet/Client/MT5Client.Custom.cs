using Mt45ApiNet.MtApi5;
using Mt45ApiNet.MtModel;
using NewLife;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 自定义命令相关方法 - CustomCommand
    /// </summary>
    public partial class MT5Client
    {
        #region Custom

        public async Task<bool> Subscribe(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol } };
            return await SendCommand<bool>(MessageType5.Custom, CustomCommand.Subscribe.ToInt(), cmdParams);
        }

        public async Task<bool> UnSubscribe(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol } };
            return await SendCommand<bool>(MessageType5.Custom, CustomCommand.DiSubscribe.ToInt(), cmdParams);
        }

        public async Task<bool> UnSubscribeAll()
        {
            return await SendCommand<bool>(MessageType5.Custom, CustomCommand.DiSubscribeAll.ToInt());
        }

        public async Task<List<string>?> Subscribed()
        {
            return await SendCommand<List<string>>(MessageType5.Custom, CustomCommand.Subscribed.ToInt());
        }

        public async Task<MtTick?> GetQuote(string symbol)
        {
            Dictionary<string, object> cmdParams = new() { { "Symbol", symbol } };
            return await SendCommand<MtTick>(MessageType5.Custom, CustomCommand.GetQuote.ToInt(), cmdParams);
        }

        #endregion
    }
}
