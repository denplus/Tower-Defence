using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Scripts.Utils
{
    public static class ListUtil
    {
        public static List<T> GetUniqueElementsList<T>(List<T> list, int count) where T : class
        {
            if (list.Count <= count)
                return list;

            List<T> tempList = new List<T>();
            do
            {
                int index = Random.Range(0, list.Count);
                if (tempList.Contains(list[index]) == false)
                    tempList.Add(list[index]);
            } while (tempList.Count != count);

            return tempList;
        }
    }
    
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

    public static class AnimatorUtil
    {
        public static bool HasParameterWithHash(this Animator animator, int hash) => 
            animator.parameters.Any(param => param.nameHash == hash);
    }
}