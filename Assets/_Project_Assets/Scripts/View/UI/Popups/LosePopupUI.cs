using Scripts._DI_Installers.Signals.Signals;
using Zenject;

namespace Scripts.View.UI.Popups
{
    public class LosePopupUI : BaseUI
    {
        [Inject] private SignalBus _signalBus;

        protected override void ButtonPress()
        {
            _signalBus.TryFire<GameRestartSignal>();
            base.ButtonPress();
        }
    }
}