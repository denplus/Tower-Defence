using Scripts.GamePlay.Input;
using Scripts.Services.Interfaces;
using UnityEngine;
using Zenject;

namespace Scripts.GamePlay.Sound
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private float speedPitchModifier;
        
        private IInputProvider _inputProvider;
        private ISettingsProvider _settingsProvider;
        private AudioSource _audioSource;

        private float _startVolume;

        [Inject]
        private void Init(IInputProvider inputProvider, ISettingsProvider settingsProvider)
        {
            _inputProvider = inputProvider;
            _settingsProvider = settingsProvider;

            _audioSource = GetComponent<AudioSource>();
            _startVolume = _audioSource.volume;
        }

        private void Update()
        {
            if (_settingsProvider.IsMusicOn)
            {
                _audioSource.volume = _startVolume;
                _audioSource.pitch = 1f + Mathf.Abs(_inputProvider.Speed) * speedPitchModifier;
            }
            else
            {
                _audioSource.volume = 0f;
            }
        }
    }
}