using Game.PlayerCharacter;
using Game.Pooling;
using Game.Worlds;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [DefaultExecutionOrder(ExecutionOrders.GLOBAL_RENDER_MANAGER_INITIALIZATION_ORDER)]
    public class GlobalRenderManager : MonoBehaviour
    {
        public static GlobalRenderManager Instance;

        [field: SerializeField] public MaterialSet DefaultMaterialSet { get; private set; }
        [field: SerializeField] public List<MaterialSet> MaterialSets { get; private set; } = new();

        private void Awake()
        {
            if (Instance != null) throw new UnityException("GlobalRenderManager instance already exitsts");
            Instance = this;
        }

        public void ProcessCatacombsOfSolatisEffect()
        {
            World unusedWorld = WorldsManager.Instance.GetUnusedWorld();

            unusedWorld.WorldGen.ResetWorld();
            unusedWorld.WorldRender.InitRandomMaterialSet();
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
