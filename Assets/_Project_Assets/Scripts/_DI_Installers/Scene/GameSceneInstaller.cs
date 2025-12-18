using Scripts.View.GamePlay;
using Scripts.View.GamePlay.Controllers;
using Scripts.View.GamePlay.Input;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.Scene
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private Transform[] _spawnPoints;

        public override void InstallBindings()
        {
            Container.BindInstance(_spawnPoints);
            
            Container.BindInterfacesAndSelfTo<SpawnController>().AsSingle();
            
            Container.Bind<GameSpawnerMono>().FromComponentInHierarchy().AsSingle();
            Container.Bind<InputProvider>().FromComponentInHierarchy().AsSingle();
        }
    }
}