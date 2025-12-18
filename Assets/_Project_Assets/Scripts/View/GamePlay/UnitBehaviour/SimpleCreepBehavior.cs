using Scripts.View.GamePlay.Creep;
using UnityEngine;

namespace Scripts.View.GamePlay.UnitBehaviour
{
    public class SimpleCreepBehavior : IBehavior<CreepMono>
    {
        private readonly PlayerCampMono _playerCamp;
        private readonly SpawnPointsMono _spawnPoints;
        
        private Transform _cachedTransform;

        public SimpleCreepBehavior(PlayerCampMono playerCamp, SpawnPointsMono spawnPoints)
        {
            _playerCamp = playerCamp;
            _spawnPoints = spawnPoints;
        }
       
        public void OnSpawn(CreepMono view)
        {
            _cachedTransform = view.transform;
            _cachedTransform.position = _spawnPoints.GetNextSpawnPoint();
            
            Vector3 dir = _playerCamp.transform.position - _cachedTransform.position;
            _cachedTransform.rotation = Quaternion.LookRotation(dir, _cachedTransform.up);
        }

        public void Tick(CreepMono view, float dt)
        {
            view.transform.position = Vector3.MoveTowards(view.transform.position, _playerCamp.transform.position, dt);
        }

        public void OnDespawn(CreepMono view)
        {
        }
    }
}