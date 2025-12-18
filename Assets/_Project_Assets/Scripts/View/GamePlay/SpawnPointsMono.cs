using System.Collections.Generic;
using UnityEngine;

namespace Scripts.View.GamePlay
{
    public class SpawnPointsMono : MonoBehaviour
    {
        [SerializeField] private List<Transform> _spawnPoints;

        private int _lastSpawnPointIndex = 0;

        public Vector3 GetNextSpawnPoint() => 
            _spawnPoints[_lastSpawnPointIndex++ % _spawnPoints.Count].position;
    }
}
