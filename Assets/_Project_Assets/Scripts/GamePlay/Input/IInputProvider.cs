using System;

namespace Scripts.GamePlay.Input
{
    public interface IInputProvider
    {
        event Action DoubleJump;
        event Action<bool> SpeedIncrease;

        float Speed { get; }
        float GetMove();
        bool GetJumpStateDown();
        bool GetJumpStateUp();
    }
}