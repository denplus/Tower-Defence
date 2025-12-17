using Scripts.View.GamePlay.Input;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.Scene
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private Transform[] _spawnPoints;
        [SerializeField] private InputProvider _inputProvider;

        public override void InstallBindings()
        {
            Container.BindInstance(_inputProvider);
            Container.BindInstance(_spawnPoints);
        }
    }
}