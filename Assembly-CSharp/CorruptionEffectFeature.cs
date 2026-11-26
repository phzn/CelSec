using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Token: 0x0200004B RID: 75
public class CorruptionEffectFeature : ScriptableRendererFeature
{
	// Token: 0x0600025A RID: 602 RVA: 0x0000C439 File Offset: 0x0000A639
	public override void Create()
	{
		this.corruptionPass = new CorruptionEffectPass(this.effectMaterial)
		{
			renderPassEvent = RenderPassEvent.AfterRenderingTransparents
		};
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0000C457 File Offset: 0x0000A657
	public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
	{
		this.corruptionPass.Setup(renderer.cameraColorTargetHandle);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0000C46A File Offset: 0x0000A66A
	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		renderer.EnqueuePass(this.corruptionPass);
	}

	// Token: 0x04000222 RID: 546
	public Material effectMaterial;

	// Token: 0x04000223 RID: 547
	private CorruptionEffectPass corruptionPass;
}
