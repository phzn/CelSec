using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using StatusEffects;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000047 RID: 71
public class StatusEffectHaver : SerializedMonoBehaviour, ILoggable
{
	// Token: 0x1700004E RID: 78
	// (get) Token: 0x0600022B RID: 555 RVA: 0x0000B54F File Offset: 0x0000974F
	// (set) Token: 0x0600022C RID: 556 RVA: 0x0000B557 File Offset: 0x00009757
	public bool debugMessages { get; private set; }

	// Token: 0x0600022D RID: 557 RVA: 0x0000B560 File Offset: 0x00009760
	private void OnEnable()
	{
		this._currentEffects.Clear();
		this._thisEntity = this.Entity();
		for (int i = this._currentEffects.Count - 1; i >= 0; i--)
		{
			StatusEffectHaver.EffectAndDuration effectAndDuration = this._currentEffects[i];
			StatusEffect.Context context = new StatusEffect.Context(this._thisEntity, new float?(effectAndDuration.remainingDuration), new float?(effectAndDuration.maxDuration));
			effectAndDuration.effect.OnAdd(context);
			Event<StatusEffect> onStatusEffectAdded = this._onStatusEffectAdded;
			if (onStatusEffectAdded != null)
			{
				onStatusEffectAdded.Invoke(effectAndDuration.effect);
			}
		}
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0000B5F0 File Offset: 0x000097F0
	private void Update()
	{
		for (int i = this._currentEffects.Count - 1; i >= 0; i--)
		{
			StatusEffectHaver.EffectAndDuration effectAndDuration = this._currentEffects[i];
			StatusEffect.Context context = new StatusEffect.Context(this._thisEntity, new float?(effectAndDuration.remainingDuration), new float?(effectAndDuration.maxDuration));
			effectAndDuration.effect.OnUpdate(context);
			if (effectAndDuration.maxDuration != 0f)
			{
				if (this._currentFalloffBlocks.Where<StatusEffectHaver.DurationFalloffBlockers>((StatusEffectHaver.DurationFalloffBlockers x) => x.statusEffect == effectAndDuration.effect).All<StatusEffectHaver.DurationFalloffBlockers>((StatusEffectHaver.DurationFalloffBlockers x) => x.canApplyDurationFalloff) && !this._globalFalloffBlocker.value)
				{
					effectAndDuration.remainingDuration -= Time.deltaTime;
				}
				if (effectAndDuration.remainingDuration <= 0f && effectAndDuration.effect.canBeRemoved)
				{
					this.Log("Removed Effect: " + effectAndDuration.effect.effectName + " (Timer ran out)", "Update");
					this.Remove(effectAndDuration);
				}
			}
		}
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0000B748 File Offset: 0x00009948
	public void SetToggleableStatusEffect(StatusEffect effect, bool state)
	{
		if (effect == null)
		{
			throw new ArgumentNullException("effect");
		}
		this.Log(string.Format("{0}: {1}, {2}: {3}", new object[] { "effect", effect.name, "state", state }), "SetToggleableStatusEffect");
		if (state && !this.HasEffect(effect))
		{
			this.AddOrExtendUniqueTimedStatusEffect(effect, 0f, 0f);
			return;
		}
		if (!state && this.HasEffect(effect))
		{
			this.RemoveAll(effect);
		}
	}

	// Token: 0x06000230 RID: 560 RVA: 0x0000B7D8 File Offset: 0x000099D8
	public void AddTimedStackableStatusEffect(StatusEffect effect, float duration)
	{
		this.Log(string.Format("{0}: {1}, {2}: {3}", new object[] { "effect", effect.name, "duration", duration }), "AddTimedStackableStatusEffect");
		StatusEffectHaver.EffectAndDuration effectAndDuration = new StatusEffectHaver.EffectAndDuration(effect, duration, duration);
		this._currentEffects.Add(effectAndDuration);
		StatusEffect.Context context = new StatusEffect.Context(this._thisEntity, new float?(effectAndDuration.remainingDuration), new float?(effectAndDuration.maxDuration));
		if (effect != null)
		{
			effect.OnAdd(context);
		}
		Event<StatusEffect> onStatusEffectAdded = this._onStatusEffectAdded;
		if (onStatusEffectAdded == null)
		{
			return;
		}
		onStatusEffectAdded.Invoke(effect);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000B878 File Offset: 0x00009A78
	public void AddOrExtendUniqueTimedStatusEffect(StatusEffect effect, float durationToAdd, float maxDuration = 0f)
	{
		this.Log(string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[] { "effect", effect.name, "durationToAdd", durationToAdd, "maxDuration", maxDuration }), "AddOrExtendUniqueTimedStatusEffect");
		StatusEffectHaver.EffectAndDuration effectAndDuration = this._currentEffects.FirstOrDefault<StatusEffectHaver.EffectAndDuration>((StatusEffectHaver.EffectAndDuration x) => x.effect == effect);
		if (effectAndDuration == null)
		{
			StatusEffectHaver.EffectAndDuration effectAndDuration2 = new StatusEffectHaver.EffectAndDuration(effect, durationToAdd, maxDuration);
			this._currentEffects.Add(effectAndDuration2);
			StatusEffect.Context context = new StatusEffect.Context(this._thisEntity, new float?(effectAndDuration2.remainingDuration), new float?(effectAndDuration2.maxDuration));
			StatusEffect effect2 = effect;
			if (effect2 != null)
			{
				effect2.OnAdd(context);
			}
			Event<StatusEffect> onStatusEffectAdded = this._onStatusEffectAdded;
			if (onStatusEffectAdded != null)
			{
				onStatusEffectAdded.Invoke(effect);
			}
			Event<StatusEffect> onStatusEffectExtended = this._onStatusEffectExtended;
			if (onStatusEffectExtended == null)
			{
				return;
			}
			onStatusEffectExtended.Invoke(effect);
			return;
		}
		else
		{
			effectAndDuration.remainingDuration = Mathf.Min(effectAndDuration.remainingDuration + durationToAdd, maxDuration);
			Event<StatusEffect> onStatusEffectExtended2 = this._onStatusEffectExtended;
			if (onStatusEffectExtended2 == null)
			{
				return;
			}
			onStatusEffectExtended2.Invoke(effect);
			return;
		}
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000B9A8 File Offset: 0x00009BA8
	private bool HasEffect(StatusEffect effect)
	{
		return this._currentEffects.Any<StatusEffectHaver.EffectAndDuration>((StatusEffectHaver.EffectAndDuration x) => x.effect == effect);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000B9DC File Offset: 0x00009BDC
	public void RemoveAll()
	{
		this.Log("", "RemoveAll");
		for (int i = this._currentEffects.Count - 1; i >= 0; i--)
		{
			StatusEffectHaver.EffectAndDuration effectAndDuration = this._currentEffects[i];
			StatusEffect.Context context = new StatusEffect.Context(this._thisEntity, new float?(effectAndDuration.remainingDuration), new float?(effectAndDuration.maxDuration));
			this._currentEffects.RemoveAt(i);
			effectAndDuration.effect.OnRemove(context);
			Event<StatusEffect> onStatusEffectRemoved = this._onStatusEffectRemoved;
			if (onStatusEffectRemoved != null)
			{
				onStatusEffectRemoved.Invoke(effectAndDuration.effect);
			}
		}
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0000BA70 File Offset: 0x00009C70
	private void RemoveAll(StatusEffect effectToRemove)
	{
		this.Log(effectToRemove.name, "RemoveAll");
		for (int i = this._currentEffects.Count - 1; i >= 0; i--)
		{
			if (this._currentEffects[i].effect == effectToRemove)
			{
				StatusEffectHaver.EffectAndDuration effectAndDuration = this._currentEffects[i];
				StatusEffect.Context context = new StatusEffect.Context(this._thisEntity, new float?(effectAndDuration.remainingDuration), new float?(effectAndDuration.maxDuration));
				this._currentEffects.RemoveAt(i);
				effectToRemove.OnRemove(context);
				Event<StatusEffect> onStatusEffectRemoved = this._onStatusEffectRemoved;
				if (onStatusEffectRemoved != null)
				{
					onStatusEffectRemoved.Invoke(effectToRemove);
				}
			}
		}
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0000BB14 File Offset: 0x00009D14
	private void Remove(StatusEffectHaver.EffectAndDuration effectAndDurationToRemove)
	{
		this.Log(effectAndDurationToRemove.effect.name, "Remove");
		StatusEffect.Context context = new StatusEffect.Context(this._thisEntity, new float?(effectAndDurationToRemove.remainingDuration), new float?(effectAndDurationToRemove.maxDuration));
		this._currentEffects.Remove(effectAndDurationToRemove);
		effectAndDurationToRemove.effect.OnRemove(context);
		Event<StatusEffect> onStatusEffectRemoved = this._onStatusEffectRemoved;
		if (onStatusEffectRemoved == null)
		{
			return;
		}
		onStatusEffectRemoved.Invoke(effectAndDurationToRemove.effect);
	}

	// Token: 0x040001F4 RID: 500
	[SerializeField]
	private ListGO<StatusEffectHaver.EffectAndDuration> _currentEffects;

	// Token: 0x040001F5 RID: 501
	[OdinSerialize]
	private List<StatusEffectHaver.DurationFalloffBlockers> _currentFalloffBlocks;

	// Token: 0x040001F6 RID: 502
	[SerializeField]
	private BoolSO _globalFalloffBlocker;

	// Token: 0x040001F7 RID: 503
	[SerializeField]
	private Event<StatusEffect> _onStatusEffectAdded;

	// Token: 0x040001F8 RID: 504
	[SerializeField]
	private Event<StatusEffect> _onStatusEffectRemoved;

	// Token: 0x040001F9 RID: 505
	[SerializeField]
	private Event<StatusEffect> _onStatusEffectExtended;

	// Token: 0x040001FB RID: 507
	private Entity _thisEntity;

	// Token: 0x020001D0 RID: 464
	[Serializable]
	public class EffectAndDuration
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0002DC0B File Offset: 0x0002BE0B
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x0002DC13 File Offset: 0x0002BE13
		public StatusEffect effect { get; private set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0002DC1C File Offset: 0x0002BE1C
		// (set) Token: 0x06000B7F RID: 2943 RVA: 0x0002DC24 File Offset: 0x0002BE24
		public float maxDuration { get; private set; }

		// Token: 0x06000B80 RID: 2944 RVA: 0x0002DC2D File Offset: 0x0002BE2D
		public EffectAndDuration(StatusEffect effect, float remainingDuration, float maxDuration)
		{
			this.effect = effect;
			this.maxDuration = maxDuration;
			this.remainingDuration = ((maxDuration > 0f && remainingDuration == 0f) ? maxDuration : remainingDuration);
		}

		// Token: 0x040009F7 RID: 2551
		public float remainingDuration;
	}

	// Token: 0x020001D1 RID: 465
	[Serializable]
	public class DurationFalloffBlockers
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0002DC5D File Offset: 0x0002BE5D
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x0002DC65 File Offset: 0x0002BE65
		public StatusEffect statusEffect { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x0002DC6E File Offset: 0x0002BE6E
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x0002DC76 File Offset: 0x0002BE76
		private List<IBoolObject> _durationFalloffBlockers { get; set; } = new List<IBoolObject>();

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0002DC7F File Offset: 0x0002BE7F
		public bool canApplyDurationFalloff
		{
			get
			{
				return this._durationFalloffBlockers.All<IBoolObject>((IBoolObject x) => !x.value);
			}
		}
	}
}
