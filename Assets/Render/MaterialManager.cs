using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [DefaultExecutionOrder(ExecutionOrders.MATERIAL_MANAGER_INITIALIZATION_ORDER)]
    public class MaterialManager : MonoBehaviour
    {
        const string MAIN_TEXTURE_PROP_NAME = "_MainTex";

        public static MaterialManager Instance;

        [SerializeField] private List<Material> _originalMeshMaterials = new();

        private Dictionary<Material, Material> _origianlAndRuntimeMeshMaterials = new();
        private List<Texture> _meshMaterialDefaultTextures = new();

        private int _mainTexturePropId;

        public Material GetRuntimeMaterialFromOrigianl(Material origianl)
        {
            return _origianlAndRuntimeMeshMaterials[origianl];
        }

        private void Awake()
        {
            if (Instance != null) throw new UnityException("MaterialManager instance already exists");
            Instance = this;

            _mainTexturePropId = Shader.PropertyToID(MAIN_TEXTURE_PROP_NAME);

            foreach (Material meshMat in _originalMeshMaterials)
            {
                _origianlAndRuntimeMeshMaterials[meshMat] = new(meshMat);
                _meshMaterialDefaultTextures.Add(meshMat.GetTexture(_mainTexturePropId));
            }
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
