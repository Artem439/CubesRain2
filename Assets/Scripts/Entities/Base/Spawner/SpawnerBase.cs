using System.Collections.Generic;
using Entities.Base.Interfaces;
using UnityEngine;

namespace Entities.Base.Spawner
{
    public abstract class SpawnerBase<T> : MonoBehaviour where T : Component, ISpawnable<T>
    {
        [SerializeField] protected PoolBase<T> _entitiesPool;
        [SerializeField] private List<Transform> _spawnPoints;

        public PoolBase<T> Pool => _entitiesPool;
        
        public int SpawnedTotal { get; protected set; }
        
        protected virtual void Spawn()
        {
            for (int i = 0; i < _spawnPoints.Count; i++)
            {
                Vector3 spawnPosition = _spawnPoints[i].position;
            
                T entity = _entitiesPool.Get();

                SpawnedTotal++;
            
                entity.Reset(spawnPosition);
                
                OnEntitySpawned(entity);
            
                entity.Released += OnReleased;
            }
        }

        protected virtual void OnEntitySpawned(T entity)
        {
        }

        protected virtual void OnReleased(T entity)
        {
            entity.Released -= OnReleased;
        
            _entitiesPool.Release(entity);
        }
    }
}