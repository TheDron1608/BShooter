using UnityEngine;

namespace Game.WorldGen
{
    public class ObjectSpawnPosition : MonoBehaviour
    {
        public GameObject SpawnObject(GameObject spawnObject)
        {
            return Instantiate(spawnObject, transform.position, transform.rotation, World.Instance.MovableObjects);
        }
    }
}
