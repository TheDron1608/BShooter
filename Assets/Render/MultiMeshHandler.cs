using System;
using Game.Pooling;
using Game.Worlds;
using UnityEngine;

namespace Game.Render
{
    public class MultiMeshHandler : MonoBehaviour, IWorldPoolObj
    {
        [SerializeField] private MeshRenderer _defaultMeshRenderer;
        [SerializeField] private MeshFilter _defaultMeshFilter;
        [SerializeField] private MeshRenderer _solarisMeshRenderer;
        [SerializeField] private MeshFilter _solarisMeshFilter;

        public void SetSolarisAffected(bool value, Camera viewer = null)
        {
            _defaultMeshRenderer.gameObject.SetActive(!value);
            _solarisMeshRenderer.gameObject.SetActive(value);

            if (value)
            {
                if (viewer == null) throw new ArgumentNullException("viewer arg can not be null if you want to enable solaris effect");
                ProjectFromView(_solarisMeshFilter.mesh, viewer, _solarisMeshFilter.transform);
            }
        }

        public static void ProjectFromView(Mesh mesh, Camera camera, Transform meshTransform)
        {
            Vector3[] vertices = mesh.vertices;
            Vector2[] uvs = new Vector2[vertices.Length];

            for (int i = 0; i < vertices.Length; i++)
            {
                // Local Space -> World Space
                Vector3 worldPosition =
                    meshTransform.TransformPoint(vertices[i]);

                // World Space -> Viewport Space
                Vector3 viewportPosition =
                    camera.WorldToViewportPoint(worldPosition);

                // Записываем координаты проекции в UV
                uvs[i] = new Vector2(
                    viewportPosition.x,
                    viewportPosition.y
                );
            }

            mesh.uv = uvs;
        }

        private void ConvertVertexToViewPort(ref Vector3 vertex, in Camera camera)
        {
            vertex = camera.WorldToScreenPoint(vertex);
        }

        private void Awake()
        {
            _solarisMeshFilter.mesh = Instantiate(_solarisMeshFilter.mesh);
        }

        public void OnPoolObjectInitialized(World world)
        {
            
        }

        public void OnPoolObjectStashed()
        {
            SetSolarisAffected(false);
        }
    }
}
