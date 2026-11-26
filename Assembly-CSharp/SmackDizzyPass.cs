using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x02000105 RID: 261
public class SmackDizzyPass : ScriptableRenderPass
{
	// Token: 0x06000734 RID: 1844 RVA: 0x0001FD62 File Offset: 0x0001DF62
	public SmackDizzyPass(Material material)
	{
		this.effectMaterial = material;
		this._tempTexture = RTHandles.Alloc("_TempSmackDizzyTexture", "_TempSmackDizzyTexture");
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x0001FD8B File Offset: 0x0001DF8B
	public void Setup(RTHandle source)
	{
		this._source = source;
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0001FD94 File Offset: 0x0001DF94
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (this.effectMaterial == null)
		{
			return;
		}
		if (renderingData.cameraData.cameraType != CameraType.Game)
		{
			return;
		}
		if (!this.effectMaterial.HasProperty(SmackDizzyPass.StrengthId) || this.effectMaterial.GetFloat(SmackDizzyPass.StrengthId) <= 0.0001f)
		{
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get("SmackDizzy");
		RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		cameraTargetDescriptor.msaaSamples = 1;
		cameraTargetDescriptor.depthBufferBits = 0;
		RenderingUtils.ReAllocateIfNeeded(ref this._tempTexture, in cameraTargetDescriptor, FilterMode.Point, TextureWrapMode.Repeat, false, 1, 0f, "");
		base.Blit(commandBuffer, this._source, this._tempTexture, this.effectMaterial, 0);
		base.Blit(commandBuffer, this._tempTexture, this._source, null, 0);
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x0001FE69 File Offset: 0x0001E069
	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		if (this._tempTexture != null)
		{
			this._tempTexture.Release();
		}
	}

	// Token: 0x04000628 RID: 1576
	private static readonly int StrengthId = Shader.PropertyToID("_Strength");

	// Token: 0x04000629 RID: 1577
	public Material effectMaterial;

	// Token: 0x0400062A RID: 1578
	private RTHandle _source;

	// Token: 0x0400062B RID: 1579
	private RTHandle _tempTexture;
}
