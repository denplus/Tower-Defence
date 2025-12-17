namespace Scripts.Services.Spawn
{
    public interface ISpawnUnitService
    {
        T TryGetUnit<T>() where T : class;
    }
}