using Cinemachine;
using Scripts.GamePlay;
using Scripts.GamePlay.Input;
using Scripts.GamePlay.Player;
using UnityEngine;
using Zenject;

namespace Scripts.Installers_DI
{
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private TokenController tokenController;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private CinemachineVirtualCamera cineMachineVirtualCamera;
        [SerializeField] private InputUIProvider inputUIProvider;
        [SerializeField] private InputKeyboardProvider keyboardProvider;

        public override void InstallBindings()
        {
            Container.Bind<IInputProvider>().FromInstance(inputUIProvider);
            
            Container.BindInstance(tokenController);
            Container.BindInstance(spawnPoint);
            Container.BindInstance(cineMachineVirtualCamera);
            Container.BindInstance(playerController);
        }
    }
}