using Scripts.Services.Interfaces;
using UnityEngine;
using Zenject;

namespace Scripts.GamePlay.Player
{
    [RequireComponent(typeof(AudioSource))]
    public class PlayerAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip jumpAudio;
        [SerializeField] private AudioClip respawnAudio;
        [SerializeField] private AudioClip ouchAudio;

        private AudioSource _audioSource;
        private ISettingsProvider _settingsProvider;

        [Inject]
        private void Init(ISettingsProvider settingsProvider)
        {
            _settingsProvider = settingsProvider;
        }

        private void Start()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        public void PlayJump()
        {
            if (_settingsProvider.IsSoundOn)
                _audioSource.PlayOneShot(jumpAudio);
        }

        public void PlayHit()
        {
            if (_settingsProvider.IsSoundOn)
                _audioSource.PlayOneShot(ouchAudio);
        }

        public void PlayRespawn()
        {
            if (_settingsProvider.IsSoundOn)
                _audioSource.PlayOneShot(respawnAudio);
        }
    }
}