using Entities.Base.Spawner;
using Entities.Cube.Spawner;
using UnityEngine;

namespace Entities.Sphere.Spawner
{
    public class SphereSpawner : SpawnerBase<Sphere>
    {
        [SerializeField] private CubeSpawner _cubeSpawner;

        private void OnEnable()
        {
            _cubeSpawner.CubeSpawned += OnCubeSpawned;
        }

        private void OnDisable()
        {
            _cubeSpawner.CubeSpawned -= OnCubeSpawned;
        }

        private void OnCubeSpawned(Cube.Cube cube)
        {
            cube.Released += OnCubeReleased;
        }

        private void OnCubeReleased(Cube.Cube cube)
        {
            cube.Released -= OnCubeReleased;
            
            Vector3 position = cube.transform.position;
            
            Sphere sphere = _entitiesPool.Get();

            SpawnedTotal++;
            
            sphere.Reset(position);
            sphere.Released += OnReleased;
        }
    }
}