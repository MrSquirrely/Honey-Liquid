using System;

namespace honeyliquid.DataStructures
{
    [Serializable]
    public struct VoxelEmbeddingPacked
    {
        public int x;
        public int y;
        public int z;
        public string embedding;
    }
}