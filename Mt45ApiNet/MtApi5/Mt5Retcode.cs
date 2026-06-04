using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtApi5
{
    /// <summary>
    /// MT5 Trade Return Codes Enum
    /// </summary>
    public enum Mt5Retcode
    {
        /// <summary>
        /// Requote
        /// </summary>
        TRADE_RETCODE_REQUOTE = 10004,

        /// <summary>
        /// Request rejected
        /// </summary>
        TRADE_RETCODE_REJECT = 10006,

        /// <summary>
        /// Request canceled by trader
        /// </summary>
        TRADE_RETCODE_CANCEL = 10007,

        /// <summary>
        /// Order placed
        /// </summary>
        TRADE_RETCODE_PLACED = 10008,

        /// <summary>
        /// Request completed
        /// </summary>
        TRADE_RETCODE_DONE = 10009,

        /// <summary>
        /// Only part of the request was completed
        /// </summary>
        TRADE_RETCODE_DONE_PARTIAL = 10010,

        /// <summary>
        /// Request processing error
        /// </summary>
        TRADE_RETCODE_ERROR = 10011,

        /// <summary>
        /// Request canceled by timeout
        /// </summary>
        TRADE_RETCODE_TIMEOUT = 10012,

        /// <summary>
        /// Invalid request
        /// </summary>
        TRADE_RETCODE_INVALID = 10013,

        /// <summary>
        /// Invalid volume in the request
        /// </summary>
        TRADE_RETCODE_INVALID_VOLUME = 10014,

        /// <summary>
        /// Invalid price in the request
        /// </summary>
        TRADE_RETCODE_INVALID_PRICE = 10015,

        /// <summary>
        /// Invalid stops in the request
        /// </summary>
        TRADE_RETCODE_INVALID_STOPS = 10016,

        /// <summary>
        /// Trade is disabled
        /// </summary>
        TRADE_RETCODE_TRADE_DISABLED = 10017,

        /// <summary>
        /// Market is closed
        /// </summary>
        TRADE_RETCODE_MARKET_CLOSED = 10018,

        /// <summary>
        /// There is not enough money to complete the request
        /// </summary>
        TRADE_RETCODE_NO_MONEY = 10019,

        /// <summary>
        /// Prices changed
        /// </summary>
        TRADE_RETCODE_PRICE_CHANGED = 10020,

        /// <summary>
        /// There are no quotes to process the request
        /// </summary>
        TRADE_RETCODE_PRICE_OFF = 10021,

        /// <summary>
        /// Invalid order expiration date in the request
        /// </summary>
        TRADE_RETCODE_INVALID_EXPIRATION = 10022,

        /// <summary>
        /// Order state changed
        /// </summary>
        TRADE_RETCODE_ORDER_CHANGED = 10023,

        /// <summary>
        /// Too frequent requests
        /// </summary>
        TRADE_RETCODE_TOO_MANY_REQUESTS = 10024,

        /// <summary>
        /// No changes in request
        /// </summary>
        TRADE_RETCODE_NO_CHANGES = 10025,

        /// <summary>
        /// Autotrading disabled by server
        /// </summary>
        TRADE_RETCODE_SERVER_DISABLES_AT = 10026,

        /// <summary>
        /// Autotrading disabled by client terminal
        /// </summary>
        TRADE_RETCODE_CLIENT_DISABLES_AT = 10027,

        /// <summary>
        /// Request locked for processing
        /// </summary>
        TRADE_RETCODE_LOCKED = 10028,

        /// <summary>
        /// Order or position frozen
        /// </summary>
        TRADE_RETCODE_FROZEN = 10029,

        /// <summary>
        /// Invalid order filling type
        /// </summary>
        TRADE_RETCODE_INVALID_FILL = 10030,

        /// <summary>
        /// No connection with the trade server
        /// </summary>
        TRADE_RETCODE_CONNECTION = 10031,

        /// <summary>
        /// Operation is allowed only for live accounts
        /// </summary>
        TRADE_RETCODE_ONLY_REAL = 10032,

        /// <summary>
        /// The number of pending orders has reached the limit
        /// </summary>
        TRADE_RETCODE_LIMIT_ORDERS = 10033,

        /// <summary>
        /// The volume of orders and positions for the symbol has reached the limit
        /// </summary>
        TRADE_RETCODE_LIMIT_VOLUME = 10034,

        /// <summary>
        /// Incorrect or prohibited order type
        /// </summary>
        TRADE_RETCODE_INVALID_ORDER = 10035,

        /// <summary>
        /// Position with the specified POSITION_IDENTIFIER has already been closed
        /// </summary>
        TRADE_RETCODE_POSITION_CLOSED = 10036,

        /// <summary>
        /// A close volume exceeds the current position volume
        /// </summary>
        TRADE_RETCODE_INVALID_CLOSE_VOLUME = 10038,

        /// <summary>
        /// A close order already exists for a specified position. This may happen when working in the hedging system:
        /// •when attempting to close a position with an opposite one, while close orders for the position already exist
        /// •when attempting to fully or partially close a position if the total volume of the already present close orders and the newly placed one exceeds the current position volume
        /// </summary>
        TRADE_RETCODE_CLOSE_ORDER_EXIST = 10039,

        /// <summary>
        /// The number of open positions simultaneously present on an account can be limited by the server settings. After a limit is reached, the server returns the TRADE_RETCODE_LIMIT_POSITIONS error when attempting to place an order. The limitation operates differently depending on the position accounting type:
        /// •Netting — number of open positions is considered. When a limit is reached, the platform does not let placing new orders whose execution may increase the number of open positions. In fact, the platform allows placing orders only for the symbols that already have open positions. The current pending orders are not considered since their execution may lead to changes in the current positions but it cannot increase their number.
        /// •Hedging — pending orders are considered together with open positions, since a pending order activation always leads to opening a new position. When a limit is reached, the platform does not allow placing both new market orders for opening positions and pending orders.
        /// </summary>
        TRADE_RETCODE_LIMIT_POSITIONS = 10040,

        /// <summary>
        /// The pending order activation request is rejected, the order is canceled
        /// </summary>
        TRADE_RETCODE_REJECT_CANCEL = 10041,

        /// <summary>
        /// The request is rejected, because the "Only long positions are allowed" rule is set for the symbol (POSITION_TYPE_BUY)
        /// </summary>
        TRADE_RETCODE_LONG_ONLY = 10042,

        /// <summary>
        /// The request is rejected, because the "Only short positions are allowed" rule is set for the symbol (POSITION_TYPE_SELL)
        /// </summary>
        TRADE_RETCODE_SHORT_ONLY = 10043,

        /// <summary>
        /// The request is rejected, because the "Only position closing is allowed" rule is set for the symbol
        /// </summary>
        TRADE_RETCODE_CLOSE_ONLY = 10044,

        /// <summary>
        /// The request is rejected, because "Position closing is allowed only by FIFO rule" flag is set for the trading account (ACCOUNT_FIFO_CLOSE=true)
        /// </summary>
        TRADE_RETCODE_FIFO_CLOSE = 10045,

        /// <summary>
        /// The request is rejected, because the "Opposite positions on a single symbol are disabled" rule is set for the trading account. For example, if the account has a Buy position, then a user cannot open a Sell position or place a pending sell order. The rule is only applied to accounts with hedging accounting system (ACCOUNT_MARGIN_MODE=ACCOUNT_MARGIN_MODE_RETAIL_HEDGING).
        /// </summary>
        TRADE_RETCODE_HEDGE_PROHIBITED = 10046
    }
}
