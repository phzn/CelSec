using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

namespace Nanachine
{
	// Token: 0x020001A1 RID: 417
	public class Condition_Timer : Condition, ILoggable
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x0002C5B4 File Offset: 0x0002A7B4
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x0002C5BC File Offset: 0x0002A7BC
		public bool debugMessages { get; private set; }

		// Token: 0x06000AAF RID: 2735 RVA: 0x0002C5C5 File Offset: 0x0002A7C5
		public override void OnParentStateEnter()
		{
			this.RunTimer();
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0002C5CD File Offset: 0x0002A7CD
		public override bool Check()
		{
			return this._timeRemaining <= 0f;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002C5E0 File Offset: 0x0002A7E0
		public void RunTimer()
		{
			Timing.RunCoroutineSingleton(this._RunTimer(), base.gameObject, this.GetHashCode().ToString(), SingletonBehavior.Overwrite);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002C60E File Offset: 0x0002A80E
		private IEnumerator<float> _RunTimer()
		{
			this.Log("RunTimer START", "_RunTimer");
			this._timeRemaining = (this._randomized ? Random.Range(this._minTime, this._maxTime) : this._timerLength);
			while (this._timeRemaining > 0f)
			{
				if (this._resetters.Any<BoolSO>((BoolSO x) => x.value))
				{
					this._timeRemaining = (this._randomized ? Random.Range(this._minTime, this._maxTime) : this._timerLength);
					yield return float.NegativeInfinity;
				}
				else
				{
					float num = (this._hardFlyerNonPursuitDuration ? DifficultyTiming.FlyerFactor : (this._hardPounceCooldown ? DifficultyTiming.PounceFactor : 1f));
					this._timeRemaining -= Time.deltaTime / Mathf.Max(0.0001f, num);
					yield return float.NegativeInfinity;
				}
			}
			this.Log("RunTimer DONE", "_RunTimer");
			this._timeRemaining = 0f;
			yield break;
		}

		// Token: 0x04000963 RID: 2403
		private float _timeRemaining = float.MaxValue;

		// Token: 0x04000964 RID: 2404
		[Tooltip("Only timers ending a flyer non-pursuit phase. All other timers retain original behavior.")]
		[SerializeField]
		private bool _hardFlyerNonPursuitDuration;

		// Token: 0x04000965 RID: 2405
		[Tooltip("Only the chase -> pounce cooldown timers. All other timers retain original behavior.")]
		[SerializeField]
		private bool _hardPounceCooldown;

		// Token: 0x04000966 RID: 2406
		[SerializeField]
		private bool _randomized;

		// Token: 0x04000967 RID: 2407
		[SerializeField]
		private float _timerLength = 1f;

		// Token: 0x04000968 RID: 2408
		[SerializeField]
		private float _minTime;

		// Token: 0x04000969 RID: 2409
		[SerializeField]
		private float _maxTime;

		// Token: 0x0400096A RID: 2410
		[SerializeField]
		private List<BoolSO> _resetters;
	}
}
