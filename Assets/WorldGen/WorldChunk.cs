using Game.Pooling;
using Game.Render;
using Game.Worlds;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.WorldGen
{
    public class WorldChunk : MonoBehaviour, IWorldPoolObj
    {
        [field: SerializeField] public List<WorldChunkConnection> Connections { get; private set; } = new();
        [field: SerializeField] public List<PoolableObjectSpawner> SpawnPositions { get; private set; } = new();

        [SerializeField] private MultiMeshHandler _visual;

        public List<WorldChunkConnection> GetFreeConnections()
        {
            List<WorldChunkConnection> result = new();
            foreach (var connection in Connections)
            {
                if (connection.ConnectedTo == null) result.Add(connection);
            }
            return result;
        }

        public bool GetIsConnectedTo(WorldChunk otherChunk)
        {
            if (otherChunk == null) return false;

            foreach (var connection in Connections)
            {
                if (connection.ConnectedTo?.Chunk == otherChunk) return true;
            }
            return false;
        }

        public List<PoolableObjectSpawner> PickSpawnersByType(PoolTypes poolType)
        {
            List<PoolableObjectSpawner> result = new();
            foreach (var spawner in SpawnPositions)
            {
                if (spawner.SpawnType == poolType)
                {
                    result.Add(spawner);
                }
            }
            return result;
        }

        public void OnPoolObjectInitialized(World world)
        {
            
        }

        public void OnPoolObjectStashed()
        {
            foreach (var connection in Connections)
            {
                connection.Disconnect();
            }
        }

        public void SetSolarisAffected(bool value, Camera viewer = null)
        {
            _visual.SetSolarisAffected(value, viewer);
            foreach (var spawner in SpawnPositions)
            {
                if (spawner.SpawnedStaticObject != null)
                {
                    foreach (var multiMeshHandler in spawner.SpawnedStaticObject.GetComponentsInChildren<MultiMeshHandler>())
                    {
                        multiMeshHandler.SetSolarisAffected(value, viewer);
                    }
                }
            }
        }


#if UNITY_EDITOR
        const string VISUAL_GO_NAME = "Visual";
        const string LOW_POLY_VISUAL_GO_NAME = "SolarisVisual";
        const string WALL_COLLISION_GO_NAME = "WallCollider";
        const string FLOOR_COLLISION_GO_NAME = "FloorCollider";

        [Header("Editor only")]
        [SerializeField] private GameObject _autoConvertModel;
        [SerializeField] private MeshFilter _visualMesh;
        [SerializeField] private MeshFilter _solarisVisualMesh;
        [SerializeField] private MeshCollider _floorCollider;
        [SerializeField] private MeshCollider _wallCollider;
        private void OnValidate()
        {
            if (_autoConvertModel != null)
            {
                _visualMesh.sharedMesh = _autoConvertModel.transform.Find(VISUAL_GO_NAME).GetComponent<MeshFilter>().sharedMesh;
                _solarisVisualMesh.sharedMesh = _autoConvertModel.transform.Find(LOW_POLY_VISUAL_GO_NAME).GetComponent<MeshFilter>().sharedMesh;
                _floorCollider.sharedMesh = _autoConvertModel.transform.Find(FLOOR_COLLISION_GO_NAME).GetComponent<MeshFilter>().sharedMesh;
                _wallCollider.sharedMesh = _autoConvertModel.transform.Find(WALL_COLLISION_GO_NAME).GetComponent<MeshFilter>().sharedMesh;

                _visualMesh.GetComponent<MeshRenderExtraData>().Editor_UpdateDataFromOriginalModel(_autoConvertModel.transform.Find(VISUAL_GO_NAME).GetComponent<MeshRenderer>());
                EditorUtility.SetDirty(gameObject);
                EditorUtility.SetDirty(_visualMesh.gameObject);
                EditorUtility.SetDirty(_solarisVisualMesh.gameObject);

                Debug.Log("updated auto mesh for: " + gameObject.name);
            }
        }
#endif
    }
}