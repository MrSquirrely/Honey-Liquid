#if UNITY_PIPELINE_URP

using System;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

using com.mrsquirrely.honeyliquid.Solver;

namespace com.mrsquirrely.honeyliquid {
    /// <summary>
    /// URP renderer feature that draws every active <see cref="HoneyLiquid"/>.
    /// Add it to the Universal Renderer asset used by the project.
    /// </summary>
    public class LiquidURPRenderComponent : ScriptableRendererFeature {
        [Serializable]
        public class LiquidURPRenderSettings {
            public bool IsEnabled = true;
        }

        // Must be called exactly "settings" so Unity shows this as render feature settings in editor
        public LiquidURPRenderSettings settings = new();

        public class LiquidURPRenderPass : ScriptableRenderPass {
            private const string PassName = "HoneyLiquid.Render";

            private static readonly int CameraDepthTexture = Shader.PropertyToID("_CameraDepthTexture");

            private class PassData {
                public Camera Camera;
                public TextureHandle Color;
                public TextureHandle Depth;
                public TextureHandle CameraDepthTexture;
            }

            public LiquidURPRenderPass() {
                renderPassEvent = RenderPassEvent.AfterRenderingTransparents;
                // The liquid refracts a copy of the camera color, so the camera cannot render straight to the back buffer
                requiresIntermediateTexture = true;
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
                UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
                UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();

                if (resourceData.isActiveTargetBackBuffer) {
                    return;
                }

                // The native plugin issues its own draw calls, which needs an unrestricted command buffer
                using IUnsafeRenderGraphBuilder builder = renderGraph.AddUnsafePass(PassName, out PassData passData);

                passData.Camera = cameraData.camera;
                passData.Color = resourceData.activeColorTexture;
                passData.Depth = resourceData.activeDepthTexture;
                passData.CameraDepthTexture = resourceData.cameraDepthTexture;

                builder.UseTexture(passData.Color, AccessFlags.ReadWrite);
                builder.UseTexture(passData.Depth, AccessFlags.ReadWrite);
                if (passData.CameraDepthTexture.IsValid()) {
                    builder.UseTexture(passData.CameraDepthTexture, AccessFlags.Read);
                }

                builder.AllowPassCulling(false);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc(static (PassData data, UnsafeGraphContext context) => ExecutePass(data, context));
            }

            private static void ExecutePass(PassData data, UnsafeGraphContext context) {
                CommandBuffer cmd = CommandBufferHelpers.GetNativeCommandBuffer(context.cmd);
                Camera camera = data.Camera;

                foreach (HoneyLiquid liquid in HoneyLiquid.AllFluids) {
                    if ((liquid == null) || !liquid.initialized) {
                        continue;
                    }

                    liquid.SetMaterialParams();
                    liquid.UpdateNativeTextures(camera);
                    liquid.UpdateNativeRenderParams(camera);
                    liquid.UpdateCamera(camera);

                    // Set initial parameters in the native plugin
                    HoneyLiquidBridge.SetCameraParameters(liquid.CurrentInstanceID, liquid.camNativeParams[camera]);
                    cmd.IssuePluginEventAndData(
                        HoneyLiquidBridge.GetCameraUpdateFunction(),
                        HoneyLiquidBridge.EventAndInstanceID(0, liquid.CurrentInstanceID),
                        liquid.camNativeParams[camera]);

                    // Copy the screen for refraction
                    cmd.Blit(data.Color, liquid.background);
                    liquid.RenderParticelsNative(cmd);

                    cmd.SetRenderTarget(data.Color, data.Depth);
                    if (data.CameraDepthTexture.IsValid()) {
                        cmd.SetGlobalTexture(CameraDepthTexture, data.CameraDepthTexture);
                    }

                    liquid.RenderFluid(cmd);
                }
            }
        }

        [NonSerialized] public LiquidURPRenderPass fluidPass;

        public override void Create() {
            fluidPass = new LiquidURPRenderPass();
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) {
            if (!settings.IsEnabled || (renderingData.cameraData.cameraType != CameraType.Game)) {
                return;
            }

            if (HoneyLiquid.AllFluids.Count == 0) {
                return;
            }

            renderer.EnqueuePass(fluidPass);
        }
    }
}

#endif // UNITY_PIPELINE_URP