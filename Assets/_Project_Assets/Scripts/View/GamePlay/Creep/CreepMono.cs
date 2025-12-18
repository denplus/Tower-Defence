using Scripts.View.GamePlay.UnitBehaviour;
using UnityEngine;

namespace Scripts.View.GamePlay.Creep
{
    public class CreepMono : MonoBehaviour
    {
        private IBehavior<CreepMono> _behavior;

        public void SetBehavior(IBehavior<CreepMono> behavior)
        {
            _behavior = behavior;
            _behavior.OnSpawn(this);
        }

        private void Update() => 
            _behavior?.Tick(this, Time.deltaTime);

        private void OnDisable() => 
            _behavior?.OnDespawn(this);

       
    }
}