using UnityEngine;

namespace Scripts.Data
{
    [CreateAssetMenu(menuName = "Data/PlayerLivesData", order = 0)]
    public class PlayerLiveData : ScriptableObject, IPlayerLivesData
    {
        [field: SerializeField] public int MaxLives { get; private set; }
    }

    public interface IPlayerLivesData
    {
        int MaxLives { get; }
    }
}