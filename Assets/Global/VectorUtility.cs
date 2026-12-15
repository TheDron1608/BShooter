using Game.WorldGen;
using Unity.Mathematics;
using UnityEngine;

namespace Global
{
    public static class VectorUtility
    {
        const float CHUNK_SIZE_UNITS = 9f;

        public static Vector2Int ToChunkPosition(this Vector3 vector)
        {
            return new((int)math.round(vector.x / CHUNK_SIZE_UNITS), (int)math.round(vector.z / CHUNK_SIZE_UNITS));
        }

        public static Vector3 FromChunkPosition(this Vector2Int vector, float y = 0f)
        {
            return new(vector.x * CHUNK_SIZE_UNITS, y, vector.y * CHUNK_SIZE_UNITS);
        }
    }
}
