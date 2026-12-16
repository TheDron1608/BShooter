using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [CreateAssetMenu(fileName = "MaterialSet", menuName = "Rendering/Custom/MaterialSet")]
    public class MaterialSet : ScriptableObject
    {
        [field: SerializeField] public Dictionary<WorldRenderManager.MaterialTypes, Material> Materials { get; private set; } = new();
        [field: SerializeField] public Material DefaultMaterial;

        public Material GetMaterialByType(WorldRenderManager.MaterialTypes type)
        {
            return MaterialManager.Instance.GetRuntimeMaterialFromOrigianl(Materials.GetValueOrDefault(type, DefaultMaterial));
        }
    }
}
