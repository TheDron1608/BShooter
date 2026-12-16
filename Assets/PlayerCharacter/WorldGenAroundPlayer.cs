using Game.Pooling;
using Game.WorldGen;
using Game.Worlds;
using Global;
using System.Collections.Generic;
using UnityEngine;

namespace Game.PlayerCharacter
{
    public class WorldGenAroundPlayer : MonoBehaviour, IWorldPoolObj
    {
        const float MIN_DISTANCE_TO_FORGET_CHUNK = 2.5f;


        private WorldGenerationManager _worldGen;

        public void OnPoolObjectInitialized(World world)
        {
            _worldGen = world.WorldGen;
        }

        public void OnPoolObjectStashed()
        {
            _worldGen = null;
        }

        private void FixedUpdate()
        {
            WorldChunk playerChunk =
                _worldGen.GetChunkByChunkPosition(transform.position.ToChunkPosition()) ??
                _worldGen.TryCreateAndConnectChunkAt(transform.position.ToChunkPosition());

            if (playerChunk == null)
            {
                Debug.LogWarning("player is outside all chunks, failed create and connect new chunk on player position");
                return;
            }

            List<WorldChunk> keepChunks = new() { playerChunk };
            foreach (var currentChunkConnection in playerChunk.Connections)
            {
                if (RememberConnectionCondition(currentChunkConnection, playerChunk))
                {
                    if (currentChunkConnection.ConnectedTo != null)
                    {
                        keepChunks.Add(currentChunkConnection.ConnectedTo.Chunk);
                    }
                    else
                    {
                        WorldChunk newChunk = _worldGen.ExtendConnection(currentChunkConnection);
                        if (newChunk != null)
                        {
                            keepChunks.Add(newChunk);
                        }
                        else
                        {
                            Debug.LogWarning("failed extend connection");
                        }
                    }
                }
            }
            
            for (int i = 0; i < _worldGen.ActiveWorldChunks.Count; i++)
            {
                if (!keepChunks.Contains(_worldGen.ActiveWorldChunks[i]))
                {
                    _worldGen.RemoveChunk(_worldGen.ActiveWorldChunks[i]);
                    i--;
                }
                Debug.Log(_worldGen);
            }
        }

        private bool RememberConnectionCondition(WorldChunkConnection connection, WorldChunk playerChunk)
        {
            return
                (connection.Chunk == playerChunk || connection.ConnectedTo?.Chunk == playerChunk) &&
                (connection.GetIsVisibleOnCamera() || Vector3.Distance(connection.transform.position, transform.position) < MIN_DISTANCE_TO_FORGET_CHUNK);
        }
    }
}
