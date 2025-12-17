using Cysharp.Threading.Tasks;
using Scripts.View._DI.Signals_DI.Signals;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class BaseUI : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup _canvasGroup;
        [SerializeField] protected Button _closeBtn;

        private SignalBus _signalBus;

        [Inject]
        private void Init(SignalBus bus) =>
            _signalBus = bus;

        protected virtual void Start() =>
            _closeBtn?.onClick.AddListener(ClosePopup);

        public virtual UniTask ShowPopup() // override to add animations
        {
            _signalBus.TryFire(new OpenDialogSignal(this, true));
            gameObject.SetActive(true);
            return UniTask.CompletedTask;
        }

        public virtual UniTask HidePopup() // override to add animations
        {
            _signalBus.TryFire(new OpenDialogSignal(this, false));
            gameObject.SetActive(false);
            return UniTask.CompletedTask;
        }

        public virtual UniTask ResetView() =>
            UniTask.CompletedTask;

        private async void ClosePopup() =>
            await HidePopup();

        protected virtual void OnDestroy() =>
            _closeBtn?.onClick.RemoveListener(ClosePopup);
    }
}