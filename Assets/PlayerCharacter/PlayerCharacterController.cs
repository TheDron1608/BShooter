using UnityEngine;

namespace Game.PlayerCharacter
{
    public class PlayerCharacterController : MonoBehaviour
    {
        [field: SerializeField] public Camera Camera { get; private set; }
        [field: SerializeField] public PlayerCameraExtraData CameraExtraData { get; private set; }
    }
}
