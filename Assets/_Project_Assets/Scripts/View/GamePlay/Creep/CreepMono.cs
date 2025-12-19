using Scripts.View.GamePlay.Health;
using Scripts.View.GamePlay.UnitBehaviour;
using UnityEngine;

namespace Scripts.View.GamePlay.Creep
{
    [RequireComponent(typeof(HealthUnitMono))]
    public class CreepMono : MonoBehaviour
    {
        private HealthUnitMono _healthUnit;
        private IBehavior<CreepMono> _behavior;

        private void Start() =>
            _healthUnit = GetComponent<HealthUnitMono>();

        public bool TryHit(int damage) =>
            _healthUnit.TryReduceHealth(damage);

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