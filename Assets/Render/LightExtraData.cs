using Game.Pooling;
using Game.Worlds;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Render
{
    [RequireComponent(typeof(UniversalAdditionalLightData))]
    public class LightExtraData : MonoBehaviour, IWorldPoolObj
    {
        private UniversalAdditionalLightData _lightData;

        private void Awake()
        {
            _lightData = GetComponent<UniversalAdditionalLightData>();
        }

        public void OnPoolObjectInitialized(World world)
        {
            _lightData.renderingLayers = unchecked((int)world.WorldRender.MainRenderingMask);
        }

        public void OnPoolObjectStashed()
        {
            
        }
    }
}
