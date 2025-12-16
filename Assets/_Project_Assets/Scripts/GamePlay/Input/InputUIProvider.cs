using System;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.GamePlay.Input
{
    public class InputUIProvider : MonoBehaviour, IInputProvider
    {
        [SerializeField] private SpeedButton speedIncrease;
        [SerializeField] private Button jumpIncrease;
        [SerializeField] private Joystick joystick;

        public event Action DoubleJump;
        public event Action<bool> SpeedIncrease;
        public float Speed => joystick.Speed;

        private void Start() =>
            jumpIncrease.onClick.AddListener(IncreaseJump);

        private void Update() =>
            SpeedIncrease?.Invoke(speedIncrease.IsSpeedButtonPressed);

        private void IncreaseJump() =>
            DoubleJump?.Invoke();

        public float GetMove() =>
            joystick.Horizontal;

        public bool GetJumpStateDown() =>
            joystick.Vertical >= 0.5f;

        public bool GetJumpStateUp() => 
            false;

        private void OnDestroy() =>
            jumpIncrease.onClick.RemoveListener(IncreaseJump);
    }
}