using Scripts.View.GamePlay.Controllers;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay
{
    public class TurretBuilderMono : MonoBehaviour
    {
        [Inject] private TurretBuildController _turretBuildController;
        [SerializeField] private GameObject _go;

        private void Start()
        {
            _turretBuildController.Init(Camera.main, destroyCancellationToken, _go);
        }

        private void Update()
        {
            _turretBuildController.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            _turretBuildController.Dispose();
        }
    }
}