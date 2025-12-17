using Scripts.View.UI;

namespace Scripts._DI_Installers.Signals.Signals
{
    public class OpenDialogSignal
    {
        public readonly BaseUI Dialog;
        public readonly bool IsOpen;

        public OpenDialogSignal(BaseUI dialog, bool isOpen)
        {
            Dialog = dialog;
            IsOpen = isOpen;
        }
    }
}