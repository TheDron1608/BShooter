using System;
using Unity.Mathematics;
using UnityEngine;

namespace Game.WorldGen
{
    internal class WorldChunkConnection : MonoBehaviour
    {
        public WorldChunkConnection ConnectedTo { get; private set; }
        public WorldChunk Chunk { get; private set; }

        public Vector3 GetDirectionAsVector()
        {
            switch (math.round(transform.rotation.eulerAngles.y))
            {
                case 0f:
                    return Vector3.forward;
                case 180f:
                case -180f:
                    return Vector3.back;
                case 90f:
                case -270f:
                    return Vector3.right;
                case -90f:
                case 270f:
                    return Vector3.left;
                default:
                    throw new Exception("not found valid value for y rotation: " + transform.rotation.eulerAngles.y);
            }
        }

        private void Awake()
        {
            Chunk = transform.parent.GetComponent<WorldChunk>() ?? throw new UnityException("WorldChunk component not found at parent gameobject");
        }

        public void ConnectWith(WorldChunkConnection with)
        {
            if (with.ConnectedTo != null || ConnectedTo != null) Debug.LogError("overrided connection that has alread been connected");

            ConnectedTo = with;
            with.ConnectedTo = this;
        }

        public void Disconnect()
        {
            if (ConnectedTo != null)
            {
                ConnectedTo.ConnectedTo = null;
                ConnectedTo = null;
            }
        }
    }
}
