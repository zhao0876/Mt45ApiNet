namespace Mt45ApiNet.MtApi4
{
    public class Mt4OrderEventArgs : EventArgs
    {
        public int[] Tickets { get; private set; }
        public EventCommand Command { get; private set; }

        internal Mt4OrderEventArgs(EventCommand command, int[] tickets)
        {
            Command = command;
            Tickets = tickets;
        }
    }
}
