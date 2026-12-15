using Game.WorldGen;
using Global;
using System.Collections.Generic;
using UnityEngine;

namespace Game.PlayerCharacter
{
    public class WorldGenAroundPlayer : MonoBehaviour
    {
        const float MIN_DISTANCE_TO_FORGET_CHUNK = 2.5f;

        private void FixedUpdate()
        {
            WorldChunk playerChunk =
                World.Instance.WorldGen.GetChunkByChunkPosition(transform.position.ToChunkPosition()) ??
                World.Instance.WorldGen.TryCreateAndConnectChunkAt(transform.position.ToChunkPosition());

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
                        WorldChunk newChunk = World.Instance.WorldGen.ExtendConnection(currentChunkConnection);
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

            for (int i = 0; i < World.Instance.WorldGen.ActiveWorldChunks.Count; i++)
            {
                if (!keepChunks.Contains(World.Instance.WorldGen.ActiveWorldChunks[i]))
                {
                    World.Instance.WorldGen.RemoveChunk(World.Instance.WorldGen.ActiveWorldChunks[i]);
                    i--;
                }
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
