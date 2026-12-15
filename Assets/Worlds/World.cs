using Game.Render;
using Game.WorldGen;
using UnityEngine;

namespace Game.Worlds
{
    public class World : MonoBehaviour
    {
        [field: SerializeField] public WorldGenerationManager WorldGen { get; private set; }
        [field: SerializeField] public WorldRenderManager WorldRender { get; private set; }
        [field: SerializeField] public Transform StaticObjects { get; private set; }
        [field: SerializeField] public Transform DynamicObjects { get; private set; }
    }
}
