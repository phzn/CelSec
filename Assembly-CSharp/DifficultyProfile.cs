using System;
using UnityEngine;

// Token: 0x02000055 RID: 85
[CreateAssetMenu(menuName = "Magpie/Difficulty Profile")]
public sealed class DifficultyProfile : ScriptableObject
{
	// Token: 0x0400024D RID: 589
	[Min(0f)]
	public float projectileDamage = 0.9f;

	// Token: 0x0400024E RID: 590
	[Min(0f)]
	public float ammoReceived = 0.8f;

	// Token: 0x0400024F RID: 591
	[Min(1f)]
	public int clothingApplications = 2;

	// Token: 0x04000250 RID: 592
	[Min(0.01f)]
	public float chaseSpeed = 1.15f;

	// Token: 0x04000251 RID: 593
	[Min(0.01f)]
	public float flyerNonPursuitDuration = 0.85f;

	// Token: 0x04000252 RID: 594
	[Min(0.01f)]
	public float pounceCooldown = 0.5f;

	// Token: 0x04000253 RID: 595
	[Min(0f)]
	public float captureInputProgress = 0.9f;

	// Token: 0x04000254 RID: 596
	[Min(0f)]
	public float stimulationGain = 1.1f;

	// Token: 0x04000255 RID: 597
	[Min(0f)]
	public float stimulationStruggleCoefficient = 0.5f;

	// Token: 0x04000256 RID: 598
	[Min(0.01f)]
	public float survivalSpawnInterval = 0.9f;

	// Token: 0x04000257 RID: 599
	[Min(0.01f)]
	public float survivalWaveDuration = 1.1f;

	// Token: 0x04000258 RID: 600
	[Min(0.01f)]
	public float eggTriggerInterval = 0.9f;
}
