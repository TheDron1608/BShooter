using Game.Pooling;
using UnityEditor;
using UnityEngine;

namespace Game.WorldGen
{
    public class PoolableObjectSpawner : MonoBehaviour, IPoolableInitializable
    {
        [field: SerializeField] public PoolTypes SpawnType { get; private set; }
        public PoolObject SpawnedObject { get; private set; } = null;
        public bool SpawnOnInit = false;

        public void OnPoolObjectInitialized()
        {
            if (SpawnOnInit)
            {
                SpawnObject();
            }
        }

        public void OnPoolObjectStashed()
        {
            RemoveObject();
        }

        public PoolObject SpawnObject()
        {
            if (SpawnedObject != null) return null;

            SpawnedObject = PoolingManager.Instance.InitFreeObject(SpawnType, transform.position, transform.rotation, transform);
            return SpawnedObject;
        }

        public void RemoveObject()
        {
            PoolingManager.Instance.StashObject(SpawnedObject);
            SpawnedObject = null;
        }
    }
}
