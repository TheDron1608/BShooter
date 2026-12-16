using Game.PlayerCharacter;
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
            startWorld.WorldRender.InitRandomMaterialSet();
            startWorld.WorldGen.InitWorld();

            WorldsManager.Instance.SetMainWorld(startWorld);
            PlayersManager.Instance.InitMainPlayer(startWorld);
        }
    }
}
