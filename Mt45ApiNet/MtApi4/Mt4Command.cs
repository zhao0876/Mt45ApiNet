using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtApi4
{
    public enum MessageType
    {
        Event,
        Sys,
        Account,
        Market,
        Order,
        Trade,
        Chart,
        Indicators,
        Testing,
        Custom
    }
    public enum SysCommand
    {
        GetLastError,
        IsConnected,
        IsDemo,
        IsDllsAllowed,
        IsExpertEnabled,
        IsLibrariesAllowed, 
        IsOptimization,
        IsStopped, IsTesting,
        IsTradeAllowed,
        IsTradeContextBusy,
        IsVisualMode,
        UninitializeReason,
        ErrorDescription, 
        TerminalCompany, 
        TerminalName,
        TerminalPath,
        TerminalInfoString,
        TerminalInfoInteger,
        TerminalInfoDouble,
        GetTickCount,
        SendFTP,
        SendFTPA,
        SendMail,
        Sleep,
        Day,
        DayOfWeek,
        DayOfYear,
        Hour,
        Minute,
        Month,
        Seconds,
        TimeCurrent,
        TimeDay,
        TimeDayOfWeek,
        TimeDayOfYear,
        TimeHour,
        TimeLocal,
        TimeMinute,
        TimeMonth,
        TimeSeconds,
        TimeYear,
        Year,
        TimeGMT,
        GlobalVariableCheck,
        GlobalVariableDel,
        GlobalVariableGet,
        GlobalVariableName,
        GlobalVariableSet,
        GlobalVariableSetOnCondition,
        GlobalVariablesDeleteAll,
        GlobalVariablesTotal,
        RefreshRates,
        Print,
    }

    public enum EventCommand
    {
        OnTick,
        OnOrderOpen,
        OnOrderClose,
        OnOrderModify,
        OnOrderDelete,
        OnNewBar,
        OnRisk
    }

    public enum AccountCommand
    {
        AccountBalance,
        AccountCredit,
        AccountCompany,
        AccountCurrency,
        AccountEquity,
        AccountFreeMargin,
        AccountFreeMarginCheck,
        AccountFreeMarginMode,
        AccountLeverage,
        AccountMargin,
        AccountName,
        AccountNumber,
        AccountProfit,
        AccountServer,
        AccountStopoutLevel,
        AccountStopoutMode,

    }

    public enum MarketCommand
    {
        MarketInfo,
        SymbolsTotal,
        SymbolName,
        SymbolSelect,
        SymbolInfoInteger,
        SymbolInfoDouble,
        SymbolInfoString,
        SymbolInfoTick,
        SeriesInfoInteger,
        
    }

    public enum OrderCommand
    {

        OrdersTotal,
        OrdersHistoryTotal,
        OrderSelect,
        OrderPrint,

        OrderTicket,
        OrderSymbol,
        OrderType,
        OrderOpenPrice,
        OrderOpenPriceByTicket,
        OrderClosePrice,
        OrderClosePriceByTicket,
        OrderLots,
        OrderOpenTime,
        OrderCloseTime,
        OrderProfit,
        OrderComment,
        OrderCommission,
        OrderMagicNumber,
        OrderSwap,
        OrderExpiration,
        OrderTakeProfit,
        OrderStopLoss,

    }

    public enum TradeCommand
    {
        OrderSend,
        OrderClose,
        OrderCloseBy,
        OrderModify,
        OrderDelete,
    }

    public enum ChartCommand
    {
        // ---------------------- 1. 交互与提示类 ----------------------
        Alert,          // 弹出警报窗口
        Comment,        // 在图表上显示注释
        MessageBox,     // 弹出消息框（Unicode）
        MessageBoxA,    // 弹出消息框（ANSI）
        PlaySound,      // 播放声音文件

        // ---------------------- 2. 数据获取类 ----------------------
        // 单个K线数据
        iBars,          // 获取指定品种/周期的K线数量
        iBarShift,      // 根据时间获取K线的索引
        iClose,         // 获取指定K线的收盘价
        iHigh,          // 获取指定K线的最高价
        iHighest,       // 获取指定区间内的最高价索引
        iLow,           // 获取指定K线的最低价
        iLowest,        // 获取指定区间内的最低价索引
        iOpen,          // 获取指定K线的开盘价
        iTime,          // 获取指定K线的时间
        iVolume,        // 获取指定K线的成交量

    // 批量K线数据（数组） 因数据量太大导致socket消息分段，后续解决
        //iCloseArray,    // 批量获取收盘价到数组
        //iHighArray,     // 批量获取最高价到数组
        //iLowArray,      // 批量获取最低价到数组
        //iOpenArray,     // 批量获取开盘价到数组
        //iVolumeArray,   // 批量获取成交量到数组
        //iTimeArray,     // 批量获取时间到数组

        // ---------------------- 3. 图表对象操作类 ----------------------
        // 对象基础操作
        ObjectCreate,       // 创建图表对象
        ObjectName,         // 根据索引获取对象名称
        ObjectDelete,       // 删除指定对象
        ObjectsDeleteAll,   // 删除所有对象
        ObjectFind,         // 根据名称查找对象
        ObjectsTotal,       // 获取图表上的对象总数
        ObjectType,         // 获取对象类型
                            // 对象属性读取
        ObjectGetDouble,    // 获取对象的双精度属性
        ObjectGetInteger,   // 获取对象的整数属性
        ObjectGetString,    // 获取对象的字符串属性
        ObjectGet,          // 通用的对象属性获取
        ObjectGetFiboDescription, // 获取斐波那契对象的描述
        ObjectGetShiftByValue,    // 根据值获取对象的偏移
        ObjectGetTimeByValue,     // 根据值获取对象的时间
        ObjectGetValueByShift,    // 根据偏移获取对象的值
        ObjectGetValueByTime,     // 根据时间获取对象的值
        ObjectDescription,  // 获取对象的描述信息
                            // 对象属性设置
        ObjectSetDouble,    // 设置对象的双精度属性
        ObjectSetInteger,   // 设置对象的整数属性
        ObjectSetString,    // 设置对象的字符串属性
        ObjectSet,          // 通用的对象属性设置
        ObjectSetFiboDescription, // 设置斐波那契对象的描述
        ObjectSetText,      // 设置文本对象的内容
        ObjectMove,         // 移动图表对象
                            // 文本对象专用
        TextSetFont,        // 设置文本对象的字体
        TextOut,            // 输出文本到图表
        TextGetSize,        // 获取文本对象的尺寸

        // ---------------------- 4. 图表窗口管理类 ----------------------
        // 图表基础操作
        ChartId,            // 获取当前图表的ID
        ChartOpen,          // 打开新图表
        ChartFirst,         // 获取第一个图表的ID
        ChartNext,          // 获取下一个图表的ID
        ChartClose,         // 关闭指定图表
        ChartRedraw,        // 重绘图表
        ChartSymbol,        // 获取/设置图表的交易品种
        ChartPeriod,        // 获取/设置图表的时间周期
        ChartSetSymbolPeriod, // 同时设置图表的品种和周期
                              // 图表模板
        ChartApplyTemplate, // 应用图表模板
        ChartSaveTemplate,  // 保存图表模板
                            // 坐标转换
        ChartTimePriceToXY, // 将时间/价格转换为屏幕XY坐标
        ChartXYToTimePrice, // 将屏幕XY坐标转换为时间/价格
                            // 属性读写
        ChartSetDouble,     // 设置图表的双精度属性
        ChartSetInteger,    // 设置图表的整数属性
        ChartSetString,     // 设置图表的字符串属性
        ChartGetDouble,     // 获取图表的双精度属性
        ChartGetInteger,    // 获取图表的整数属性
        ChartGetString,     // 获取图表的字符串属性
                            // 其他图表操作
        ChartNavigate,      // 导航到指定时间/价格
        ChartWindowFind,    // 查找指定指标窗口
        ChartScreenShot,    // 保存图表截图
                            // 拖拽相关（图表级）
        ChartWindowOnDropped, // 图表窗口拖拽事件
        ChartPriceOnDropped,  // 拖拽位置的价格
        ChartTimeOnDropped,   // 拖拽位置的时间
        ChartXOnDropped,      // 拖拽位置的X坐标
        ChartYOnDropped,      // 拖拽位置的Y坐标

        // ---------------------- 5. 子窗口管理类 ----------------------
        WindowBarsPerChart,     // 获取窗口显示的K线数量
        WindowExpertName,       // 获取运行EA的窗口名称
        WindowFind,             // 查找指定名称的窗口
        WindowFirstVisibleBar,  // 获取窗口第一个可见K线的索引
        WindowHandle,           // 获取窗口句柄
        WindowIsVisible,        // 检查窗口是否可见
        WindowPriceMax,         // 获取窗口的最高价格
        WindowPriceMin,         // 获取窗口的最低价格
        WindowRedraw,           // 重绘窗口
        WindowScreenShot,       // 保存窗口截图
        WindowsTotal,           // 获取图表的子窗口总数
                                // 拖拽相关（子窗口级）
        WindowOnDropped,        // 子窗口拖拽事件
        WindowPriceOnDropped,   // 子窗口拖拽位置的价格
        WindowTimeOnDropped,    // 子窗口拖拽位置的时间
        WindowXOnDropped,       // 子窗口拖拽位置的X坐标
        WindowYOnDropped,       // 子窗口拖拽位置的Y坐标

        // ---------------------- 6. 指标窗口操作类 ----------------------
        ChartIndicatorDelete,   // 删除指定指标
        ChartIndicatorName,     // 获取指标窗口的指标名称
        ChartIndicatorsTotal,   // 获取图表中的指标总数

    }


    public enum IndicatorsCommand
    {
        // ---------------------- 1. 趋势类指标 ----------------------
        iAlligator,     // 鳄鱼指标
        iADX,           // 平均趋向指数
        iIchimoku,      // 一目均衡表
        iMA,            // 移动平均线
        iMAOnArray,     // 基于数组计算的移动平均线
        iEnvelopes,     // 包络线指标
        iEnvelopesOnArray, // 基于数组计算的包络线

        // ---------------------- 2. 震荡类/动量类指标 ----------------------
        // 核心震荡指标
        iRSI,           // 相对强弱指数
        iRSIOnArray,    // 基于数组计算的RSI
        iStochastic,    // 随机震荡指标（KDJ）
        iWPR,           // 威廉指标
        iCCI,           // 商品通道指数
        iCCIOnArray,    // 基于数组计算的CCI
        iDeMarker,      // 德马克指标
        iMomentum,      // 动量指标
        iMomentumOnArray, // 基于数组计算的动量指标
        iRVI,           // 相对活力指数
                        // 力量类震荡指标
        iBearsPower,    // 熊力指标
        iBullsPower,    // 牛力指标
        iForce,         // 强力指数
        iMFI,           // 资金流量指数
        iBWMFI,         // 市场促进指数

        // ---------------------- 3. 波动率类指标 ----------------------
        iATR,           // 平均真实波幅
        iBands,         // 布林带
        iBandsOnArray,  // 基于数组计算的布林带
        iStdDev,        // 标准差
        iStdDevOnArray, // 基于数组计算的标准差

        // ---------------------- 4. 成交量/资金流类指标 ----------------------
        iAD,            // 累积派发指标
        iOBV,           // 能量潮指标

        // ---------------------- 5. 比尔·威廉姆斯类指标 ----------------------
        iAC,            // 加速指标
        iAO,            // 动量震荡指标
        iGator,         // 鳄鱼指标的震荡版
        iFractals,      // 分形指标

        // ---------------------- 6. 特殊/辅助类指标 ----------------------
        iSAR,           // 抛物转向指标
        iMACD,          // 指数平滑异同移动平均线
        iOsMA,          // 移动平均震荡指标
        iCustom         // 自定义指标调用接口


    }


    public enum TestingCommand
    {
        BacktestingReady,
        UnlockTicks,
        
    }

    public enum CustomCommand
    {
        // order command
        GetOrder,
        GetOrders,
        // trade command
        OrderCloseAll,
        // quote command
        Subscribe,
        DiSubscribe,
        DiSubscribeAll,
        Subscribed,
        GetQuote,
        // other
        ChangeAccount,
        CopyRates,
        Session,


    }


}
