using Mt45ApiNet.MtModel;

namespace Mt45ApiNet.MtModel.Event
{
    public class MtConnectionEventArgs(MtConnectionState status, string message) : EventArgs
    {
        public MtConnectionState Status { get; private set; } = status;
        public string ConnectionMessage { get; private set; } = message;
    }
}
