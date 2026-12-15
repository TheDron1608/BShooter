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

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
