using Game.PlayerCharacter;
using Game.Worlds;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [DefaultExecutionOrder(ExecutionOrders.GLOBAL_RENDER_MANAGER_INITIALIZATION_ORDER)]
    public class GlobalRenderManager : MonoBehaviour
    {
        const int MAIN_RENDER_DEPTH = 16;

        public static GlobalRenderManager Instance;

        [field: SerializeField] public MaterialSet DefaultMaterialSet { get; private set; }
        [field: SerializeField] public List<MaterialSet> MaterialSets { get; private set; } = new();

        public RenderTexture MainRenderTexture { get; private set; }

        private Camera _mainCamera = null;

        public Camera MainCamera
        {
            get => _mainCamera;
            set
            {
                _mainCamera = value;
                _mainCamera.targetTexture = MainRenderTexture;
            }
        }

        private void Awake()
        {
            if (Instance != null) throw new UnityException("GlobalRenderManager instance already exitsts");
            Instance = this;

            MainRenderTexture = new(Screen.width, Screen.height, MAIN_RENDER_DEPTH);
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
