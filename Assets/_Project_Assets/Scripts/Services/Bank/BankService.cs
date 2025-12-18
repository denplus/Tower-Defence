using Scripts.Data;
using Scripts.Services.Persistence;
using Zenject;

namespace Scripts.Services.Bank
{
    public class BankService : IBankService
    {
        public int CoinsBalance { get; private set; }

        private readonly IPersistentService _persistentService;
        private readonly SignalBus _signalBus;

        public BankService(IPersistentService persistentService, SignalBus signalBus)
        {
            _persistentService = persistentService;
            _signalBus = signalBus;

            BalanceData data = persistentService.Load<BalanceData>();
            CoinsBalance = data.Coins;
        }

        public void AddBalance(int amount) =>
            CheckEnoughCurrency(amount, 1);

        public bool TryBuy(int amount) =>
            CheckEnoughCurrency(amount, -1);

        public bool CheckBalance(int amount) => 
            CoinsBalance - amount >= 0;

        private bool CheckEnoughCurrency(int amount, int sign)
        {
            bool canBuy = true;
            if (CoinsBalance + amount * sign >= 0)
                CoinsBalance += amount * sign;
            else
                canBuy = false;

            if (canBuy)
            {
                BalanceData balanceData = new BalanceData
                {
                    Coins = CoinsBalance,
                };

                _persistentService.Save(balanceData);
                // _signalBus.TryFire(new BalanceChangedSignal(balanceData));
            }

            return canBuy;
        }
    }
}