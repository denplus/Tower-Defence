using Scripts.View.View;

namespace Scripts.Signals_DI.Signals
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