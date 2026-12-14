using Game.Pooling;
using Global;
using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Game.WorldGen
{
    public class WorldGenerationManager : MonoBehaviour
    {
        [SerializeField] private float _chunkSizeUnits = 9f;
        private List<WorldChunk> _activeWorldChunks = new();
        public WorldChunk CurrentRootChunk { get; private set; }

        public void InitWorld(int iterations = 1)
        {
            CurrentRootChunk = TrySpawnChunk(Vector3.zero);
            if (CurrentRootChunk != null)
            {
                for (int i = 0; i < iterations; i++)
                {
                    int oldChunksCount = _activeWorldChunks.Count;
                    for (int j = 0; j < oldChunksCount; j++)
                    {
                        ExtendChunk(_activeWorldChunks[j]);
                    }
                }
            }
            else
            {
                throw new InvalidOperationException("failed generate start chunk");
            }
        }

        public void InitPlayer()
        {
            PoolableObjectSpawner playerSpawner = CurrentRootChunk?.SpawnPositions.Find(e => e.SpawnType == PoolTypes.PlayerCharacter);
            PoolObject player = playerSpawner?.SpawnObject();

            if (player == null) throw new InvalidOperationException("failed spawn player");
        }

        private WorldChunk TrySpawnChunk(Vector3 position)
        {
            foreach (WorldChunk activeChunk in _activeWorldChunks)
            {
                if (
                    math.abs(activeChunk.transform.position.x - position.x) < 0.00001f &&
                    math.abs(activeChunk.transform.position.z - position.z) < 0.00001f
                    )
                {
                    return null;
                }
            }

            WorldChunk chunk = PoolingManager.Instance.InitFreeObject(PoolTypes.Chunk, position, Quaternion.identity, World.Instance.StaticObjects).GetComponent<WorldChunk>();

            _activeWorldChunks.Add(chunk);

            return chunk;
        }

        public void ExtendChunk(WorldChunk chunk)
        {
            CurrentRootChunk = chunk;

            Vector3 chunkEulerAngle = chunk.transform.eulerAngles;
            foreach (WorldChunkConnection connection in chunk.Connections)
            {
                if (connection.ConnectedTo != null) continue;

                WorldChunk newChunk = TrySpawnChunk(chunk.transform.position + connection.GetDirectionAsVector() * _chunkSizeUnits);

                if (newChunk != null)
                {
                    WorldChunkConnection randomConnection = newChunk.Connections.PickRandomItem();

                    Vector3 newPosition = newChunk.transform.position;
                    newPosition.y = connection.transform.position.y - randomConnection.transform.localPosition.y;
                    newChunk.transform.position = newPosition;

                    Quaternion newRotation = new();
                    newRotation.eulerAngles = new(0f, 180f - randomConnection.transform.eulerAngles.y + connection.transform.eulerAngles.y, 0f);
                    newChunk.transform.rotation = newRotation;

                    connection.ConnectWith(randomConnection);
                }
                else
                {
                    Debug.LogWarning("Failed connect chunks: " + chunk.name + " with " + newChunk.name);
                }
            }
        }
    }
}
