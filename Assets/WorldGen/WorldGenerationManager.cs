using Game.Pooling;
using Global;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.WorldGen
{
    public class WorldGenerationManager : MonoBehaviour
    {
        private List<WorldChunk> _activeWorldChunks = new();

        public void InitWorld()
        {
            if (TrySpawnChunk(Vector2Int.zero, 0f) == null)
            {
                throw new InvalidOperationException("failed generate start chunk");
            }
        }

        public void InitPlayer()
        {
            PoolableObjectSpawner playerSpawner = _activeWorldChunks.PickRandomItem()?.SpawnPositions.Find(e => e.SpawnType == PoolTypes.PlayerCharacter);
            PoolObject player = playerSpawner?.SpawnObject();

            if (player == null) throw new InvalidOperationException("failed spawn player");
        }

        private WorldChunk TrySpawnChunk(Vector2Int chunkPosition, float yPosition)
        {
            foreach (WorldChunk activeChunk in _activeWorldChunks)
            {
                if (activeChunk.transform.position.ToChunkPosition() == chunkPosition)
                {
                    return null;
                }
            }

            WorldChunk chunk = PoolingManager.Instance.InitFreeObject(PoolTypes.Chunk, chunkPosition.FromChunkPosition(), Quaternion.identity, World.Instance.StaticObjects).GetComponent<WorldChunk>();

            _activeWorldChunks.Add(chunk);

            return chunk;
        }

        private void RemoveChunk(WorldChunk chunk)
        {
            if (chunk == null) return;

            PoolingManager.Instance.StashObject(chunk.GetComponent<PoolObject>());

            _activeWorldChunks.Remove(chunk);
        }

        public void ExtendConnection(WorldChunkConnection connection)
        {
            if (connection == null || connection.ConnectedTo != null) return;

            WorldChunk newChunk = TrySpawnChunk(connection.Chunk.transform.position.ToChunkPosition() + connection.GetDirectionAsChunkPosition(), connection.Chunk.transform.position.y);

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
                Debug.LogWarning("Failed extend connection: " + connection.name + " with " + newChunk.name);
            }
        }

        public void ExtendAllChunkConnections(WorldChunk chunk)
        {
            if (chunk == null) return;

            //removing unconnected to root chunk chunks
            for (int i = 0; i < _activeWorldChunks.Count; i++)
            {
                if (_activeWorldChunks[i] != chunk && !_activeWorldChunks[i].GetIsConnectedTo(chunk))
                {
                    RemoveChunk(_activeWorldChunks[i]);
                    i--;
                }
            }

            //creating new chunks
            Vector3 chunkEulerAngle = chunk.transform.eulerAngles;
            foreach (WorldChunkConnection connection in chunk.Connections)
            {
                ExtendConnection(connection);
            }
        }

        public WorldChunk GetChunkByChunkPosition(Vector2Int chunkPosition)
        {
            foreach (var chunk in _activeWorldChunks)
            {
                if (chunk.transform.position.ToChunkPosition() == chunkPosition)
                {
                    return chunk;
                }
            }
            return null;
        }
    }
}
