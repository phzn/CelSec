using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x0200004C RID: 76
public class CorruptionEffectPass : ScriptableRenderPass
{
	// Token: 0x0600025E RID: 606 RVA: 0x0000C480 File Offset: 0x0000A680
	public void Setup(RTHandle source)
	{
		this.source = source;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000C489 File Offset: 0x0000A689
	public CorruptionEffectPass(Material material)
	{
		this.effectMaterial = material;
		this.tempTexture = RTHandles.Alloc("_TempCorruptionTexture", "_TempCorruptionTexture");
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0000C4B4 File Offset: 0x0000A6B4
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (this.effectMaterial == null)
		{
			return;
		}
		if (renderingData.cameraData.camera.cameraType != CameraType.Game)
		{
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get("CorruptionEffect");
		RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		cameraTargetDescriptor.msaaSamples = 1;
		cameraTargetDescriptor.depthBufferBits = 0;
		RenderingUtils.ReAllocateIfNeeded(ref this.tempTexture, in cameraTargetDescriptor, FilterMode.Point, TextureWrapMode.Repeat, false, 1, 0f, "");
		base.Blit(commandBuffer, this.source, this.tempTexture, this.effectMaterial, 0);
		base.Blit(commandBuffer, this.tempTexture, this.source, null, 0);
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000C564 File Offset: 0x0000A764
	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		if (this.tempTexture != null)
		{
			this.tempTexture.Release();
		}
	}

	// Token: 0x04000224 RID: 548
	public Material effectMaterial;

	// Token: 0x04000225 RID: 549
	private RTHandle source;

	// Token: 0x04000226 RID: 550
	private RTHandle tempTexture;
}
