using UnityEngine;

namespace Game.PlayerCharacter
{
    public class PlayerCharacterController : MonoBehaviour
    {
        [field: SerializeField] public Camera Camera { get; private set; }
    }
}
