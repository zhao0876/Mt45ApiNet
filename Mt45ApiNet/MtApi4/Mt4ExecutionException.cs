namespace Mt45ApiNet.MtApi4
{
    public class Mt5ExecutionException(Mt4ErrorCode errorCode, string? message) : Exception(message)
    {
        public Mt4ErrorCode ErrorCode { get; private set; } = errorCode;
    }
}