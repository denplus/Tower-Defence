using System;
using UnityEngine;

namespace Scripts.View.GamePlay.Input
{
    public class InputProvider : MonoBehaviour
    {
        private IInputProvider _inputProvider;

        private void Awake()
        {
#if UNITY_EDITOR
            _inputProvider = new KeyboardInput();
#else
            _inputProvider = new TouchInput();
#endif
        }

        private void Update()
        {
            _inputProvider.UpdateTick();
        }
    }
}