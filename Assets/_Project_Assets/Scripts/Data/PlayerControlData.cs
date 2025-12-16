using UnityEngine;

namespace Scripts.Data
{
    [CreateAssetMenu(menuName = "Data/PlayerControlData", order = 0)]
    public class PlayerControlData : ScriptableObject, IPlayerControlData
    {
        [field: SerializeField] public float DefaultSpeed { get; private set; }
        [field: SerializeField] public float RunModifier { get; private set; }
        [field: SerializeField] public float JumpModifier { get; private set; }
        [field: SerializeField] public float JumpTakeOffSpeed { get; private set; }
        [field: SerializeField] public float JumpDeceleration { get; private set; }
    }

    public interface IPlayerControlData
    {
        float DefaultSpeed { get; }
        float RunModifier { get; }
        float JumpModifier { get; }
        float JumpTakeOffSpeed { get; }
        float JumpDeceleration { get; }
    }
}