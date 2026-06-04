using Mt45ApiNet.MtModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.Client
{
    public abstract class MTClient
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public abstract bool Connected { get; }

        public abstract long LocalAccountID { get; set; }
        public abstract long AccountID { get; }
        //public abstract string AccountName { get; }
        public abstract string Server { get; }

        #region 连接


        public abstract void DisConnect();


        #endregion


        #region 交易

        public abstract MtOrder OpenOrder(MtOrder order);
        public abstract bool CloseOrder(long ticket);
        #endregion

        #region 事件
        public event EventHandler<TradeEventArgs>? OnOrderOpen;
        public event EventHandler<TradeEventArgs>? OnOrderClose;
        public event EventHandler<DisconnectEventArgs>? OnDisconnect;


        private protected void DisconnectEvent()
        {
            OnDisconnect?.Invoke(this,new DisconnectEventArgs(this));
        }

        private protected void OrderOpenEvent(MtOrder order)
        {
            OnOrderOpen?.Invoke(this, new TradeEventArgs(AccountID,order));
        }
        private protected void OrderCloseEvent(MtOrder order)
        {
            OnOrderClose?.Invoke(this, new TradeEventArgs(AccountID, order));
        }
        #endregion
    }


    public class DisconnectEventArgs : EventArgs
    {
        public MTClient Client { get; set; }
        public DisconnectEventArgs(MTClient client)
        {
            Client=client;
        }
    }


    public class TradeEventArgs:EventArgs
    {
        public long AccountID { get; set;}
        public MtOrder Order { get; set;}


        public TradeEventArgs(long account, MtOrder order)
        {
            AccountID = account;
            Order = order;
        }





    }


}
