using Scripts.View.GamePlay;
using Scripts.View.GamePlay.Controllers;
using Scripts.View.GamePlay.Input;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.Scene
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private SpawnPointsMono _spawnPoints;
        [SerializeField] private PlayerCampMono _playerCamp;

        public override void InstallBindings()
        {
            Container.BindInstance(_spawnPoints);
            Container.BindInstance(_playerCamp);
            
            Container.BindInterfacesAndSelfTo<SpawnController>().AsSingle();
            
            Container.Bind<GameSpawnerMono>().FromComponentInHierarchy().AsSingle();
            Container.Bind<InputProvider>().FromComponentInHierarchy().AsSingle();
        }
    }
}