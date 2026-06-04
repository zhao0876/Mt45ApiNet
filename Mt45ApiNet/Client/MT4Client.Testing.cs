using Mt45ApiNet.MtApi4;
using Mt45ApiNet.MtApi4.MtProtocol.ICustomRequest;
using Mt45ApiNet.MtModel;
using NewLife;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    /// <summary>
    /// 测试相关方法
    /// </summary>
    public partial class MT4Client
    {
        #region Backtesting functions

        public async Task UnlockTicks()
        {
            await SendCommand<object>(MessageType.Testing, TestingCommand.UnlockTicks.ToInt());
        }

        #endregion
    }
}
