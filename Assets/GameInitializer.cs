using Game.Worlds;
using UnityEngine;

namespace Game
{
    [DefaultExecutionOrder(ExecutionOrders.GAMEPLAY_INITIALIZATION_ORDER)]
    public class GameInitializer : MonoBehaviour
    {
        private void Awake()
        {
            World startWorld = WorldsManager.Instance.InitWorld();
            WorldsManager.Instance.SetMainWorld(startWorld);

            startWorld.WorldGen.InitWorld();
            startWorld.WorldGen.InitPlayer();
        }
    }
}
