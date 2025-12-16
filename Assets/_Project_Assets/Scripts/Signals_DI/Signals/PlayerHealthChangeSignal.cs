namespace Scripts.Signals_DI.Signals
{
    public class PlayerHealthChangeSignal
    {
        public int Health { get; private set; }

        public PlayerHealthChangeSignal(int health)
        {
            Health = health;
        }
    }
}