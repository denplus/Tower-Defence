namespace Scripts.Signals_DI.Signals
{
    public class PlayerDistanceChangeSignal
    {
        public int Distance { get; private set; }

        public PlayerDistanceChangeSignal(int distance)
        {
            Distance = distance;
        }
    }
}