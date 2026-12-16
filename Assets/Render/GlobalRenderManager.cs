using Game.PlayerCharacter;
using Game.Pooling;
using Game.Worlds;
using UnityEngine;

namespace Game.Render
{
    [DefaultExecutionOrder(ExecutionOrders.GLOBAL_RENDER_MANAGER_INITIALIZATION_ORDER)]
    public class GlobalRenderManager : MonoBehaviour
    {
        public static GlobalRenderManager Instance;

        private void Awake()
        {
            if (Instance != null) throw new UnityException("GlobalRenderManager instance already exitsts");
            Instance = this;
        }

        public void ProcessCatacombsOfSolatisEffect()
        {
            World unusedWorld = WorldsManager.Instance.GetUnusedWorld();

            unusedWorld.WorldGen.ResetWorld();
            unusedWorld.WorldGen.InitWorld();
            unusedWorld.WorldGen.InitExistingPlayer(PlayersManager.Instance.MainPlayerCharacter);

            WorldsManager.Instance.SetMainWorld(unusedWorld);
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
