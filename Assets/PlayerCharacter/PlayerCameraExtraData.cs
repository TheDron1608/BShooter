using Game.Pooling;
using Game.Worlds;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Assets.PlayerCharacter
{
    [RequireComponent(typeof(Camera))]
    public class PlayerCameraExtraData : MonoBehaviour, IWorldPoolObj
    {
        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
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
