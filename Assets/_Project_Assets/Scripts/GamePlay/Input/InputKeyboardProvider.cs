using System;
using UnityEngine;

namespace Scripts.GamePlay.Input
{
    public class InputKeyboardProvider : MonoBehaviour, IInputProvider
    {
        public float Speed => GetMove();
        
        // TODO: implement on keyboard
        public event Action DoubleJump;
        public event Action<bool> SpeedIncrease;

        private void Update()
        {
            if (UnityEngine.Input.GetKey(KeyCode.Z)) 
                DoubleJump?.Invoke();
            
            if (UnityEngine.Input.GetKey(KeyCode.X)) 
                SpeedIncrease?.Invoke(false);
        }

        public float GetMove() => 
            UnityEngine.Input.GetAxis("Horizontal");

        public bool GetJumpStateDown() => 
            UnityEngine.Input.GetButtonDown("Jump");

        public bool GetJumpStateUp() => 
            UnityEngine.Input.GetButtonUp("Jump");
    }
}