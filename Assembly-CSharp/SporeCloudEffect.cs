using System;
using UnityEngine;

// Token: 0x0200017B RID: 379
[AddComponentMenu("Effects/Spore Cloud")]
public class SporeCloudEffect : MonoBehaviour
{
	// Token: 0x060009E1 RID: 2529 RVA: 0x00028BE8 File Offset: 0x00026DE8
	private void SetUp()
	{
		ParticleSystem particleSystem = base.gameObject.GetComponent<ParticleSystem>();
		if (particleSystem == null)
		{
			particleSystem = base.gameObject.AddComponent<ParticleSystem>();
		}
		particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		ParticleSystem.MainModule main = particleSystem.main;
		main.duration = 1f;
		main.loop = true;
		main.prewarm = true;
		main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 4f);
		main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
		main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
		main.startColor = new Color(0.8f, 1f, 0.7f, 0.6f);
		main.maxParticles = 200;
		main.simulationSpace = ParticleSystemSimulationSpace.World;
		ParticleSystem.EmissionModule emission = particleSystem.emission;
		emission.enabled = true;
		emission.rateOverTime = 25f;
		ParticleSystem.ShapeModule shape = particleSystem.shape;
		shape.enabled = true;
		shape.shapeType = ParticleSystemShapeType.Sphere;
		shape.radius = 0.6f;
		shape.radiusThickness = 1f;
		ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient gradient = new Gradient();
		gradient.SetKeys(new GradientColorKey[]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(1f, 0.2f),
			new GradientAlphaKey(1f, 0.8f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = gradient;
		ParticleSystem.NoiseModule noise = particleSystem.noise;
		noise.enabled = true;
		noise.strength = 0.25f;
		noise.frequency = 0.5f;
		noise.scrollSpeed = 0.2f;
		noise.quality = ParticleSystemNoiseQuality.High;
		ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
		component.renderMode = ParticleSystemRenderMode.Billboard;
		component.material = null;
		particleSystem.Play();
	}
}
