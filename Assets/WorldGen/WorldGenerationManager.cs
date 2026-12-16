using Game.Pooling;
using Game.Worlds;
using Game.PlayerCharacter;
using Global;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.WorldGen
{
    [DefaultExecutionOrder(ExecutionOrders.WORLD_GENERATION_MANAGER_INITIALIZATION_ORDER)]
    public class WorldGenerationManager : MonoBehaviour
    {
        [SerializeField] private World _world;

        public List<WorldChunk> ActiveWorldChunks { get; private set; } = new();

        public void InitWorld()
        {
            WorldChunk startChunk = TrySpawnChunk(Vector2Int.zero, 0f);
            if (startChunk != null)
            {
                /*foreach (var startChunkConnection in startChunk.Connections)
                {
                    ExtendConnection(startChunkConnection);
                }*/
            }
            else
            {
                throw new InvalidOperationException("failed generate start chunk");
            }
        }

        public void ResetWorld()
        {
            while (ActiveWorldChunks.Count > 0)
            {
                RemoveChunk(ActiveWorldChunks[0]);
            }
        }

        public PlayerCharacterController InitPlayer()
        {
            PoolableObjectSpawner playerSpawner = ActiveWorldChunks.PickRandomItem()?.SpawnPositions.Find(e => e.SpawnType == PoolTypes.PlayerCharacter);
            PlayerCharacterController player = playerSpawner?.SpawnObject()?.GetComponent<PlayerCharacterController>();

            if (player == null) throw new InvalidOperationException("failed spawn player");
            return player;
        }

        public PlayerCharacterController InitExistingPlayer(PlayerCharacterController player)
        {
            if (player == null) throw new ArgumentNullException("player arg is null");

            WorldChunk randomChunk = ActiveWorldChunks.PickRandomItem();
            if (randomChunk == null) throw new InvalidOperationException("not found any chunks at world: " + _world.name);

            PoolableObjectSpawner playerSpawner = ActiveWorldChunks.PickRandomItem()?.SpawnPositions.Find(e => e.SpawnType == PoolTypes.PlayerCharacter);
            if (playerSpawner == null) throw new InvalidOperationException("not found any valid player spawners at chunk: " + randomChunk.name);

            PlayerCharacterController newWorldplayer = playerSpawner.SpawnExistingObject(player.GetComponent<PoolObject>(), true, false)?.GetComponent<PlayerCharacterController>();
            if (newWorldplayer == null) throw new InvalidOperationException("failed spawn player");
            return newWorldplayer;
        }

        private WorldChunk TrySpawnChunk(Vector2Int chunkPosition, float yPosition)
        {
            foreach (WorldChunk activeChunk in ActiveWorldChunks)
            {
                if (activeChunk.transform.position.ToChunkPosition() == chunkPosition)
                {
                    return null;
                }
            }

            WorldChunk chunk = PoolingManager.Instance.InitFreeObject(_world, PoolTypes.Chunk, chunkPosition.FromChunkPosition(), Quaternion.identity, _world.StaticObjects).GetComponent<WorldChunk>();

            ActiveWorldChunks.Add(chunk);

            return chunk;
        }

        public WorldChunk TryCreateAndConnectChunkAt(Vector2Int chunkPosition)
        {
            foreach (var activeChunk in ActiveWorldChunks)
            {
                Vector2Int activeChunkPosition = activeChunk.transform.position.ToChunkPosition();
                foreach (var activeChunkConnection in activeChunk.Connections)
                {
                    if (activeChunkConnection.ConnectedTo == null && activeChunkPosition + activeChunkConnection.GetDirectionAsChunkPosition() == chunkPosition)
                    {
                        //found valid connection
                        return ExtendConnection(activeChunkConnection);
                    }
                }
            }
            return null;
        }

        public void RemoveChunk(WorldChunk chunk)
        {
            if (chunk == null) return;

            if (ActiveWorldChunks.Remove(chunk))
            {
                PoolingManager.Instance.StashObject(chunk.GetComponent<PoolObject>());
            }
            else
            {
                Debug.LogError("tried to remove chunk wich is not owned by world manager's world: " + _world.name);
            }
        }

        public WorldChunk ExtendConnection(WorldChunkConnection connection)
        {
            if (connection == null || connection.ConnectedTo != null) return null;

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

                return newChunk;
            }
            else
            {
                Debug.LogWarning("Failed extend connection: " + connection.name);
                return null;
            }
        }

        public void ExtendAllChunkConnections(WorldChunk chunk)
        {
            if (chunk == null) return;

            //removing unconnected to root chunk chunks
            for (int i = 0; i < ActiveWorldChunks.Count; i++)
            {
                if (ActiveWorldChunks[i] != chunk && !ActiveWorldChunks[i].GetIsConnectedTo(chunk))
                {
                    RemoveChunk(ActiveWorldChunks[i]);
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
            foreach (var chunk in ActiveWorldChunks)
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
