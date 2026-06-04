using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtApi5
{

    public enum MessageType5
    {
        Event,
        Sys,
        Account,
        Market,
        Position,
        Order,
        History,
        Trade,
        Chart,
        Indicators,
        Data,
        Testing,
        IncludeTrade,
        IncludeIndicator,
        Custom
    }


    public enum SysCommand
    {
        GetLastError,
        ResetLastError,
        Print,
        Alert,
        TimeCurrent,
        TimeTradeServer,
        TimeLocal,
        TimeGMT,
        TerminalInfoString,
        TerminalInfoInteger,
        TerminalInfoDouble,
        GlobalVariableCheck,
        GlobalVariableTime,
        GlobalVariableDel,
        GlobalVariableGet,
        GlobalVariableName,
        GlobalVariableSet,
        GlobalVariablesFlush,
        GlobalVariableTemp,
        GlobalVariableSetOnCondition,
        GlobalVariablesDeleteAll,
        GlobalVariablesTotal,
    };

    public enum  EventCommand
    {
        OnTick,
        OnBook,
        OnOrderOpen,
        OnPendingOrderOpen,
        OnPendingOrderFill,
        OnOrderClose,
        OnOrderModify,
        OnOrderDelete,
        OnNewBar,
    };

    public enum  AccountCommand
    {
        AccountInfoDouble,
        AccountInfoInteger,
        AccountInfoString,
    };



    public enum  MarketCommand
    {
        SymbolsTotal,
        SymbolExist,
        SymbolName,
        SymbolSelect,
        SymbolIsSynchronized,
        SymbolInfoDouble,
        SymbolInfoInteger,
        SymbolInfoString,
        SymbolInfoMarginRate,
        SymbolInfoTick,
        SymbolInfoSessionQuote,
        SymbolInfoSessionTrade,
        MarketBookAdd,
        MarketBookRelease,
        MarketBookGet,
        


    };

    public enum  PositionCommand
    {
        PositionGetTicket,
        PositionsTotal,
        PositionGetSymbol,
        PositionSelect,
        PositionSelectByTicket,
        PositionGetDouble,
        PositionGetInteger,
        PositionGetString,


    };

    public enum  OrderCommand
    {
        OrdersTotal,
        OrderGetTicket,
        OrderSelect,
        OrderGetDouble,
        OrderGetInteger,
        OrderGetString,
        OrderCalcMargin,
        OrderCalcProfit,
    };

    public enum  HistoryCommand
    {
        HistorySelect,
        HistorySelectByPosition,
        HistoryOrderSelect,
        HistoryOrdersTotal,
        HistoryOrderGetTicket,
        HistoryOrderGetDouble,
        HistoryOrderGetInteger,
        HistoryOrderGetString,
        HistoryDealSelect,
        HistoryDealsTotal,
        HistoryDealGetTicket,
        HistoryDealGetDouble,
        HistoryDealGetInteger,
        HistoryDealGetString,
    };

    public enum  TradeCommand
    {
        OrderSend,
        OrderSendAsync,
        OrderCheck,
        //PositionClose,
        //PositionOpen,
        //PositionModify,
    };

    public enum  ChartCommand
    {
        ObjectCreate,
        ObjectName,
        ObjectDelete,
        ObjectsDeleteAll,
        ObjectFind,
        ObjectGetTimeByValue,
        ObjectGetValueByTime,
        ObjectMove,
        ObjectsTotal,
        ObjectGetDouble,
        ObjectGetInteger,
        ObjectGetString,
        ObjectSetDouble,
        ObjectSetInteger,
        ObjectSetString,
        ChartId,
        ChartRedraw,
        ChartApplyTemplate,
        ChartSaveTemplate,
        ChartWindowFind,
        ChartTimePriceToXY,
        ChartXYToTimePrice,
        ChartOpen,
        ChartFirst,
        ChartNext,
        ChartClose,
        ChartSymbol,
        ChartPeriod,
        ChartSetDouble,
        ChartSetInteger,
        ChartSetString,
        ChartGetDouble,
        ChartGetInteger,
        ChartGetString,
        ChartNavigate,
        ChartIndicatorDelete,
        ChartIndicatorName,
        ChartIndicatorsTotal,
        ChartWindowOnDropped,
        ChartPriceOnDropped,
        ChartTimeOnDropped,
        ChartXOnDropped,
        ChartYOnDropped,
        ChartSetSymbolPeriod,
        ChartScreenShot,
        ChartIndicatorAdd,
        ChartIndicatorGet,
        Bars,
        Bars2,
        BarsCalculated,
    };

    public enum  IndicatorsCommand
    {
        IndicatorCreate,
        IndicatorRelease,
        CopyBuffer,
        CopyBuffer1,
        CopyBuffer2,
        iAC,
        iAD,
        iADX,
        iADXWilder,
        iAlligator,
        iAMA,
        iAO,
        iATR,
        iBearsPower,
        iBands,
        iBullsPower,
        iCCI,
        iChaikin,
        iCustom,
        iDEMA,
        iDeMarker,
        iEnvelopes,
        iForce,
        iFractals,
        iFrAMA,
        iGator,
        iIchimoku,
        iBWMFI,
        iMomentum,
        iMFI,
        iMA,
        iOsMA,
        iMACD,
        iOBV,
        iSAR,
        iRSI,
        iRVI,
        iStdDev,
        iStochastic,
        iTEMA,
        iTriX,
        iWPR,
        iVIDyA,
        iVolumes,
    };

    public enum  DataCommand
    {
        SeriesInfoInteger,
        CopyRatesByStartPos,
        CopyRatesByStartTime,
        CopyRatesByStartEndTime,
        CopyTimeByStartPos,
        CopyTimeByStartTime,
        CopyTimeByStartEndTime,
        CopyOpenByStartPos,
        CopyOpenByStartTime,
        CopyOpenByStartEndTime,
        CopyHighByStartPos,
        CopyHighByStartTime,
        CopyHighByStartEndTime,
        CopyLowByStartPos,
        CopyLowByStartTime,
        CopyLowByStartEndTime,
        CopyCloseByStartPos,
        CopyCloseByStartTime,
        CopyCloseByStartEndTime,
        CopyTickVolumeByStartPos,
        CopyTickVolumeByStartTime,
        CopyTickVolumeByStartEndTime,
        CopyRealVolumeByStartPos,
        CopyRealVolumeByStartTime,
        CopyRealVolumeByStartEndTime,
        CopySpreadByStartPos,
        CopySpreadByStartTime,
        CopySpreadByStartEndTime,
        CopyTicks,
    };

    public enum  TestingCommand
    {
        BacktestingReady,
        IsTesting,
        TesterStop,
        UnlockTicks,
    };



    public enum  CustomCommand
    {
        GetQuote,
        Subscribe,
        DiSubscribe,
        DiSubscribeAll,
        Subscribed,
    };

    public enum  IncludeTradeCommand
    {
        //--- 仓位操作
        PositionOpen,
        PositionModifyBySymbol,
        PositionModifyByTicket,
        PositionCloseBySymbol,
        PositionCloseByTicket,
        PositionCloseBy,
        PositionClosePartialBySymbol,
        PositionClosePartialByTicket,
        //--- 挂单操作
        OrderOpen,
        OrderModify,
        OrderDelete,
        //--- 便捷交易方法
        Buy,
        Sell,
        BuyLimit,
        BuyStop,
        SellLimit,
        SellStop,
    };


    enum IncludeIndicatorCommand
    {
        //--- 趋势指标 (Trend)
        ADX_Create,
        ADX_Main,
        ADX_Plus,
        ADX_Minus,
        ADXWilder_Create,
        ADXWilder_Main,
        ADXWilder_Plus,
        ADXWilder_Minus,
        Bands_Create,
        Bands_Base,
        Bands_Upper,
        Bands_Lower,
        Envelopes_Create,
        Envelopes_Upper,
        Envelopes_Lower,
        Ichimoku_Create,
        Ichimoku_TenkanSen,
        Ichimoku_KijunSen,
        Ichimoku_SenkouSpanA,
        Ichimoku_SenkouSpanB,
        Ichimoku_ChinkouSpan,
        MA_Create,
        MA_Main,
        SAR_Create,
        SAR_Main,
        StdDev_Create,
        StdDev_Main,
        DEMA_Create,
        DEMA_Main,
        TEMA_Create,
        TEMA_Main,
        FrAMA_Create,
        FrAMA_Main,
        AMA_Create,
        AMA_Main,
        VIDyA_Create,
        VIDyA_Main,
        //--- 振荡指标 (Oscillators)
        ATR_Create,
        ATR_Main,
        BearsPower_Create,
        BearsPower_Main,
        BullsPower_Create,
        BullsPower_Main,
        CCI_Create,
        CCI_Main,
        Chaikin_Create,
        Chaikin_Main,
        DeMarker_Create,
        DeMarker_Main,
        Force_Create,
        Force_Main,
        MACD_Create,
        MACD_Main,
        MACD_Signal,
        Momentum_Create,
        Momentum_Main,
        OsMA_Create,
        OsMA_Main,
        RSI_Create,
        RSI_Main,
        RVI_Create,
        RVI_Main,
        RVI_Signal,
        Stochastic_Create,
        Stochastic_Main,
        Stochastic_Signal,
        WPR_Create,
        WPR_Main,
        TriX_Create,
        TriX_Main,
        //--- 比尔威廉姆斯指标 (Bill Williams)
        AC_Create,
        AC_Main,
        Alligator_Create,
        Alligator_Jaw,
        Alligator_Teeth,
        Alligator_Lips,
        AO_Create,
        AO_Main,
        Fractals_Create,
        Fractals_Upper,
        Fractals_Lower,
        Gator_Create,
        Gator_Upper,
        Gator_Lower,
        BWMFI_Create,
        BWMFI_Main,
        //--- 成交量指标 (Volumes)
        AD_Create,
        AD_Main,
        MFI_Create,
        MFI_Main,
        OBV_Create,
        OBV_Main,
        Volumes_Create,
        Volumes_Main,
        //--- 通用命令
        IndicatorRelease,
        Refresh,
    };
}
