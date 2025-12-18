using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Scripts.View.UI;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.ViewSystem
{
    public class ViewSystem
    {
        private readonly IDictionary<Type, BaseUI> _views = new Dictionary<Type, BaseUI>();

        private readonly DiContainer _projectContainer = null;
        private readonly ViewsPrefabMap _prefabMap;

        [Inject]
        public ViewSystem(DiContainer container, ViewsPrefabMap prefabMap)
        {
            _projectContainer = container;
            _prefabMap = prefabMap;
        }

        public async UniTask<TView> Show<TView>() where TView : BaseUI
        {
            var view = await Get<TView>();
            await view.ShowPopup();
            return view;
        }

        public async UniTask Reset(BaseUI view) =>
            await view.ResetView();

        public void HideAll()
        {
            foreach (KeyValuePair<Type, BaseUI> view in _views)
            {
                view.Value.gameObject.SetActive(false);
                view.Value.ResetView();
            }
        }

        public void RemoveView(BaseUI view)
        {
            if (_views.TryGetValue(view.GetType(), out BaseUI dialog))
            {
                _views.Remove(view.GetType());
                UnityEngine.Object.Destroy(dialog.gameObject);
            }
        }

        private UniTask<TView> Get<TView>() where TView : BaseUI
        {
            return _views.ContainsKey(typeof(TView))
                ? UniTask.FromResult(GetExisted(typeof(TView)) as TView)
                : LoadNew();

            BaseUI GetExisted(Type view)
            {
                if (_views.TryGetValue(view, out BaseUI dialog))
                    return dialog;

                throw new Exception($"Failed to get dialog {view} from DialogDictionary");
            }

            UniTask<TView> LoadNew()
            {
                BaseUI prefab = null;
                foreach (BaseUI view in _prefabMap.ViewUiPrefabs)
                {
                    if (view.GetType() == typeof(TView))
                    {
                        prefab = view;
                        break;
                    }
                }

                if (prefab == null)
                {
                    Debug.LogError($"{GetType().Name}: Failed to find view by '{typeof(TView)}' type in ViewSystem!");
                    return UniTask.FromResult<TView>(null);
                }

                try
                {
                    TView view = _projectContainer.InstantiatePrefabForComponent<TView>(prefab);
                    view.transform.SetParent(view.transform.root);
                    view.ResetView();

                    if (!_views.ContainsKey(view.GetType()))
                        _views.Add(view.GetType(), view);
                    else
                        Debug.LogError($"view with type {view} already exists in Views dictionary");

                    return UniTask.FromResult(view);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                    return UniTask.FromResult<TView>(null);
                }
            }
        }
    }
}