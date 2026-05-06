using System;
using System.Collections;
using Entities.Base.Spawner;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Entities.Cube.Spawner
{
    public class CubeSpawner : SpawnerBase<Cube>
    {
        [SerializeField] private float _spawnDelay;
        
        public event Action<Cube> CubeSpawned;

        private void Start()
        {
            StartCoroutine(SpawnRoutine());
        }

        protected override void OnEntitySpawned(Cube entity)
        {
            CubeSpawned?.Invoke(entity);
        }
    
        private IEnumerator SpawnRoutine()
        {
            WaitForSeconds delay = new WaitForSeconds(_spawnDelay);

            while (enabled)
            {
                yield return delay;
                Spawn();
            }
        }
    }
}