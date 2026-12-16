using Game.Pooling;
using Game.Worlds;
using System;
using UnityEngine;

namespace Game.WorldGen
{
    public class PoolableObjectSpawner : MonoBehaviour, IWorldPoolObj
    {
        [field: SerializeField] public PoolTypes SpawnType { get; private set; }
        public PoolObject SpawnedStaticObject { get; private set; } = null;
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
            if (SpawnedStaticObject != null && !SpawnedStaticObject.IsMovableObject)
            {
                RemoveStaticObject();
            }
            _world = null;
        }

        public PoolObject SpawnObject()
        {
            if (SpawnedStaticObject != null) throw new InvalidOperationException("spawner can not spawn any new objects if that spawner is holding static object, remove static object first");

            PoolObject newObject = PoolingManager.Instance.InitFreeObject(_world, SpawnType, transform.position, transform.rotation, transform);

            if (newObject.IsMovableObject)
            {
                newObject.transform.parent = _world.DynamicObjects;
            }
            else
            {
                SpawnedStaticObject = newObject;
            }

            return newObject;
        }

        public PoolObject SpawnExistingObject(PoolObject spawnObject, bool overridePosition = true, bool overideRotation = true)
        {
            if (SpawnedStaticObject != null) throw new InvalidOperationException("spawner can not spawn any new objects if that spawner is holding static object, remove static object first");

            spawnObject.RemoveFromWorld();

            if (overridePosition) spawnObject.transform.position = transform.position;
            if (overideRotation) spawnObject.transform.rotation = transform.rotation;

            if (spawnObject.IsMovableObject)
            {
                spawnObject.transform.parent = _world.DynamicObjects;
            }
            else
            {
                SpawnedStaticObject = spawnObject;
                spawnObject.transform.parent = transform;
            }

            spawnObject.SetWorld(_world);

            return spawnObject;
        }

        public void RemoveStaticObject()
        {
            PoolingManager.Instance.StashObject(SpawnedStaticObject);
            SpawnedStaticObject = null;
        }
    }
}
