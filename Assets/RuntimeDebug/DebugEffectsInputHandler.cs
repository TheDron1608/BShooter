using Game.Render;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.RuntimeDebug
{
    public class DebugEffectsInputHandler : MonoBehaviour
    {
        private void Update()
        {
            if (Keyboard.current.f1Key.wasPressedThisFrame)
            {
                Debug.Log("run catacombs of solaris effect");
                GlobalRenderManager.Instance.ProcessCatacombsOfSolatisEffect();
            }
        }
    }
}
