using Scripts.View.GamePlay.Input;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.Scene
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private Transform[] _spawnPoints;
        [SerializeField] private InputUIProvider inputUIProvider;
        [SerializeField] private InputKeyboardProvider keyboardProvider;

        public override void InstallBindings()
        {
            Container.Bind<IInputProvider>().FromInstance(inputUIProvider);
            Container.BindInstance(_spawnPoints);
        }
    }
}