using System;
using System.Runtime.InteropServices;

namespace com.mrsquirrely.honeyliquid.Solver
{
    public static class HoneyLiquidBridge
    {
        // The native plugin only ships as a 64-bit Windows Direct3D 11 binary
        private const string PluginName = "ZibraFluidNative_x64";

        [DllImport(PluginName)]
        public static extern Int32 CreateFluidInstance();

        [DllImport(PluginName)]
        public static extern void RegisterParticlesBuffers(Int32 InstanceID, IntPtr ParticlesInitValues, IntPtr PositionMass,
            IntPtr Affine0, IntPtr Affine1, IntPtr DrawableGrid,
            IntPtr PositionRadius);

        [DllImport(PluginName)]
        public static extern void RegisterRenderResources(Int32 InstanceID, IntPtr Color0, IntPtr Color1);

        [DllImport(PluginName)]
        public static extern IntPtr SetCameraParameters(Int32 InstanceID, IntPtr CameraRenderParams);

        [DllImport(PluginName)]
        public static extern IntPtr SetRenderParameters(Int32 InstanceID, IntPtr RenderParams);

        [DllImport(PluginName)]
        public static extern void SetCollidersCount(Int32 InstanceID, int count);

        [DllImport(PluginName)]
        public static extern IntPtr GetRenderEventFunc();

        [DllImport(PluginName)]
        public static extern void RegisterCollidersBuffers(Int32 InstanceID, IntPtr ForceTorque, IntPtr ObjPositions);

        [DllImport(PluginName)]
        public static extern void RegisterSolverBuffers(Int32 InstanceID, IntPtr FluidParameters, IntPtr PositionMassCopy,
            IntPtr ParticleDensity, IntPtr GridData, IntPtr IndexGrid, IntPtr GridBlur0, IntPtr GridBlur1,
            IntPtr GridNormal, IntPtr GridSDF, IntPtr GridNodePositions, IntPtr NodeParticlePairs, IntPtr GridID);

        [DllImport(PluginName)]
        public static extern void SetFluidParameters(Int32 InstanceID, IntPtr FluidParameters);

        [DllImport(PluginName)]
        public static extern void RegisterVoxelCollider(Int32 InstanceID, IntPtr VoxelIDGrid1, IntPtr VoxelIDGrid2, IntPtr VoxelPositions,
            IntPtr VoxelEmbeddings, int VoxelNum, int colliderNumber);

        [DllImport(PluginName)]
        public static extern void RegisterAnalyticCollider(Int32 InstanceID, int ColliderIndex);

        [DllImport(PluginName)]
        public static extern void UpdateForceInteractionBuffers(Int32 InstanceID, IntPtr ObjPos, int ColliderNum);

        [DllImport(PluginName)]
        public static extern void ReleaseResources(int InstanceID);

        [DllImport(PluginName)]
        public static extern IntPtr RunSDFShaderWithDataPtr();

        [DllImport(PluginName)]
        public static extern IntPtr GetCameraUpdateFunction();

        [DllImport(PluginName)]
        public static extern bool IsPaidVersion();

        [DllImport(PluginName)]
        public static extern IntPtr GetVersion();

        public static readonly string version = Marshal.PtrToStringAnsi(GetVersion());

        public static int EventAndInstanceID(int eventID, int InstanceID)
        {
            return eventID | (InstanceID << 8);
        }
    }
}