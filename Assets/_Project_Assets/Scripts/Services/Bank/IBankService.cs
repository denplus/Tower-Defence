namespace Scripts.Services.Bank
{
    public interface IBankService
    {
        int CoinsBalance { get; }
        void AddBalance(int amount);
        bool TryBuy(int amount);
        void Reset();
        bool CheckBalance(int amount);
    }
}