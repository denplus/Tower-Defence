using Scripts.View._DI.Signals_DI.Signals;
using Zenject;

namespace Scripts.View._DI.Signals_DI
{
    public class SignalBusInstall
    {
        public SignalBusInstall(DiContainer container)
        {
            SignalBusInstaller.Install(container);

            container.DeclareSignal<OpenDialogSignal>();
        }
    }
}