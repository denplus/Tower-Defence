using Scripts.Data;

namespace Scripts._DI_Installers.Signals.Signals
{
    public class BalanceChangedSignal
    {
        public BalanceData BalanceData { get; private set; }

        public BalanceChangedSignal(BalanceData balanceData)
        {
            BalanceData = balanceData;
        }
    }
}