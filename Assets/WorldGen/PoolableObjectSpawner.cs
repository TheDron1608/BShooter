using Game.Pooling;
using Game.Worlds;
using UnityEngine;

namespace Game.WorldGen
{
    public class PoolableObjectSpawner : MonoBehaviour, IWorldPoolObj
    {
        [field: SerializeField] public PoolTypes SpawnType { get; private set; }
        public PoolObject SpawnedObject { get; private set; } = null;
        public bool SpawnOnInit = false;

        private World _world;

        public void OnPoolObjectInitialized(World world)
        {
            _world = world;
            if (SpawnOnInit)
            {
                SpawnObject();
            }
        }

        public void OnPoolObjectStashed()
        {
            if (SpawnedObject != null && !SpawnedObject.IsMovableObject)
            {
                RemoveObject();
            }
            _world = null;
        }

        public PoolObject SpawnObject()
        {
            if (SpawnedObject != null) return null;

            SpawnedObject = PoolingManager.Instance.InitFreeObject(_world, SpawnType, transform.position, transform.rotation, transform);
            if (SpawnedObject.IsMovableObject)
            {
                SpawnedObject.transform.parent = _world.DynamicObjects;
            }

            return SpawnedObject;
        }

        public PoolObject SpawnExistingObject(PoolObject spawnObject, bool overridePosition = true, bool overideRotation = true)
        {
            if (SpawnedObject != null) return null;

            spawnObject.Spawner?.ForgetAboutObject();
            spawnObject.RemoveFromWorld();

            if (overridePosition) spawnObject.transform.position = transform.position;
            if (overideRotation) spawnObject.transform.rotation = transform.rotation;
            spawnObject.transform.parent = spawnObject.IsMovableObject ? _world.DynamicObjects : transform;

            spawnObject.SetWorld(_world, this);

            SpawnedObject = spawnObject;
            return spawnObject;
        }

        public void RemoveObject()
        {
            PoolingManager.Instance.StashObject(SpawnedObject);
            SpawnedObject = null;
        }

        public void ForgetAboutObject()
        {
            SpawnedObject = null;
        }
    }
}
