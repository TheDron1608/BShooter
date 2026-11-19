using Game.Render;
using Game.WorldGen;
using UnityEngine;

namespace Game
{
    [DefaultExecutionOrder(ExecutionOrders.PREGENERATE_EXECUTION_ORDER)]
    public class World : MonoBehaviour
    {
        public static World Instance = null;

        [field: SerializeField] public WorldGenerationManager WorldGen { get; private set; }
        [field: SerializeField] public WorldRenderManager WorldRender { get; private set; }
        [field: SerializeField] public Transform StaticObjects { get; private set; }
        [field: SerializeField] public Transform MovableObjects { get; private set; }

        private void Awake()
        {
            if (Instance != null) throw new UnityException("World instance already exitst, but trying to create another one");
            Instance = this;
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
