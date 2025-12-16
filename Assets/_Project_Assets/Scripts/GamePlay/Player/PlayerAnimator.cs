using UnityEngine;

namespace Scripts.GamePlay.Player
{
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        public void PlayTrigger(int animName)
        {
            animator.SetTrigger(animName);
        }

        public void PlayBool(int animName, bool state)
        {
            animator.SetBool(animName, state);
        }
        
        public void PlayFloat(int animName, float value)
        {
            animator.SetFloat(animName, value);
        }
    }
}