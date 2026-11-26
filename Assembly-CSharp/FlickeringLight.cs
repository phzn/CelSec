using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Token: 0x0200015D RID: 349
public class FlickeringLight : MonoBehaviour
{
	// Token: 0x06000961 RID: 2401 RVA: 0x000264D7 File Offset: 0x000246D7
	private void Awake()
	{
		this._light = base.GetComponent<Light2D>();
		this._randomOffset = Random.Range(0f, 100f);
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x000264FC File Offset: 0x000246FC
	private void Update()
	{
		if (this._light == null)
		{
			return;
		}
		float num = Mathf.PerlinNoise(Time.time * this.flickerSpeed + this._randomOffset, 0f);
		this._light.pointLightOuterRadius = Mathf.Lerp(this.minRadius, this.maxRadius, num);
		if (this.flickerIntensity)
		{
			this._light.intensity = Mathf.Lerp(this.minIntensity, this.maxIntensity, num);
		}
	}

	// Token: 0x040007D9 RID: 2009
	private Light2D _light;

	// Token: 0x040007DA RID: 2010
	[Header("Radius Settings")]
	public float minRadius = 1.5f;

	// Token: 0x040007DB RID: 2011
	public float maxRadius = 2f;

	// Token: 0x040007DC RID: 2012
	[Header("Intensity Settings (Optional)")]
	public bool flickerIntensity = true;

	// Token: 0x040007DD RID: 2013
	public float minIntensity = 0.8f;

	// Token: 0x040007DE RID: 2014
	public float maxIntensity = 1.2f;

	// Token: 0x040007DF RID: 2015
	[Header("Speed")]
	public float flickerSpeed = 5f;

	// Token: 0x040007E0 RID: 2016
	private float _randomOffset;
}
