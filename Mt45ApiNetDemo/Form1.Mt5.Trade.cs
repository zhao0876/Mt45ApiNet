using Mt45ApiNet;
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
    public partial class Form1
    {
        #region Trade

        private async void button_OrderSend5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var request = BuildTradeRequest();
            if (request == null) return;

            var result = await MT5.OrderSend(request);
            if (result != null)
            {
                Log($"MT5.OrderSend: Retcode={result.Retcode}, Order={result.Order}, Deal={result.Deal}, Volume={result.Volume}, Price={result.Price}, Comment={result.Comment}");
            }
            else
            {
                Log("MT5.OrderSend: failed");
            }
        }

        private async void button_OrderSendAsync5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var request = BuildTradeRequest();
            if (request == null) return;

            var result = await MT5.OrderSendAsync(request);
            if (result != null)
            {
                Log($"MT5.OrderSendAsync: Retcode={result.Retcode}, Order={result.Order}, Deal={result.Deal}, Volume={result.Volume}, Price={result.Price}, Comment={result.Comment}");
            }
            else
            {
                Log("MT5.OrderSendAsync: failed");
            }
        }

        private async void button_OrderCheck5_Click(object sender, EventArgs e)
        {
            if (!CheckMt5Connect()) return;

            var request = BuildTradeRequest();
            if (request == null) return;

            var result = await MT5.OrderCheck(request);
            if (result != null)
            {
                Log($"MT5.OrderCheck: Retcode={result.Retcode}, Balance={result.Balance}, Equity={result.Equity}, Margin={result.Margin}, Comment={result.Comment}");
            }
            else
            {
                Log("MT5.OrderCheck: failed");
            }
        }


        private Mt5MqlTradeRequest? BuildTradeRequest()
        {
            var request = new Mt5MqlTradeRequest();

            var actionStr = comboBox_Trade_Action5.Text;
            if (string.IsNullOrEmpty(actionStr))
            {
                Log("Action is required, please select Trade Action");
                return null;
            }

            if (!Enum.TryParse(typeof(ENUM_TRADE_REQUEST_ACTIONS), actionStr, out var action))
            {
                Log($"Invalid Action: {actionStr}");
                return null;
            }
            request.Action = (ENUM_TRADE_REQUEST_ACTIONS)action;

            var typeStr = comboBox_Trade_Type5.Text;
            if (!string.IsNullOrEmpty(typeStr))
            {
                if (Enum.TryParse(typeof(ENUM_ORDER_TYPE), typeStr, out var orderType))
                {
                    request.Type = (ENUM_ORDER_TYPE)orderType;
                }
            }

            request.Symbol = textBox_Trade_Symbol5.Text ?? string.Empty;

            if (!string.IsNullOrEmpty(textBox_Trade_Volume5.Text))
            {
                if (double.TryParse(textBox_Trade_Volume5.Text, out var volume))
                {
                    request.Volume = volume;
                }
            }

            if (!string.IsNullOrEmpty(textBox_Trade_Price5.Text))
            {
                if (double.TryParse(textBox_Trade_Price5.Text, out var price))
                {
                    request.Price = price;
                }
            }

            if (!string.IsNullOrEmpty(textBox_Trade_SL5.Text))
            {
                if (double.TryParse(textBox_Trade_SL5.Text, out var sl))
                {
                    request.Sl = sl;
                }
            }

            if (!string.IsNullOrEmpty(textBox_Trade_TP5.Text))
            {
                if (double.TryParse(textBox_Trade_TP5.Text, out var tp))
                {
                    request.Tp = tp;
                }
            }

            if (!string.IsNullOrEmpty(textBox_Trade_Ticket5.Text))
            {
                if (ulong.TryParse(textBox_Trade_Ticket5.Text, out var ticket))
                {
                    request.Position = ticket;
                }
            }

            if (!string.IsNullOrEmpty(textBox_Trade_Comment5.Text))
            {
                request.Comment = textBox_Trade_Comment5.Text;
            }

            if (!string.IsNullOrEmpty(textBox_Trade_Magic5.Text))
            {
                if (ulong.TryParse(textBox_Trade_Magic5.Text, out var magic))
                {
                    request.Magic = magic;
                }
            }

            if (!string.IsNullOrEmpty(textBox_Trade_Deviation5.Text))
            {
                if (ulong.TryParse(textBox_Trade_Deviation5.Text, out var deviation))
                {
                    request.Deviation = deviation;
                }
            }

            var tradeAction = (ENUM_TRADE_REQUEST_ACTIONS)action;
            switch (tradeAction)
            {
                case ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_DEAL:
                    if (string.IsNullOrEmpty(request.Symbol))
                    {
                        Log("Symbol is required for TRADE_ACTION_DEAL");
                        return null;
                    }
                    if (request.Volume <= 0)
                    {
                        Log("Volume is required and must be greater than 0 for TRADE_ACTION_DEAL");
                        return null;
                    }
                    if (string.IsNullOrEmpty(typeStr))
                    {
                        Log("Type is required for TRADE_ACTION_DEAL");
                        return null;
                    }
                    break;

                case ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_PENDING:
                    if (string.IsNullOrEmpty(request.Symbol))
                    {
                        Log("Symbol is required for TRADE_ACTION_PENDING");
                        return null;
                    }
                    if (request.Volume <= 0)
                    {
                        Log("Volume is required and must be greater than 0 for TRADE_ACTION_PENDING");
                        return null;
                    }
                    if (string.IsNullOrEmpty(typeStr))
                    {
                        Log("Type is required for TRADE_ACTION_PENDING");
                        return null;
                    }
                    if (request.Price <= 0)
                    {
                        Log("Price is required and must be greater than 0 for TRADE_ACTION_PENDING");
                        return null;
                    }

                    request.Stoplimit = request.Price;

                    break;

                case ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_SLTP:
                    if (request.Position == 0)
                    {
                        Log("Ticket (Position) is required for TRADE_ACTION_SLTP");
                        return null;
                    }
                    if (request.Sl <= 0 && request.Tp <= 0)
                    {
                        Log("At least one of SL or TP must be set for TRADE_ACTION_SLTP");
                        return null;
                    }
                    break;

                case ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_MODIFY:
                    if (request.Position == 0)
                    {
                        Log("Ticket (Order) is required for TRADE_ACTION_MODIFY");
                        return null;
                    }
                    break;

                case ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_REMOVE:
                    if (request.Position == 0)
                    {
                        Log("Ticket (Order) is required for TRADE_ACTION_REMOVE");
                        return null;
                    }
                    break;

                case ENUM_TRADE_REQUEST_ACTIONS.TRADE_ACTION_CLOSE_BY:
                    if (request.Position == 0)
                    {
                        Log("Ticket (Position) is required for TRADE_ACTION_CLOSE_BY");
                        return null;
                    }
                    break;
            }

            return request;
        }

        #endregion
    }
}