using Game.Worlds;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [DefaultExecutionOrder(ExecutionOrders.WORLD_RENDER_MANAGER_INITIALIZATION_ORDER)]
    public class WorldRenderManager : MonoBehaviour
    {
        const string MAIN_RENDER_LAYER_NAME = "MainWorldRenderLayer";

        [SerializeField] private World _world;

        public uint MainRenderingMask { get; private set; }

        public enum MaterialTypes
        {
            Wall,
            Roof,
            Floor,
            Light
        }

        private void Awake()
        {
            MainRenderingMask = RenderingLayerMask.GetMask(MAIN_RENDER_LAYER_NAME + _world.Index);
        }

        [field: SerializeField] internal MaterialSet CurrentMaterialSet { get; set; }
        [field: SerializeField] internal List<MaterialSet> MaterialSets { get; private set; }
    }
}
