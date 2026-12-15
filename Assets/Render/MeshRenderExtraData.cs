using Game.Pooling;
using Game.Worlds;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [RequireComponent(typeof(MeshRenderer))]
    internal class MeshRenderExtraData : MonoBehaviour, IWorldPoolObj
    {
        private MeshRenderer _meshRenderer;

        [field: SerializeField] private List<WorldRenderManager.MaterialTypes> _materials = new();

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        public void OnPoolObjectInitialized(World world)
        {
            _meshRenderer.renderingLayerMask = world.WorldRender.MainRenderingMask;

            Material[] newMaterials = new Material[_materials.Count];
            for (int i = 0; i < _materials.Count; i++)
            {
                newMaterials[i] = world.WorldRender.CurrentMaterialSet.GetMaterialByType(_materials[i]);
            }

            _meshRenderer.sharedMaterials = newMaterials;
        }

        public void OnPoolObjectStashed()
        {
            
        }

#if UNITY_EDITOR
        public void Editor_UpdateDataFromOriginalModel(MeshRenderer originalModel)
        {
            _materials.Clear();
            foreach (Material originalModelMaterial in originalModel.sharedMaterials)
            {
                switch (originalModelMaterial.name)
                {
                    case "Floor":
                        _materials.Add(WorldRenderManager.MaterialTypes.Floor);
                        break;
                    case "Roof":
                        _materials.Add(WorldRenderManager.MaterialTypes.Roof);
                        break;
                    case "Wall":
                        _materials.Add(WorldRenderManager.MaterialTypes.Wall);
                        break;
                    case "Light":
                        _materials.Add(WorldRenderManager.MaterialTypes.Light);
                        break;
                    default:
                        Debug.LogError("not found valid value for material name: " + originalModelMaterial.name + " from model: " + originalModel.transform.parent.name);
                        return;
                }
            }
        }
#endif
    }
}