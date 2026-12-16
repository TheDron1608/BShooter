using Game.Worlds;
using Global;
using UnityEngine;

namespace Game.Render
{
    [DefaultExecutionOrder(ExecutionOrders.WORLD_RENDER_MANAGER_INITIALIZATION_ORDER)]
    public class WorldRenderManager : MonoBehaviour
    {
        const string MAIN_RENDER_LAYER_NAME = "MainWorldRenderLayer";

        public enum MaterialTypes
        {
            Wall,
            Roof,
            Floor,
            Light
        }

        [SerializeField] private World _world;

        public uint MainRenderingMask { get; private set; }
        public MaterialSet _currentMaterialSet { get; private set; } = null;

        public MaterialSet GetMaterialSet()
        {
            return _currentMaterialSet ?? GlobalRenderManager.Instance.DefaultMaterialSet;
        }
        public void InitRandomMaterialSet()
        {
            _currentMaterialSet = GlobalRenderManager.Instance.MaterialSets.PickRandomItem();
        }

        public void SolarisAffectAllObjets(bool value, Camera viewer = null)
        {
            foreach (var chunk in _world.WorldGen.ActiveWorldChunks)
            {
                chunk.SetSolarisAffected(value, viewer);
            }
        }

        private void Awake()
        {
            MainRenderingMask = RenderingLayerMask.GetMask(MAIN_RENDER_LAYER_NAME + _world.Index);
        }

    }
}
