using System;
using UnityEngine;


namespace honeyliquid.DataStructures
{
    [Serializable]
    public struct VoxelEmbedding
    {
        public Vector3Int coords;
        public float[] embedding;
    }
}