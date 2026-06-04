using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtApi4
{
    public enum EnumAlignMode
    {
        ALIGN_LEFT = 1,
        ALIGN_CENTER = 2,
        ALIGN_RIGHT = 0
    }

    public enum EnumChartEvent
    {
        CHARTEVENT_KEYDOWN = 0,
        CHARTEVENT_MOUSE_MOVE = 10,
        CHARTEVENT_OBJECT_CREATE = 7,
        CHARTEVENT_OBJECT_CHANGE = 8,
        CHARTEVENT_OBJECT_DELETE = 6,
        CHARTEVENT_CLICK = 4,
        CHARTEVENT_OBJECT_CLICK = 1,
        CHARTEVENT_OBJECT_DRAG = 2,
        CHARTEVENT_OBJECT_ENDEDIT = 3,
        CHARTEVENT_CHART_CHANGE = 9,
        CHARTEVENT_CUSTOM = 1000,
        CHARTEVENT_CUSTOM_LAST = 66534
    }



    public enum EnumChartPropertyDouble
    {
        CHART_SHIFT_SIZE = 3,     // 零K线距右边界的缩进比例(%)，取值范围10-50
        CHART_FIXED_POSITION = 41,    // 图表距左边界的固定位置(%)，仅关闭自动滚动时生效
        CHART_FIXED_MAX = 8,     // 图表固定最大值
        CHART_FIXED_MIN = 9,     // 图表固定最小值
        CHART_POINTS_PER_BAR = 11,    // 每根K线的点数刻度
        CHART_PRICE_MIN = 108,   // 图表最小值（只读，modifier为子窗口编号）
        CHART_PRICE_MAX = 109    // 图表最大值（只读，modifier为子窗口编号）
    }

    public enum EnumChartPropertyInteger
    {
        // -------------------------- 基础行为控制 --------------------------
        CHART_MODE = 0,    // 图表类型（蜡烛图/柱状图/折线图），对应ENUM_CHART_MODE
        CHART_FOREGROUND = 1,    // 价格图表是否显示在前景
        CHART_SHIFT = 2,    // 价格图表距右边界的缩进模式
        CHART_AUTOSCROLL = 4,    // 图表自动向右滚动模式
        CHART_SCALE = 5,    // 图表缩放比例（0-5）
        CHART_SCALEFIX = 6,    // 固定缩放模式
        CHART_SCALEFIX_11 = 7,    // 1:1缩放模式
        CHART_SCALE_PT_PER_BAR = 10,   // 按每根K线点数指定缩放比例
        CHART_SHOW_OHLC = 12,   // 在左上角显示OHLC值
        CHART_SHOW_BID_LINE = 13,   // 显示Bid价格水平线
        CHART_SHOW_ASK_LINE = 14,   // 显示Ask价格水平线
        CHART_SHOW_LAST_LINE = 15,   // 显示Last价格水平线
        CHART_SHOW_PERIOD_SEP = 16,   // 显示周期间的垂直分隔线
        CHART_SHOW_GRID = 17,   // 显示图表网格
        CHART_SHOW_VOLUMES = 18,   // 显示成交量，对应ENUM_CHART_VOLUME_MODE
        CHART_SHOW_OBJECT_DESCR = 19,   // 显示对象的文本描述（部分对象不支持）

        // -------------------------- 颜色配置 --------------------------
        CHART_COLOR_BACKGROUND = 21,   // 图表背景色
        CHART_COLOR_FOREGROUND = 22,   // 坐标轴/刻度/OHLC线颜色
        CHART_COLOR_GRID = 23,   // 网格颜色
        CHART_COLOR_VOLUME = 24,   // 成交量和开单水平颜色
        CHART_COLOR_CHART_UP = 25,   // 上涨K线/阳线蜡烛图的阴影和边框色
        CHART_COLOR_CHART_DOWN = 26,   // 下跌K线/阴线蜡烛图的阴影和边框色
        CHART_COLOR_CHART_LINE = 27,   // 折线图颜色/十字星蜡烛图颜色
        CHART_COLOR_CANDLE_BULL = 28,   // 阳线蜡烛图实体颜色
        CHART_COLOR_CANDLE_BEAR = 29,   // 阴线蜡烛图实体颜色
        CHART_COLOR_BID = 30,   // Bid价格水平颜色
        CHART_COLOR_ASK = 31,   // Ask价格水平颜色
        CHART_COLOR_LAST = 32,   // 最新成交价（Last）线颜色
        CHART_COLOR_STOP_LEVEL = 33,   // 止损/止盈水平颜色

        // -------------------------- 交易相关显示 --------------------------
        CHART_SHOW_TRADE_LEVELS = 34,   // 显示图表中的交易水平（订单/止损/止盈/挂单）
        CHART_BRING_TO_TOP = 35,   // 将图表显示在其他图表顶层（bool，无修饰符）
        CHART_SHOW_DATE_SCALE = 36,   // 显示图表时间刻度
        CHART_SHOW_PRICE_SCALE = 37,   // 显示图表价格刻度

        // -------------------------- 事件通知 --------------------------
        CHART_EVENT_OBJECT_CREATE = 38,   // 发送对象创建事件通知
        CHART_EVENT_OBJECT_DELETE = 39,   // 发送对象删除事件通知
        CHART_EVENT_MOUSE_MOVE = 40,   // 发送鼠标移动/点击事件通知

        // -------------------------- 交互控制 --------------------------
        CHART_MOUSE_SCROLL = 42,   // 允许鼠标左键水平滚动图表
        CHART_DRAG_TRADE_LEVELS = 43,   // 允许鼠标拖动交易水平
        CHART_QUICK_NAVIGATION = 45,   // 允许图表拦截空格/回车激活快速导航栏

        // -------------------------- 只读属性（r/o） --------------------------
        CHART_VISIBLE_BARS = 100,  // 图表可显示的K线数量（只读）
        CHART_WINDOWS_TOTAL = 101,  // 图表窗口总数（含指标子窗口，只读）
        CHART_WINDOW_IS_VISIBLE = 102,  // 子窗口可见性（只读，modifier为子窗口编号）
        CHART_WINDOW_HANDLE = 103,  // 图表窗口句柄（HWND，只读）
        CHART_FIRST_VISIBLE_BAR = 104,  // 第一个可见K线的编号（只读）
        CHART_WIDTH_IN_BARS = 105,  // 图表宽度（以K线数计，只读）
        CHART_WIDTH_IN_PIXELS = 106,  // 图表宽度（以像素计，只读）
        CHART_HEIGHT_IN_PIXELS = 107,  // 图表高度（以像素计，modifier为子窗口编号）
        CHART_WINDOW_YDISTANCE = 110,  // 子窗口上边框与主窗口上边框的垂直距离（像素，只读，modifier为子窗口编号）
        CHART_IS_OFFLINE = 112   // 图表是否为离线模式
    }

    public enum EnumChartPropertyString
    {
        CHART_COMMENT = 20
    }

    enum EnumColorFormat
    {
        COLOR_FORMAT_XRGB_NOALPHA = 0, //The component of the alpha channel is ignored
        COLOR_FORMAT_ARGB_RAW = 1, //Color components are not handled by the terminal (must be correctly set by the user)
        COLOR_FORMAT_ARGB_NORMALIZE = 2  //Color components are handled by the terminal
    }

    public enum EnumObject
    {
        OBJ_VLINE = 0, //Vertical Line
        OBJ_HLINE = 1, //Horizontal Line
        OBJ_TREND = 2, //Trend Line
        BJ_TRENDBYANGLE = 3, //Trend Line By Angle
        OBJ_CYCLES = 20, //Cycle Lines
        OBJ_CHANNEL = 5, //Equidistant Channel
        OBJ_STDDEVCHANNEL = 6, //Standard Deviation Channel
        OBJ_REGRESSION = 4, //Linear Regression Channel
        OBJ_PITCHFORK = 19, //Andrews Pitchfork
        OBJ_GANNLINE = 7, //Gann Line
        OBJ_GANNFAN = 8, //Gann Fan
        OBJ_GANNGRID = 9, //Gann Grid
        OBJ_FIBO = 10, //Fibonacci Retracement
        OBJ_FIBOTIMES = 11, //Fibonacci Time Zones
        OBJ_FIBOFAN = 12, //Fibonacci Fan
        OBJ_FIBOARC = 13, //Fibonacci Arcs
        OBJ_FIBOCHANNEL = 15, //Fibonacci Channel
        OBJ_EXPANSION = 14, //Fibonacci Expansion
        OBJ_RECTANGLE = 16, //Rectangle
        OBJ_TRIANGLE = 17, //Triangle
        OBJ_ELLIPSE = 18, //Ellipse
        OBJ_ARROW_THUMB_UP = 29, //Thumbs Up
        OBJ_ARROW_THUMB_DOWN = 30, //Thumbs Down
        OBJ_ARROW_UP = 31, //Arrow Up
        OBJ_ARROW_DOWN = 32, //Arrow Down
        OBJ_ARROW_STOP = 33, //Stop Sign
        OBJ_ARROW_CHECK = 34, //Check Sign
        OBJ_ARROW_LEFT_PRICE = 35, //Left Price Label
        OBJ_ARROW_RIGHT_PRICE = 36, //Right Price Label
        OBJ_ARROW_BUY = 37, //Buy Sign
        OBJ_ARROW_SELL = 38, //Sell Sign
        OBJ_ARROW = 22, //Arrow
        OBJ_TEXT = 21, //Text
        OBJ_LABEL = 23, //Label
        OBJ_BUTTON = 25, //Button
        OBJ_BITMAP = 26, //Bitmap
        OBJ_BITMAP_LABEL = 24, //Bitmap Label
        OBJ_EDIT = 27, //Edit
        OBJ_EVENT = 42, //The "Event" object corresponding to an event in the economic calendar
        OBJ_RECTANGLE_LABEL = 28 //The "Rectangle label" object for creating and designing the custom graphical interface.
    }

    public enum EnumObjectPropertyDouble
    {
        OBJPROP_PRICE = 20, // Price coordinate
        OBJPROP_LEVELVALUE = 204, // Level value
        OBJPROP_SCALE = 12, // Scale (properties of Gann objects, Fibonacci Arcs and Ellipse)
        OBJPROP_ANGLE = 13, // Angle.  For the objects with no angle specified, created from a program, the value is equal to EMPTY_VALUE
        OBJPROP_DEVIATION = 16, // Deviation for the Standard Deviation Channel
    }

    public enum EnumObjectPropertyInteger
    {
        OBJPROP_COLOR = 6,
        OBJPROP_STYLE = 7,
        OBJPROP_WIDTH = 8,
        OBJPROP_BACK = 9,
        OBJPROP_ZORDER = 207,
        OBJPROP_HIDDEN = 208,
        OBJPROP_SELECTED = 17,
        OBJPROP_READONLY = 1028,
        OBJPROP_TYPE = 18,
        OBJPROP_TIME = 19,
        OBJPROP_SELECTABLE = 1000,
        OBJPROP_CREATETIME = 998,
        OBJPROP_LEVELS = 200,
        OBJPROP_LEVELCOLOR = 201,
        OBJPROP_LEVELSTYLE = 202,
        OBJPROP_LEVELWIDTH = 203,
        OBJPROP_ALIGN = 1036,
        OBJPROP_FONTSIZE = 100,
        OBJPROP_RAY_RIGHT = 1004,
        OBJPROP_ELLIPSE = 11,
        OBJPROP_ARROWCODE = 14,
        OBJPROP_TIMEFRAMES = 15,
        OBJPROP_ANCHOR = 1011,
        OBJPROP_XDISTANCE = 102,
        OBJPROP_YDISTANCE = 103,
        OBJPROP_STATE = 1018,
        OBJPROP_XSIZE = 1019,
        OBJPROP_YSIZE = 1020,
        OBJPROP_XOFFSET = 1033,
        OBJPROP_YOFFSET = 1034,
        OBJPROP_BGCOLOR = 1025,
        OBJPROP_CORNER = 101,
        OBJPROP_BORDER_TYPE = 1029,
        OBJPROP_BORDER_COLOR = 1035
    }

    public enum EnumObjectPropertyString
    {
        OBJPROP_NAME = 1037,
        OBJPROP_TEXT = 999,
        OBJPROP_TOOLTIP = 206,
        OBJPROP_LEVELTEXT = 205,
        OBJPROP_FONT = 1001,
        OBJPROP_BMPFILE = 1017,
        OBJPROP_SYMBOL = 1021
    }

    public enum EnumSeriesInfoInteger
    {
        SERIES_BARS_COUNT = 0,
        SERIES_FIRSTDATE = 1,
        SERIES_LASTBAR_DATE = 5,
        SERIES_SERVER_FIRSTDATE = 2
    }

    // https://docs.mql4.com/constants/environment_state/marketinfoconstants#enum_symbol_info_double
    public enum EnumSymbolInfoDouble
    {
        SYMBOL_BID = 1, // Bid - best sell offer
        SYMBOL_BIDHIGH = 2, // Not supported
        SYMBOL_BIDLOW = 3, // Not supported
        SYMBOL_ASK = 4, // Ask - best buy offer
        SYMBOL_ASKHIGH = 5, // Not supported
        SYMBOL_ASKLOW = 6, // Not supported
        SYMBOL_LAST = 7, // Not supported
        SYMBOL_LASTHIGH = 8, // Not supported
        SYMBOL_LASTLOW = 9, // Not supported
        SYMBOL_POINT = 16, // Symbol point value
        SYMBOL_TRADE_TICK_VALUE = 26, // Value of SYMBOL_TRADE_TICK_VALUE_PROFIT
        SYMBOL_TRADE_TICK_VALUE_PROFIT = 53, // Not supported
        SYMBOL_TRADE_TICK_VALUE_LOSS = 54, // Not supported
        SYMBOL_TRADE_TICK_SIZE = 27, // Minimal price change
        SYMBOL_TRADE_CONTRACT_SIZE = 28, // Trade contract size
        SYMBOL_VOLUME_MIN = 34, // Minimal volume for a deal
        SYMBOL_VOLUME_MAX = 35, // Maximal volume for a deal
        SYMBOL_VOLUME_STEP = 36, // Minimal volume change step for deal execution
        SYMBOL_VOLUME_LIMIT = 55, // Not supported
        SYMBOL_SWAP_LONG = 38, // Buy order swap value
        SYMBOL_SWAP_SHORT = 39, // Sell order swap value
        SYMBOL_MARGIN_INITIAL = 42, // Initial margin means the amount in the margin currency required for opening an order with the volume of one lot. It is used for checking a client's assets when he or she enters the market.
        SYMBOL_MARGIN_MAINTENANCE = 43, // The maintenance margin. If it is set, it sets the margin amount in the margin currency of the symbol, charged from one lot. It is used for checking a client's assets when his/her account state changes. If the maintenance margin is equal to 0, the initial margin is used.
        SYMBOL_MARGIN_LONG = 44, // Not supported
        SYMBOL_MARGIN_SHORT = 45, // Not supported
        SYMBOL_MARGIN_LIMIT = 46, // Not supported
        SYMBOL_MARGIN_STOP = 47, // Not supported
        SYMBOL_MARGIN_STOPLIMIT = 48, // Not supported
        SYMBOL_SESSION_VOLUME = 57, // Not supported
        SYMBOL_SESSION_TURNOVER = 58, // Not supported
        SYMBOL_SESSION_INTEREST = 59, // Not supported
        SYMBOL_SESSION_BUY_ORDERS_VOLUME = 61, // Not supported
        SYMBOL_SESSION_SELL_ORDERS_VOLUME = 63, // Not supported
        SYMBOL_SESSION_OPEN = 64, // Not supported
        SYMBOL_SESSION_CLOSE = 65, // Not supported
        SYMBOL_SESSION_AW = 66, // Not supported
        SYMBOL_SESSION_PRICE_SETTLEMENT = 67, // Not supported
        SYMBOL_SESSION_PRICE_LIMIT_MIN = 68, // Not supported
        SYMBOL_SESSION_PRICE_LIMIT_MAX = 69, // Not supported
    }

    //MQL4: ENUM_SYMBOL_INFO_INTEGER
    public enum EnumSymbolInfoInteger
    {
        SYMBOL_SELECT = 0,
        SYMBOL_VISIBLE = 76,
        SYMBOL_SESSION_DEALS = 56,
        SYMBOL_SESSION_BUY_ORDERS = 60,
        SYMBOL_SESSION_SELL_ORDERS = 62,
        SYMBOL_VOLUME = 10,
        SYMBOL_VOLUMEHIGH = 11,
        SYMBOL_VOLUMELOW = 12,
        SYMBOL_TIME = 15,
        SYMBOL_DIGITS = 17,
        SYMBOL_SPREAD = 18,
        SYMBOL_SPREAD_FLOAT = 41,
        SYMBOL_TRADE_CALC_MODE = 29,
        SYMBOL_TRADE_MODE = 30,
        SYMBOL_START_TIME = 51,
        SYMBOL_EXPIRATION_TIME = 52,
        SYMBOL_TRADE_STOPS_LEVEL = 31,
        SYMBOL_TRADE_FREEZE_LEVEL = 32,
        SYMBOL_TRADE_EXEMODE = 33,
        SYMBOL_SWAP_MODE = 37,
        SYMBOL_SWAP_ROLLOVER3DAYS = 40,
        SYMBOL_EXPIRATION_MODE = 49,
        SYMBOL_FILLING_MODE = 50,
        SYMBOL_ORDER_MODE = 71
    }

    // https://docs.mql4.com/constants/environment_state/terminalstatus#enum_terminal_info_double
    public enum EnumTerminalInfoDouble
    {
        TERMINAL_COMMUNITY_BALANCE = 25 // Balance in MQL5.community
    }


    // https://docs.mql4.com/constants/environment_state/terminalstatus#enum_terminal_info_integer
    public enum EnumTerminalInfoInteger
    {
        TERMINAL_BUILD = 5, // The client terminal build number
        TERMINAL_COMMUNITY_ACCOUNT = 23, // The flag indicates the presence of MQL5.community authorization data in the terminal
        TERMINAL_COMMUNITY_CONNECTION = 24, // Connection to MQL5.community
        TERMINAL_CONNECTED = 6, // Connection to a trade server
        TERMINAL_DLLS_ALLOWED = 7, // Permission to use DLL
        TERMINAL_TRADE_ALLOWED = 8, // Permission to trade
        TERMINAL_EMAIL_ENABLED = 9, // Permission to send e-mails using SMTP-server and login, specified in the terminal settings
        TERMINAL_FTP_ENABLED = 10, // Permission to send reports using FTP-server and login, specified in the terminal settings
        TERMINAL_NOTIFICATIONS_ENABLED = 26, // Permission to send notifications to smartphone
        TERMINAL_MAXBARS = 11, // The maximal bars count on the chart
        TERMINAL_MQID = 22, // The flag indicates the presence of MetaQuotes ID data to send Push notifications
        TERMINAL_CODEPAGE = 12, // Number of the code page of the language installed in the client terminal
        TERMINAL_CPU_CORES = 21, // The number of CPU cores in the system
        TERMINAL_DISK_SPACE = 20, // Free disk space for the MQL4\Files folder of the terminal, Mb
        TERMINAL_MEMORY_PHYSICAL = 14, // Physical memory in the system, Mb
        TERMINAL_MEMORY_TOTAL = 15, // Memory available to the process of the terminal , Mb
        TERMINAL_MEMORY_AVAILABLE = 16, // Free memory of the terminal process, Mb
        TERMINAL_MEMORY_USED = 17, // Memory used by the terminal , Mb
        TERMINAL_SCREEN_DPI = 27, // The resolution of information display on the screen is measured as number of Dots in a line per Inch (DPI). Knowing the parameter value, you can set the size of graphical objects so that they look the same on monitors with different resolution characteristics.
        TERMINAL_PING_LAST = 28  // The last known value of a ping to a trade server in microseconds. One second comprises of one million microseconds
    }




    [Flags]
    public enum FlagFontStyle
    {
        //Flags for specifying font style
        FONT_ITALIC = -2147483648,
        FONT_UNDERLINE = 1073741824,
        FONT_STRIKEOUT = 536870912,

        //Flags for specifying font width
        FW_DONTCARE = 0,
        FW_THIN = 1,
        FW_EXTRALIGHT = 2,
        FW_ULTRALIGHT = 3,
        FW_LIGHT = 4,
        FW_NORMAL = 5,
        FW_REGULAR = 6,
        FW_MEDIUM = 7,
        FW_SEMIBOLD = 8,
        FW_DEMIBOLD = 9,
        FW_BOLD = 10,
        FW_EXTRABOLD = 11,
        FW_ULTRABOLD = 12,
        FW_HEAVY = 13,
        FW_BLACK = 14
    }

    public enum MarketInfoModeType
    {
        MODE_LOW = 1,
        MODE_HIGH = 2,
        MODE_TIME = 5,
        MODE_BID = 9,
        MODE_ASK = 10,
        MODE_POINT = 11,
        MODE_DIGITS = 12,
        MODE_SPREAD = 13,
        MODE_STOPLEVEL = 14,
        MODE_LOTSIZE = 15,
        MODE_TICKVALUE = 16,
        MODE_TICKSIZE = 17,
        MODE_SWAPLONG = 18,
        MODE_SWAPSHORT = 19,
        MODE_STARTING = 20,
        MODE_EXPIRATION = 21,
        MODE_TRADEALLOWED = 22,
        MODE_MINLOT = 23,
        MODE_LOTSTEP = 24,
        MODE_MAXLOT = 25,
        MODE_SWAPTYPE = 26,
        MODE_PROFITCALCMODE = 27,
        MODE_MARGINCALCMODE = 28,
        MODE_MARGININIT = 29,
        MODE_MARGINMAINTENANCE = 30,
        MODE_MARGINHEDGED = 31,
        MODE_MARGINREQUIRED = 32,
        MODE_FREEZELEVEL = 33
    }

    public enum ENUM_TERMINAL_INFO_STRING
    {
        TERMINAL_LANGUAGE = 13,
        TERMINAL_COMPANY = 0,
        TERMINAL_NAME = 1,
        TERMINAL_PATH = 2,
        TERMINAL_DATA_PATH = 3,
        TERMINAL_COMMONDATA_PATH = 4
    }

    public enum ENUM_SYMBOL_INFO_STRING
    {
        SYMBOL_CURRENCY_BASE = 22,
        SYMBOL_CURRENCY_PROFIT = 23,
        SYMBOL_CURRENCY_MARGIN = 24,
        SYMBOL_DESCRIPTION = 20,
        SYMBOL_PATH = 21
    }

    public enum ENUM_TIMEFRAMES
    {
        PERIOD_CURRENT = 0,
        PERIOD_M1 = 1,
        PERIOD_M5 = 5,
        PERIOD_M15 = 15,
        PERIOD_M30 = 30,
        PERIOD_H1 = 60,
        PERIOD_H4 = 240,
        PERIOD_D1 = 1440,
        PERIOD_W1 = 10080,
        PERIOD_MN1 = 43200
    }

    public enum ENUM_TIMEFRAMES_Offline
    {
        PERIOD_M2 = 2,    // 2分钟
        PERIOD_M3 = 3,    // 3分钟
        PERIOD_M4 = 4,    // 4分钟
        PERIOD_M6 = 6,    // 6分钟
        PERIOD_M10 = 10,   // 10分钟
        PERIOD_M12 = 12,   // 12分钟
        PERIOD_M20 = 20,   // 20分钟
        PERIOD_H2 = 120,  // 2小时（2*60）
        PERIOD_H3 = 180,  // 3小时（3*60）
        PERIOD_H6 = 360,  // 6小时（6*60）
        PERIOD_H8 = 480,  // 8小时（8*60）
        PERIOD_H12 = 720   // 12小时（12*60）
    }

    public enum OrderSelectMode
    {
        SELECT_BY_POS = 0,
        SELECT_BY_TICKET = 1
    }

    public enum OrderSelectSource
    {
        MODE_TRADES = 0,
        MODE_HISTORY = 1
    }
    public enum PriceConstantsType
    {
        PRICE_CLOSE = 0,
        PRICE_OPEN = 1,
        PRICE_HIGH = 2,
        PRICE_LOW = 3,
        PRICE_MEDIAN = 4,
        PRICE_TYPICAL = 5,
        PRICE_WEIGHTED = 6
    }

    public enum SeriesIdentifier
    {
        MODE_OPEN = 0,
        MODE_LOW = 1,
        MODE_HIGH = 2,
        MODE_CLOSE = 3,
        MODE_VOLUME = 4,
        MODE_TIME = 5
    }

    public enum TradeOperation
    {
        OP_BUY = 0,
        OP_SELL = 1,
        OP_BUYLIMIT = 2,
        OP_SELLLIMIT = 3,
        OP_BUYSTOP = 4,
        OP_SELLSTOP = 5,
        OP_BALANCE = 6,
        OP_CREDIT = 7,
        OP_REBATE = 8
    }

    public enum MessageBoxFlag
    {
        MB_OK,
        MB_OKCANCEL,
        MB_ABORTRETRYIGNORE,
        MB_YESNOCANCEL,
        MB_YESNO,
        MB_RETRYCANCEL,
        MB_CANCELTRYCONTINUE,


    }

    public enum ENUM_CHART_POSITION
    {
        CHART_BEGIN = 0, // Chart beginning (the oldest prices)
        CHART_CURRENT_POS = 1, // Current position
        CHART_END = 2  // Chart end (the latest prices)
    }

}
