
using Global;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Game.WorldGen
{
    [DefaultExecutionOrder(ExecutionOrders.WORLD_GENERATION_EXECUTION_ORDER)]
    public class WorldGenerationManager : MonoBehaviour
    {
        public enum SpawnTypes
        {
            ENEMY,
            LIGHT
        }

        public static WorldGenerationManager Instance;

        [SerializeField] private float _chunkSizeUnits = 9f;
        [SerializeField] private List<WorldChunk> _worldChunkPerfabs = new();
        [SerializeField] private GameObject _playerCharacter;
        [SerializeField] private Dictionary<SpawnTypes, List<GameObject>> _avaibleSpawnObjects = new();

        private List<WorldChunk> _totalWorldChunks = new();
        private List<WorldChunk> _activeWorldChunks = new();
        private List<WorldChunk> _unusedWorldChunks = new();
        private int _lastInitializedChunkIndex = 0;

        private void Awake()
        {
            if (Instance != null) throw new InvalidOperationException("WorldGenerationManager instance is already set");
            Instance = this;

            for (int i = 0; i < _worldChunkPerfabs.Count; i++)
            {
                InitializeNewChunk();
            }

            GenerateStartChunk();
        }

        private WorldChunk InitializeNewChunk()
        {
            WorldChunk newChunk = Instantiate(_worldChunkPerfabs[_lastInitializedChunkIndex], transform);
            newChunk.transform.parent = transform;
            newChunk.gameObject.SetActive(false);
            _totalWorldChunks.Add(newChunk);
            _unusedWorldChunks.Add(newChunk);

            _lastInitializedChunkIndex = (_lastInitializedChunkIndex + 1) % _worldChunkPerfabs.Count;

            return newChunk;
        }

        private bool TrySpawnChunk(WorldChunk chunk, Vector3 position)
        {
            foreach (WorldChunk activeChunk in _activeWorldChunks)
            {
                if (
                    math.abs(activeChunk.transform.position.x - position.x) < 0.00001f &&
                    math.abs(activeChunk.transform.position.z - position.z) < 0.00001f
                    )
                {
                    return false;
                }
            }

            chunk.transform.position = position;
            chunk.transform.parent = World.Instance.StaticObjects;

            foreach (ObjectSpawnPosition spawn in chunk.SpawnPositions)
            {
                spawn.SpawnObject();
            }

            chunk.gameObject.SetActive(true);

            _unusedWorldChunks.Remove(chunk);
            _activeWorldChunks.Add(chunk);

            return true;
        }

        private void GenerateStartChunk(int iterations = 1)
        {
            WorldChunk randomChunk = PickUnusedChunk();

            if (TrySpawnChunk(randomChunk, Vector3.zero))
            {
                for (int i = 0; i < iterations; i++)
                {
                    int oldChunksCount = _activeWorldChunks.Count;
                    for (int j = 0; j < oldChunksCount; j++)
                    {
                        ExtendChunk(_activeWorldChunks[j]);
                    }
                }

                randomChunk.SpawnPositions.Where(e => e.SpawnType == SpawnTypes.ENEMY).PickRandomItem().SpawnObject(_playerCharacter);
            }
            else
            {
                throw new UnityException("failed generate start chunk");
            }
        }

        public void ExtendChunk(WorldChunk chunk)
        {
            Vector3 chunkEulerAngle = chunk.transform.eulerAngles;
            foreach (WorldChunkConnection connection in chunk.Connections)
            {
                if (connection.ConnectedTo != null) continue;

                WorldChunk randomChunk = PickUnusedChunk();
                WorldChunkConnection randomConnection = randomChunk.Connections.PickRandomItem();
                Vector3 targetPosition = chunk.transform.position + connection.GetDirectionAsVector() * _chunkSizeUnits;
                targetPosition.y = connection.transform.position.y - randomConnection.transform.localPosition.y;

                if (TrySpawnChunk(randomChunk, targetPosition))
                {
                    Quaternion newRotation = new();
                    newRotation.eulerAngles = new(0f, 180f - randomConnection.transform.eulerAngles.y + connection.transform.eulerAngles.y, 0f);
                    randomChunk.transform.rotation = newRotation;

                    connection.ConnectWith(randomConnection);
                }
                else
                {
                    Debug.LogWarning("Failed connect chunks: " + chunk.name + " with " + randomChunk.name);
                }
            }
        }

        private WorldChunk PickUnusedChunk()
        {
            WorldChunk randomChunk = _unusedWorldChunks.PickRandomItem();
            if (randomChunk == null)
            {
                Debug.LogWarning("out of unused chunks, initalizing new");
                return InitializeNewChunk();
            }
            return randomChunk;
        }

        public GameObject PickSpawnObjectByType(SpawnTypes type)
        {
            if (_avaibleSpawnObjects.ContainsKey(type))
            {
                return _avaibleSpawnObjects[type].PickRandomItem();
            }
            else
            {
                Debug.LogWarning("not found valid key for type: " + type.ToString());
                return null;
            }
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
