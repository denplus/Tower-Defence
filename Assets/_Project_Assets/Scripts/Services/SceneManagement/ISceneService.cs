using Cysharp.Threading.Tasks;
using Scripts.Utils;
using UnityEngine.SceneManagement;

namespace Scripts.Services.SceneManagement
{
    public interface ISceneService
    {
        UniTask LoadSceneWithUnity(Const.SceneNames.Scenes sceneName, LoadSceneMode sceneMode = LoadSceneMode.Single);
        UniTask UnloadSceneWithUnity(Const.SceneNames.Scenes sceneName);
    }
}