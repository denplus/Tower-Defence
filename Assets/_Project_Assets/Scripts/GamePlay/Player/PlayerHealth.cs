using Scripts.Data;
using Scripts.Signals_DI.Signals;
using UnityEngine;
using Zenject;

namespace Scripts.GamePlay.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        public bool IsAlive => _currentHp > 0;

        private int _currentHp;
        private SignalBus _signalBus;
        private IPlayerLivesData _playerLiveData;
      
        [Inject]
        private void Init(SignalBus signalBus, IPlayerLivesData playerLiveData)
        {
            _playerLiveData = playerLiveData;
            _signalBus = signalBus;
        }
        
        void Start()
        {
            _currentHp = _playerLiveData.MaxLives;
        }

        public void ChangeHealth(int value)
        {
            _currentHp = Mathf.Clamp(_currentHp + value, 0, _playerLiveData.MaxLives);
            _signalBus.TryFire(new PlayerHealthChangeSignal(_currentHp));
        }
    }
}
