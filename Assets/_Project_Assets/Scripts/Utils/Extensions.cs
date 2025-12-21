using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scripts.Utils
{
    public static class MonoUtil
    {
        public static  bool TryGetComponentInParent<T>(GameObject go, out T comp) where T : Component
        {
            comp = go.GetComponentInParent<T>();
            return comp != null;
        }
    }

    public static class InputUtil
    {
        public static bool IsOverUI(Vector2 touchPosition)
        {
            PointerEventData pointerEventData = new PointerEventData(EventSystem.current)
            {
                position = touchPosition
            };

            List<RaycastResult> rayCastResults = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerEventData, rayCastResults);

            foreach (RaycastResult castResult in rayCastResults)
            {
                if (castResult.gameObject.GetComponent<Image>())
                    return true;
            }

            return false;
        }
    }
}