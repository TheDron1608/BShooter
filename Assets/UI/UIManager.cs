using Game.Render;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    [DefaultExecutionOrder(ExecutionOrders.UI_MANAGER_INITIALIZATION_ORDER)]
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private RawImage _mainRenderImage;

        private void Awake()
        {
            _mainRenderImage.texture = GlobalRenderManager.Instance.MainRenderTexture;
        }
    }
}
