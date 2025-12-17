using Scripts.View.GamePlay.Input;
using UnityEngine;
using Zenject;

namespace Scripts.View._DI.Scene_DI
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private InputUIProvider inputUIProvider;
        [SerializeField] private InputKeyboardProvider keyboardProvider;

        public override void InstallBindings()
        {
            Container.Bind<IInputProvider>().FromInstance(inputUIProvider);
            Container.BindInstance(spawnPoint);
        }
    }
}