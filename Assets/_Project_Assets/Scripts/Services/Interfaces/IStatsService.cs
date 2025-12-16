namespace Scripts.Services.Interfaces
{
    public interface IStatsService
    {
        int LivesUsed { get; }
        int DistancePassed { get; }
        int DiamondsCollected { get; }
    }
}