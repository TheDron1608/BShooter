using Global;
using UnityEngine;

namespace Game.PlayerCharacter
{
    public class WorldGenAroundPlayer : MonoBehaviour
    {
        private Vector2Int _currentChunkPosition = new(99999,99999);

        private void FixedUpdate()
        {
            Vector2Int newChunkPosition = transform.position.ToChunkPosition();

            if (_currentChunkPosition != newChunkPosition)
            {
                World.Instance.WorldGen.ExtendAllChunkConnections(World.Instance.WorldGen.GetChunkByChunkPosition(newChunkPosition));
                _currentChunkPosition = newChunkPosition;
            }
        }
    }
}
