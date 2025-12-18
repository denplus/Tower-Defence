namespace Scripts.View.GamePlay.Creep
{
    public interface IBehaviorSetter<out T>
    {
        void SetBehavior(IBehavior<T> behavior);
    }
}