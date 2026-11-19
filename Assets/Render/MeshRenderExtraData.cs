using System.Collections.Generic;
using UnityEngine;

namespace Game.Render
{
    [RequireComponent(typeof(MeshRenderer))]
    internal class MeshRenderExtraData : MonoBehaviour
    {
        private MeshRenderer _meshRenderer;

        [field: SerializeField] private List<WorldRenderManager.MaterialTypes> _materials = new();

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        private void OnEnable()
        {
            UpdateMaterialSet();
        }

        private void UpdateMaterialSet()
        {
            Debug.Log(_materials.Count);
            Material[] newMaterials = new Material[_materials.Count];
            for (int i = 0; i < _materials.Count; i++)
            {
                newMaterials[i] = World.Instance.WorldRender.CurrentMaterialSet.GetMaterialByType(_materials[i]);
            }

            _meshRenderer.sharedMaterials = newMaterials;
        }
    }
}