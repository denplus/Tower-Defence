using Cysharp.Threading.Tasks;
using DG.Tweening;
using Scripts.Signals_DI.Signals;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.View
{
    public class BaseUI : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup canvasGroup;
        [SerializeField] protected Button closeBtn;

        protected Sequence Sequence;
        protected SignalBus SignalBus;

        [Inject]
        private void Init(SignalBus bus) =>
            SignalBus = bus;

        protected virtual void Start() =>
            closeBtn.onClick.AddListener(ClosePopup);

        public virtual UniTask ShowPopup() // override to add animations
        {
            SignalBus.TryFire(new OpenDialogSignal(this, true));
            gameObject.SetActive(true);
            return UniTask.CompletedTask;
        }

        public virtual UniTask HidePopup() // override to add animations
        {
            SignalBus.TryFire(new OpenDialogSignal(this, false));
            gameObject.SetActive(false);
            return UniTask.CompletedTask;
        }

        public virtual UniTask ResetView() =>
            UniTask.CompletedTask;

        private async void ClosePopup() =>
            await HidePopup();

        protected virtual void OnDestroy() =>
            closeBtn.onClick.RemoveListener(ClosePopup);
    }
}