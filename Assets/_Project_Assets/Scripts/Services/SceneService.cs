using Cysharp.Threading.Tasks;
using Scripts.Services.Interfaces;
using Scripts.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scripts.Services
{
    public class SceneService : ISceneService
    {
        public UniTask LoadSceneWithUnity(Const.SceneNames.Scenes sceneName, LoadSceneMode sceneMode = LoadSceneMode.Single)
        {
            SceneManager.LoadScene(sceneName.ToString(), sceneMode);
            return UniTask.CompletedTask;
        }

        public async UniTask UnloadSceneWithUnity(Const.SceneNames.Scenes sceneName)
        {
            AsyncOperation async = SceneManager.UnloadSceneAsync(sceneName.ToString());
            while (async is { isDone: false })
                await UniTask.Yield();
        }
    }
}