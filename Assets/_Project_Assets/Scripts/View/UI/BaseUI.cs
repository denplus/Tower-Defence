using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.View.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class BaseUI : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup _canvasGroup;
        [SerializeField] protected Button _closeBtn;

        protected virtual void Start() =>
            _closeBtn?.onClick.AddListener(ButtonPress);

        public virtual UniTask ShowPopup() // override to add animations
        {
            gameObject.SetActive(true);
            return UniTask.CompletedTask;
        }

        public virtual UniTask HidePopup() // override to add animations
        {
            gameObject.SetActive(false);
            return UniTask.CompletedTask;
        }

        public virtual UniTask ResetView() =>
            UniTask.CompletedTask;

        protected virtual async void ButtonPress()
        {
            try
            {
                await HidePopup();
            }
            catch (Exception ex)
            {
                // TODO handle exception
            }
        }

        protected virtual void OnDestroy() =>
            _closeBtn?.onClick.RemoveListener(ButtonPress);
    }
}