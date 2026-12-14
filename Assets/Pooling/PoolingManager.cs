using Global;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Pooling
{
    [DefaultExecutionOrder(ExecutionOrders.POOL_OBJECTS_INITIALIZATION_ORDER)]
    public class PoolingManager : MonoBehaviour
    {
        public static PoolingManager Instance;

        private void Awake()
        {
            if (Instance != null) throw new UnityException("PoolingManager instance already exists");
            DontDestroyOnLoad(this);
            Instance = this;
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        [field: SerializeField] private Dictionary<PoolTypes, List<PoolObject>> _prefabPool = new();
        private Dictionary<PoolTypes, int> _lastCreatedPoolObjectIndex = new();
        private Dictionary<PoolTypes, List<PoolObject>> _pooledItems = new();
        private Dictionary<PoolTypes, List<PoolObject>> _inactiveItems = new();
        private Dictionary<PoolTypes, List<PoolObject>> _activeItems = new();

        public void ExtendPoolCapacity(PoolTypes type)
        {
            ExtendPoolCapacity(type, _prefabPool[type].Count);
        }

        public void ExtendPoolCapacity(PoolTypes type, int newCapacity)
        {
            for (int i = _prefabPool[type].Count; i < newCapacity; i++)
            {
                CreateNewPoolObject(type);
            }
        }

        private void CreateNewPoolObject(PoolTypes type)
        {
            if (!_prefabPool.ContainsKey(type) || _prefabPool[type].Count == 0) throw new InvalidOperationException($"not found any prefabs for pool of type: {type}");

            if (!_pooledItems.ContainsKey(type)) _pooledItems[type] = new();
            if (!_activeItems.ContainsKey(type)) _activeItems[type] = new();
            if (!_inactiveItems.ContainsKey(type)) _inactiveItems[type] = new();

            if (!_lastCreatedPoolObjectIndex.ContainsKey(type)) _lastCreatedPoolObjectIndex[type] = 0;
            else _lastCreatedPoolObjectIndex[type] = (_lastCreatedPoolObjectIndex[type] + 1) % (_prefabPool[type].Count);

            PoolObject newPoolObj = Instantiate(_prefabPool[type][_lastCreatedPoolObjectIndex[type]].gameObject, transform).GetComponent<PoolObject>();

            _pooledItems[type].Add(newPoolObj);

            StashObject(newPoolObj);
        }

        public void StashObject(PoolObject poolObject)
        {
            if (poolObject == null) return;

            foreach (var poolInitializable in poolObject.GetComponentsInChildren<IPoolableInitializable>())
            {
                poolInitializable.OnPoolObjectStashed();
            }

            poolObject.gameObject.SetActive(false);
            poolObject.transform.SetParent(transform);

            _inactiveItems[poolObject.Type].Add(poolObject);
            _activeItems[poolObject.Type].Remove(poolObject);
        }

        public PoolObject InitFreeObject(PoolTypes type, Vector3 position, Quaternion rotation, Transform parent)
        {
            if (!_inactiveItems.ContainsKey(type) || _inactiveItems[type].Count == 0) CreateNewPoolObject(type);

            PoolObject randomStoredObj = _inactiveItems[type].PickRandomItem();

            randomStoredObj.transform.position = position;
            randomStoredObj.transform.rotation = rotation;
            randomStoredObj.transform.parent = parent;

            foreach (var poolInitializable in randomStoredObj.GetComponentsInChildren<IPoolableInitializable>())
            {
                poolInitializable.OnPoolObjectInitialized();
            }

            randomStoredObj.gameObject.SetActive(true);

            _inactiveItems[type].Remove(randomStoredObj);
            _activeItems[type].Add(randomStoredObj);

            return randomStoredObj;
        }
    }
}
