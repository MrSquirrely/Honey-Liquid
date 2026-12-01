using System;
using UnityEngine;


namespace com.mrsquirrely.honeyliquid.DataStructures
{
    [Serializable]
    public struct VoxelEmbedding
    {
        public Vector3Int coords;
        public float[] embedding;
    }
}