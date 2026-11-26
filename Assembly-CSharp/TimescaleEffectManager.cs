using System;
using System.Collections.Generic;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000133 RID: 307
public class TimescaleEffectManager : MonoBehaviour, ILoggable
{
	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000822 RID: 2082 RVA: 0x00022ACD File Offset: 0x00020CCD
	// (set) Token: 0x06000823 RID: 2083 RVA: 0x00022AD5 File Offset: 0x00020CD5
	public bool debugMessages { get; private set; }

	// Token: 0x06000824 RID: 2084 RVA: 0x00022ADE File Offset: 0x00020CDE
	public void Hitlag(float duration)
	{
		Timing.RunCoroutineSingleton(this._Hitlag(duration, this._defaultHitlagTimeScale), Segment.RealtimeUpdate, this.GetHashCode(), SingletonBehavior.Overwrite);
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x00022AFB File Offset: 0x00020CFB
	public void Slowdown(float duration, float minTimeScale)
	{
		Timing.RunCoroutineSingleton(this._Slowdown(duration, minTimeScale), Segment.RealtimeUpdate, this.GetHashCode(), SingletonBehavior.Overwrite);
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x00022B13 File Offset: 0x00020D13
	private void LateUpdate()
	{
		this._timeScaleMultiplier.value = 1f * this._hitlagTimeScaleMultiplier * this._slowdownTimeScaleMultiplier;
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x00022B33 File Offset: 0x00020D33
	private IEnumerator<float> _Hitlag(float duration, float slowedTimeScale)
	{
		if (this._currentGameState.value == GameState.Paused)
		{
			yield break;
		}
		this.Log(string.Format("Hitlag started for '{0}s' with a timescale of '{1}'", duration, slowedTimeScale), "_Hitlag");
		this._hitlagTimeScaleMultiplier = slowedTimeScale;
		float timer = duration;
		while (timer > 0f)
		{
			timer -= Time.unscaledDeltaTime;
			if (this._currentGameState.value == GameState.Paused)
			{
				this._hitlagTimeScaleMultiplier = 1f;
				yield break;
			}
			yield return float.NegativeInfinity;
		}
		this._hitlagTimeScaleMultiplier = 1f;
		yield break;
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x00022B50 File Offset: 0x00020D50
	private IEnumerator<float> _Slowdown(float duration, float minTimeScale)
	{
		if (this._currentGameState.value == GameState.Paused)
		{
			yield break;
		}
		float timeRemaining = duration;
		this.Log(string.Format("Slowdown started for '{0}s' with a minimum timescale of '{1}'", duration, minTimeScale), "_Slowdown");
		while (timeRemaining > 0f)
		{
			this._slowdownTimeScaleMultiplier = Mathf.Lerp(minTimeScale, 1f, Mathf.InverseLerp(duration, 0f, timeRemaining));
			this.Log(string.Format("TimeScale: {0} ({1}", Time.timeScale, Mathf.InverseLerp(duration, 0f, timeRemaining)), "_Slowdown");
			timeRemaining -= Time.unscaledDeltaTime;
			yield return float.NegativeInfinity;
		}
		this.Log("Slowdown ended", "_Slowdown");
		this._slowdownTimeScaleMultiplier = 1f;
		yield break;
	}

	// Token: 0x040006D6 RID: 1750
	[SerializeField]
	private float _defaultHitlagTimeScale;

	// Token: 0x040006D7 RID: 1751
	[SerializeField]
	private EnumSO<GameState> _currentGameState;

	// Token: 0x040006D8 RID: 1752
	[SerializeField]
	private FloatSO _timeScaleMultiplier;

	// Token: 0x040006DA RID: 1754
	private float _hitlagTimeScaleMultiplier = 1f;

	// Token: 0x040006DB RID: 1755
	private float _slowdownTimeScaleMultiplier = 1f;
}
