using Global;
using Unity.Mathematics;
using UnityEngine;

namespace Game.PlayerCharacter
{
    public class WorldGenAroundPlayer : MonoBehaviour
    {
        private Vector2Int _currentChunkPosition;

        private void Awake()
        {
            _currentChunkPosition = transform.position.ToChunkPosition();
        }

        private void FixedUpdate()
        {
            Vector2Int newChunkPosition = transform.position.ToChunkPosition();

            if (_currentChunkPosition != newChunkPosition)
            {
                World.Instance.WorldGen.ExtendChunk(World.Instance.WorldGen.GetChunkByChunkPosition(newChunkPosition));
                _currentChunkPosition = newChunkPosition;
            }
        }
    }
}
