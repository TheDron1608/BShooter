using Game.Worlds;
using Global;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Pooling
{
    [DefaultExecutionOrder(ExecutionOrders.POOL_OBJECTS_INITIALIZATION_ORDER)]
    public class PoolingManager : MonoBehaviour
    {
        [Serializable]
        private class TypePool
        {
            [SerializeField] private List<PoolObject> _prefabs = new();
            [SerializeField] private int _starPoolSize = 0;
            private int _lastPickedPrefabIndex = 0;
            private List<PoolObject> _totalPoolObjs = new();
            private List<PoolObject> _activePoolObjs = new();
            private List<PoolObject> _inactivePoolObjs = new();

            public void InitStartPool()
            {
                ExtendPoolCapacity(_starPoolSize);
            }

            public void ExtendPoolCapacity(int newCapacity)
            {
                for (int i = _totalPoolObjs.Count; i < newCapacity; i++)
                {
                    CreateNewPoolObject();
                }
            }

            public void CreateNewPoolObject()
            {
                PoolObject newPoolObj = Instantiate(_prefabs[_lastPickedPrefabIndex].gameObject).GetComponent<PoolObject>();
                _lastPickedPrefabIndex = (_lastPickedPrefabIndex + 1) % _prefabs.Count;

                _totalPoolObjs.Add(newPoolObj);

                StashObject(newPoolObj);
            }

            public void StashObject(PoolObject poolObject)
            {
                if (poolObject == null) return;

                foreach (var poolInitializable in poolObject.GetComponentsInChildren<IWorldPoolObj>())
                {
                    poolInitializable.OnPoolObjectStashed();
                }

                poolObject.gameObject.SetActive(false);
                poolObject.transform.SetParent(Instance.transform);

                _inactivePoolObjs.Add(poolObject);
                _activePoolObjs.Remove(poolObject);
            }

            public PoolObject InitFreeObject(World world, Vector3 position, Quaternion rotation, Transform parent)
            {
                if (_prefabs.Count == 0)
                {
                    Debug.LogWarning("one of TypePools at PoolManager contains no prefabs");
                    return null;
                }

                if (_inactivePoolObjs.Count == 0) CreateNewPoolObject();

                PoolObject randomStoredObj = _inactivePoolObjs.PickRandomItem();

                randomStoredObj.transform.position = position;
                randomStoredObj.transform.rotation = rotation;
                randomStoredObj.transform.parent = parent;

                randomStoredObj.transform.SetTagForAllChildren(world.Layer);

                foreach (var poolInitializable in randomStoredObj.GetComponentsInChildren<IWorldPoolObj>())
                {
                    poolInitializable.OnPoolObjectInitialized(world);
                }

                randomStoredObj.gameObject.SetActive(true);

                _inactivePoolObjs.Remove(randomStoredObj);
                _activePoolObjs.Add(randomStoredObj);

                return randomStoredObj;
            }
        }

        public static PoolingManager Instance;

        private void Awake()
        {
            if (Instance != null) throw new UnityException("PoolingManager instance already exists");
            DontDestroyOnLoad(this);
            Instance = this;

            foreach (var typePool in _pool)
            {
                typePool.Value.InitStartPool();
            }
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        [SerializeField] private Dictionary<PoolTypes, TypePool> _pool = new();

        public void ExtendPoolCapacity(PoolTypes type, int newCapacity)
        {
            _pool[type].ExtendPoolCapacity(newCapacity);
        }

        public void StashObject(PoolObject poolObject)
        {
            if (poolObject == null) return;
            _pool[poolObject.Type].StashObject(poolObject);
        }

        public PoolObject InitFreeObject(World world, PoolTypes type, Vector3 position, Quaternion rotation, Transform parent)
        {
            return _pool[type].InitFreeObject(world, position, rotation, parent);
        }
    }
}
