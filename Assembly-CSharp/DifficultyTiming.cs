using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000057 RID: 87
public static class DifficultyTiming
{
	// Token: 0x060002A1 RID: 673 RVA: 0x0000E2C8 File Offset: 0x0000C4C8
	public static float Advance(float progress, float gameplayDelta, float baseDuration, float factor)
	{
		if (baseDuration > 0f)
		{
			return progress + gameplayDelta / (baseDuration * Mathf.Max(0.0001f, factor));
		}
		return 1f;
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x0000E2E9 File Offset: 0x0000C4E9
	public static IEnumerator<float> Wait(float sampledBaseDuration, Func<float> currentFactor)
	{
		float progress = 0f;
		while (progress < 1f && sampledBaseDuration > 0f)
		{
			yield return float.NegativeInfinity;
			progress = DifficultyTiming.Advance(progress, Time.deltaTime, sampledBaseDuration, currentFactor());
		}
		yield break;
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000E2FF File Offset: 0x0000C4FF
	public static float FlyerFactor
	{
		get
		{
			if (!DifficultyManager.IsHard)
			{
				return 1f;
			}
			return DifficultyManager.Tuning.flyerNonPursuitDuration;
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000E318 File Offset: 0x0000C518
	public static float PounceFactor
	{
		get
		{
			if (!DifficultyManager.IsHard)
			{
				return 1f;
			}
			return DifficultyManager.Tuning.pounceCooldown;
		}
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000E331 File Offset: 0x0000C531
	public static float WaveFactor
	{
		get
		{
			if (!DifficultyManager.IsHard)
			{
				return 1f;
			}
			return DifficultyManager.Tuning.survivalWaveDuration;
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000E34A File Offset: 0x0000C54A
	public static float EggFactor
	{
		get
		{
			if (!DifficultyManager.IsHard)
			{
				return 1f;
			}
			return DifficultyManager.Tuning.eggTriggerInterval;
		}
	}
}
