namespace Scripts.Services.Bank
{
    public interface IBankService
    {
        int CoinsBalance { get; }
        void AddBalance(int amount);
        bool TryBuy(int amount);
        bool CheckBalance(int amount);
    }
}