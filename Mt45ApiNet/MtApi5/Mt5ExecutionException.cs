namespace Mt45ApiNet.MtApi5
{
    public class Mt5ExecutionException(Mt5ErrorCode errorCode, string? message) : Exception(message)
    {
        public Mt5ErrorCode ErrorCode { get; private set; } = errorCode;
    }
}