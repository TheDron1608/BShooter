using Game.Pooling;
using Game.Worlds;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.PlayerCharacter
{
    [RequireComponent(typeof(Camera))]
    public class PlayerCameraExtraData : MonoBehaviour, IWorldPoolObj
    {
        public enum RenderConfigModes
        {
            Default = 0,
            Solaris = 1
        }

        private Camera _camera;
        private UniversalAdditionalCameraData _urpCameraData;
        private RenderConfigModes _currentConfigMode = RenderConfigModes.Default;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _urpCameraData = _camera.GetUniversalAdditionalCameraData();
        }

        public RenderConfigModes CurrentRenderMode
        {
            get => _currentConfigMode;
            set
            {
                _currentConfigMode = value;
                _urpCameraData.SetRenderer((int)value);
            }
        }

        public void OnPoolObjectInitialized(World world)
        {
            _camera.cullingMask = 1 << world.Layer;
        }

        public void OnPoolObjectStashed()
        {

        }
    }
}
