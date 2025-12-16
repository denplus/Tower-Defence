using System.Collections;
using Scripts.GamePlay.Player;
using Scripts.Signals_DI.Signals;
using UnityEngine;
using Zenject;

namespace Scripts.GamePlay
{
    public class DistanceManager : MonoBehaviour
    {
        private Transform _spawnPoint;
        private PlayerController _playerController;
        private SignalBus _signalBus;

        private Coroutine _checkDistance;

        [Inject]
        private void Init(Transform spawnPoint, PlayerController playerController, SignalBus signalBus)
        {
            _spawnPoint = spawnPoint;
            _playerController = playerController;
            _signalBus = signalBus;
        }

        private void Start()
        {
            if (_checkDistance != null)
                StopCoroutine(_checkDistance);

            _checkDistance = StartCoroutine(CheckDistance(0.25f));
        }

        private IEnumerator CheckDistance(float delay)
        {
            WaitForSeconds wait = new WaitForSeconds(delay);
            Transform cachedTransform = _playerController.gameObject.transform;

            while (_playerController.gameObject.activeInHierarchy)
            {
                var distance = Vector3.Distance(_spawnPoint.position, cachedTransform.position);
                _signalBus.TryFire(new PlayerDistanceChangeSignal(Mathf.FloorToInt(distance)));
                yield return wait;
            }
        }

        private void OnDestroy()
        {
            if (_checkDistance != null)
                StopCoroutine(_checkDistance);
        }
    }
}