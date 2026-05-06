using Entities.Base.Interfaces;
using Entities.Base.Spawner;
using TMPro;
using UnityEngine;

namespace UI.Base
{
    public abstract class BaseSpawnerStats<T> : MonoBehaviour where T : Component, ISpawnable<T>
    {
        [SerializeField] private SpawnerBase<T> _spawner;
        
        [SerializeField] private TextMeshProUGUI _entityAllCount;
        [SerializeField] private TextMeshProUGUI _entitySpawnedCount;
        [SerializeField] private TextMeshProUGUI _entityActiveCount;
    
        private void Update()
        {
            _entityAllCount.text = $"All: {_spawner.Pool.CountAll}";
            _entitySpawnedCount.text = $"Spawned: {_spawner.SpawnedTotal}";
            _entityActiveCount.text = $"Active: {_spawner.Pool.CountActive}";
        }
    }
}