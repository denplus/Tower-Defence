using Scripts.View.UI;

namespace Scripts._DI_Installers.Signals.Signals
{
    public class OpenDialogSignal
    {
        public BaseUI Dialog { get; private set; }
        public bool IsOpen { get; private set; }

        public OpenDialogSignal(BaseUI dialog, bool isOpen)
        {
            Dialog = dialog;
            IsOpen = isOpen;
        }
    }
}