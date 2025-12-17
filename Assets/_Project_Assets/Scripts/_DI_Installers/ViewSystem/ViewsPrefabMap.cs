using System.Collections.Generic;
using Scripts.View.UI;
using UnityEngine;

namespace Scripts._DI_Installers.ViewSystem
{
    [CreateAssetMenu(fileName = "ViewsPrefabsMap", menuName = "ProjectData/ViewsPrefabsMap")]
    public class ViewsPrefabMap : ScriptableObject
    {
        [SerializeField] private List<BaseUI> _viewUiPrefabs = new();
        public IEnumerable<BaseUI> ViewUiPrefabs => _viewUiPrefabs;
    }
}