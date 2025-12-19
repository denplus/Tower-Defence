namespace Scripts._DI_Installers.Signals.Signals
{
    public class BalanceChangedSignal
    {
        public int Coins { get; private set; }

        public BalanceChangedSignal(int coins)
        {
            Coins = coins;
        }
    }
}