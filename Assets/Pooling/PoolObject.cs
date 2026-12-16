using Game.WorldGen;
using Game.Worlds;
using Global;
using UnityEngine;
using UnityEngine.LightTransport;

namespace Game.Pooling
{
    public class PoolObject : MonoBehaviour
    {
        public PoolTypes Type;
        public bool IsMovableObject = false;

        public void RemoveFromWorld()
        {
            foreach (var poolInitializable in GetComponentsInChildren<IWorldPoolObj>())
            {
                poolInitializable.OnPoolObjectStashed();
            }
        }

        public void SetWorld(World world)
        {
            transform.SetTagForAllChildren(world.Layer);

            foreach (var poolInitializable in GetComponentsInChildren<IWorldPoolObj>())
            {
                poolInitializable.OnPoolObjectInitialized(world);
            }
        }
    }
}
