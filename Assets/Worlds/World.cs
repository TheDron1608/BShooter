using Game.Render;
using Game.WorldGen;
using UnityEngine;

namespace Game.Worlds
{
    [DefaultExecutionOrder(ExecutionOrders.WORLD_INITIALIZATION_ORDER)]
    public class World : MonoBehaviour
    {
        const string WORLD_LAYER_NAME = "World";

        public int Layer { get; private set; }

        [field: SerializeField] public WorldGenerationManager WorldGen { get; private set; }
        [field: SerializeField] public WorldRenderManager WorldRender { get; private set; }
        [field: SerializeField] public Transform StaticObjects { get; private set; }
        [field: SerializeField] public Transform DynamicObjects { get; private set; }

        public int Index { get; private set; }

        private void Awake()
        {
            Index = WorldsManager.Instance.PickUniqueWorldIndex();
            
            gameObject.name += Index;

            Layer = LayerMask.NameToLayer(WORLD_LAYER_NAME + Index);
        }
    }
}
