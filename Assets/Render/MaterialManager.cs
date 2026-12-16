using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [DefaultExecutionOrder(ExecutionOrders.MATERIAL_MANAGER_INITIALIZATION_ORDER)]
    public class MaterialManager : MonoBehaviour
    {
        public static MaterialManager Instance;

        [SerializeField] private Material _catacombsOfSolarisEffectMaterial;
        [SerializeField] private List<Material> _originalMeshMaterials = new();

        private Dictionary<Material, Material> _origianlAndRuntimeMeshMaterials = new();

        private int _baseMapPropId;

        public Material GetRuntimeMaterialFromOrigianl(Material origianl)
        {
            return _origianlAndRuntimeMeshMaterials[origianl];
        }

        public void SetSolarisMaterialRenderTexture(RenderTexture texture)
        {
            _catacombsOfSolarisEffectMaterial.SetTexture(_baseMapPropId, texture);
        }

        private void Awake()
        {
            if (Instance != null) throw new UnityException("MaterialManager instance already exists");
            Instance = this;

            _baseMapPropId = Shader.PropertyToID("_BaseMap");

            foreach (Material meshMat in _originalMeshMaterials)
            {
                _origianlAndRuntimeMeshMaterials[meshMat] = new(meshMat);
            }
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
