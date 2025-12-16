using Cysharp.Threading.Tasks;
using Scripts.Services.Interfaces;
using UnityEngine;
using Zenject;

namespace Scripts.View.View
{
    public class GameCongratulationsPopup : BaseUI
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip winClip;

        private ISettingsProvider _settingsProvider;

        [Inject]
        private void Init(ISettingsProvider settingsProvider)
        {
            _settingsProvider = settingsProvider;
        }

        public override async UniTask ShowPopup()
        {
            base.ShowPopup();

            if (_settingsProvider.IsSoundOn)
                audioSource.PlayOneShot(winClip);

            await UniTask.WaitForSeconds(audioSource.clip?.length ?? 2f);
            await HidePopup();
        }
    }
}