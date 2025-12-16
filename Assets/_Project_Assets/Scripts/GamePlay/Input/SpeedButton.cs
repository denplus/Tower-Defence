using UnityEngine;
using UnityEngine.EventSystems;

namespace Scripts.GamePlay.Input
{
    public class SpeedButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool IsSpeedButtonPressed { get; private set; }

        public void OnPointerDown(PointerEventData eventData) => 
            IsSpeedButtonPressed = true;

        public void OnPointerUp(PointerEventData eventData) => 
            IsSpeedButtonPressed = false;
    }
}