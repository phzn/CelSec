using System;
using UnityEngine;

// Token: 0x0200017F RID: 383
public class SpawnEffect : MonoBehaviour
{
	// Token: 0x060009FB RID: 2555 RVA: 0x00029958 File Offset: 0x00027B58
	private void Start()
	{
		this.shaderProperty = Shader.PropertyToID("_cutoff");
		this._renderer = base.GetComponent<Renderer>();
		this.ps = base.GetComponentInChildren<ParticleSystem>();
		this.ps.main.duration = this.spawnEffectTime;
		this.ps.Play();
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x000299B4 File Offset: 0x00027BB4
	private void Update()
	{
		if (this.timer < this.spawnEffectTime + this.pause)
		{
			this.timer += Time.deltaTime;
		}
		else
		{
			this.ps.Play();
			this.timer = 0f;
		}
		this._renderer.material.SetFloat(this.shaderProperty, this.fadeIn.Evaluate(Mathf.InverseLerp(0f, this.spawnEffectTime, this.timer)));
	}

	// Token: 0x04000889 RID: 2185
	public float spawnEffectTime = 2f;

	// Token: 0x0400088A RID: 2186
	public float pause = 1f;

	// Token: 0x0400088B RID: 2187
	public AnimationCurve fadeIn;

	// Token: 0x0400088C RID: 2188
	private ParticleSystem ps;

	// Token: 0x0400088D RID: 2189
	private float timer;

	// Token: 0x0400088E RID: 2190
	private Renderer _renderer;

	// Token: 0x0400088F RID: 2191
	private int shaderProperty;
}
