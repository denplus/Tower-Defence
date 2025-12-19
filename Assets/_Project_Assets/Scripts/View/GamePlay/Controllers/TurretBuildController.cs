using System;
using System.Threading;
using UnityEngine;

namespace Scripts.View.GamePlay.Controllers
{
    public class TurretBuildController : IDisposable
    {
        private CancellationToken _destroyCancellationToken;
        private Camera _camera;
        
        private readonly RaycastHit[] _raycast = new RaycastHit[8];
        private GameObject _go;

        public void Init(Camera camera, CancellationToken destroyCancellationToken, GameObject go)
        {
            _camera = camera;
            _destroyCancellationToken = destroyCancellationToken;

            _go = go;
        }

        public void Tick(float _)
        {
            if (_camera == null)
                return;

            Vector3 sp = Input.mousePosition;
            if (!float.IsFinite(sp.x) || !float.IsFinite(sp.y))
                return;
            if (sp.x < 0 || sp.y < 0 || sp.x > Screen.width || sp.y > Screen.height)
                return;

            Ray ray = _camera.ScreenPointToRay(sp);
            QueryTriggerInteraction triggerMode = QueryTriggerInteraction.Collide;
            if (Physics.RaycastNonAlloc(ray,  _raycast, 500f, ~0, triggerMode) > 0)
            {
                foreach (var raycast in _raycast)
                {
                    if (raycast.collider != null)
                    {
                        var rot = Quaternion.LookRotation(raycast.normal);
                        if (Physics.CheckBox(raycast.point, Vector3.one, rot, ~0, triggerMode))
                        {
                            _go.transform.position = raycast.point;
                        }
                    }
                }
            }
        }

        public void Dispose()
        {
        }
    }
}