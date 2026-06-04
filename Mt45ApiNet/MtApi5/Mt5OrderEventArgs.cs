namespace Mt45ApiNet.MtApi5
{
    public class Mt5OrderEventArgs : EventArgs
    {
        public ulong Tickets { get; private set; }
        public EventCommand Command { get; private set; }

        internal Mt5OrderEventArgs(EventCommand command, ulong tickets)
        {
            Command = command;
            Tickets = tickets;
        }
    }
}
