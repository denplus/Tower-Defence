using Scripts.Signals_DI.Signals;
using Zenject;

namespace Scripts.Signals_DI
{
    public class SignalBusInstall
    {
        public SignalBusInstall(DiContainer container)
        {
            SignalBusInstaller.Install(container);

            container.DeclareSignal<EnemyDeathSignal>();
            container.DeclareSignal<OpenDialogSignal>();
            container.DeclareSignal<PlayerDiamondsCollectSignal>();
            container.DeclareSignal<PlayerDistanceChangeSignal>();
            container.DeclareSignal<PlayerHealthChangeSignal>();
        }
    }
}