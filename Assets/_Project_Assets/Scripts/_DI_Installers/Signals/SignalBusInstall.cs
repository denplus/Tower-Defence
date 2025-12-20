using Scripts._DI_Installers.Signals.Signals;
using Zenject;

namespace Scripts._DI_Installers.Signals
{
    public class SignalBusInstall
    {
        public SignalBusInstall(DiContainer container)
        {
            SignalBusInstaller.Install(container);

            container.DeclareSignal<BalanceChangedSignal>();
            container.DeclareSignal<EnemyWaveСompleteSignal>();
            container.DeclareSignal<GameLoseSignal>();
            container.DeclareSignal<GameRestartSignal>();
            container.DeclareSignal<GameWinSignal>();
            container.DeclareSignal<BuildTurretSignal>();
        }
    }
}