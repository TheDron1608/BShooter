using UnityEditor;
using UnityEngine;

namespace Game.WorldGen
{
    public class ObjectSpawnPosition : MonoBehaviour
    {
        [field: SerializeField] public WorldGenerationManager.SpawnTypes SpawnType { get; private set; }
        public GameObject SpawnedObject { get; private set; } = null;

        public GameObject SpawnObject(GameObject spawnObj)
        {
            if (spawnObj == null || SpawnedObject != null) return null;

            SpawnedObject = Instantiate(spawnObj, transform.position, transform.rotation);
            if (transform.parent.TryGetComponent(out WorldChunk chunk))
            {
                chunk.AddSpawnedObject(SpawnedObject);
            }

            return SpawnedObject;
        }

        public GameObject SpawnObject()
        {
            return SpawnObject(WorldGenerationManager.Instance.PickSpawnObjectByType(SpawnType));
        }
    }
}
