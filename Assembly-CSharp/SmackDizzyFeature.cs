using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Token: 0x02000104 RID: 260
public class SmackDizzyFeature : ScriptableRendererFeature
{
	// Token: 0x0600072F RID: 1839 RVA: 0x0001FCB7 File Offset: 0x0001DEB7
	public override void Create()
	{
		this._pass = new SmackDizzyPass(this.effectMaterial)
		{
			renderPassEvent = this.renderPassEvent
		};
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x0001FCD6 File Offset: 0x0001DED6
	public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
	{
		this._pass.Setup(renderer.cameraColorTargetHandle);
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x0001FCEC File Offset: 0x0001DEEC
	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (this.effectMaterial == null)
		{
			return;
		}
		if (!this.effectMaterial.HasProperty(SmackDizzyFeature.StrengthId) || this.effectMaterial.GetFloat(SmackDizzyFeature.StrengthId) <= 0.0001f)
		{
			return;
		}
		renderer.EnqueuePass(this._pass);
	}

	// Token: 0x04000624 RID: 1572
	private static readonly int StrengthId = Shader.PropertyToID("_Strength");

	// Token: 0x04000625 RID: 1573
	public Material effectMaterial;

	// Token: 0x04000626 RID: 1574
	public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingTransparents;

	// Token: 0x04000627 RID: 1575
	private SmackDizzyPass _pass;
}
