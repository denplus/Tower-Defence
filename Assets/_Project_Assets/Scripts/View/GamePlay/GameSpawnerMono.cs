using Cysharp.Threading.Tasks;
using Scripts.View.GamePlay.Controllers;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay
{
    public class GameSpawnerMono : MonoBehaviour
    {
        [Inject] private SpawnController _spawnController;

        private void Start() => 
            _spawnController.Spawn(destroyCancellationToken).Forget();
    }
}