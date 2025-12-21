using Scripts._DI_Installers.Signals.Signals;
using Scripts.Services.Persistence;
using Zenject;

namespace Scripts.Services.Bank
{
    public class BankService : IBankService
    {
        public int CoinsBalance { get; private set; }

        private readonly IPersistentService _persistentService;
        private readonly SignalBus _signalBus;

        private const int StartBalance = 5; // TODO: Move to configs

        public BankService(SignalBus signalBus)
        {
            _signalBus = signalBus;
            CoinsBalance = StartBalance;
        }

        public void AddBalance(int amount) =>
            CheckEnoughCurrency(amount, 1);

        public bool TryBuy(int amount) =>
            CheckEnoughCurrency(amount, -1);

        public bool CheckBalance(int amount) =>
            CoinsBalance - amount >= 0;

        public void Reset() =>
            CoinsBalance = StartBalance;

        private bool CheckEnoughCurrency(int amount, int sign)
        {
            bool canBuy = true;
            if (CoinsBalance + amount * sign >= 0)
                CoinsBalance += amount * sign;
            else
                canBuy = false;

            if (canBuy)
                _signalBus.TryFire(new BalanceChangedSignal(CoinsBalance));

            return canBuy;
        }
    }
}