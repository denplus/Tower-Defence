using Scripts._DI_Installers.Signals.Signals;
using Scripts.View.GamePlay.Controllers;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay
{
    public class EnemySpawnerMono : MonoBehaviour
    {
        [Inject] private SpawnController _spawnController;

        private void Start()
        {
            _spawnController.SetCancellationToken(destroyCancellationToken);
            _spawnController.StartSpawn(new EnemyWaveСompleteSignal(0));
        }

        private void OnDestroy()
        {
            _spawnController.Dispose();
        }
    }
}