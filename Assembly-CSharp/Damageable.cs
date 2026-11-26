using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000039 RID: 57
public class Damageable : MonoBehaviour, IDamageable, ILoggable
{
	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060001AD RID: 429 RVA: 0x00008AA4 File Offset: 0x00006CA4
	// (set) Token: 0x060001AE RID: 430 RVA: 0x00008AAC File Offset: 0x00006CAC
	public FloatRef healthMax { get; private set; }

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060001AF RID: 431 RVA: 0x00008AB5 File Offset: 0x00006CB5
	// (set) Token: 0x060001B0 RID: 432 RVA: 0x00008ABD File Offset: 0x00006CBD
	public FloatRef healthCurrent { get; private set; }

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060001B1 RID: 433 RVA: 0x00008AC6 File Offset: 0x00006CC6
	// (set) Token: 0x060001B2 RID: 434 RVA: 0x00008ACE File Offset: 0x00006CCE
	public Team team { get; private set; }

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060001B3 RID: 435 RVA: 0x00008AD7 File Offset: 0x00006CD7
	// (set) Token: 0x060001B4 RID: 436 RVA: 0x00008ADF File Offset: 0x00006CDF
	public bool debugMessages { get; private set; }

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060001B5 RID: 437 RVA: 0x00008AE8 File Offset: 0x00006CE8
	private bool isIframed
	{
		get
		{
			return this._ongoingIFrames.Any<float>((float x) => x > 0f);
		}
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00008B14 File Offset: 0x00006D14
	private void OnValidate()
	{
		if (this.healthCurrent != null && this.healthMax != null)
		{
			this.healthCurrent.value = this.healthMax.value;
		}
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00008B3C File Offset: 0x00006D3C
	private void Awake()
	{
		this.healthCurrent.value = this.healthMax.value;
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00008B54 File Offset: 0x00006D54
	private void Update()
	{
		for (int i = this._ongoingIFrames.Count - 1; i >= 0; i--)
		{
			List<float> ongoingIFrames = this._ongoingIFrames;
			int num = i;
			ongoingIFrames[num] -= Time.deltaTime;
			if (this._ongoingIFrames[i] <= 0f)
			{
				this._ongoingIFrames.RemoveAt(i);
			}
		}
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00008BB5 File Offset: 0x00006DB5
	public void ChangeHealth(int change, GameObject source = null, bool isCritical = false)
	{
		this.ApplyHealthChange(change, source, isCritical, false);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x00008BC1 File Offset: 0x00006DC1
	public void HitByPlayerProjectile(int change, GameObject source = null, bool isCritical = false)
	{
		this.ApplyHealthChange(change, source, isCritical, this._hardPlayerProjectileTarget && DifficultyManager.IsHard);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00008BDC File Offset: 0x00006DDC
	private void ApplyHealthChange(int change, GameObject source, bool isCritical, bool hardProjectile)
	{
		this.Log(string.Join(", ", new string[]
		{
			string.Format("change: {0}", change),
			"source: " + ((source != null) ? source.name : null),
			string.Format("isCritical: {0}", isCritical),
			string.Format("isIFramed: {0}", this.isIframed),
			string.Format("currentHealth: {0}", this.healthCurrent.value),
			string.Format("maxHealth: {0}", this.healthMax.value)
		}), "ApplyHealthChange");
		bool flag = this.healthCurrent.value <= 0f;
		float value = this.healthCurrent.value;
		bool flag2;
		if (!this.isIframed)
		{
			flag2 = !this._statesCausingInvulnerability.Any<BoolSO>((BoolSO x) => x.value);
		}
		else
		{
			flag2 = false;
		}
		bool flag3 = flag2;
		if (change.IsNegative() && !flag3)
		{
			return;
		}
		if (change.IsNegative())
		{
			this.Log(string.Format("Change is negative, applying damage multiplier (change = {0} * {1}", change, this._damageMultiplier), "ApplyHealthChange");
			change = (int)((float)change * this._damageMultiplier);
			if (hardProjectile && change < 0)
			{
				change = -Mathf.Max(1, Mathf.RoundToInt((float)(-(float)change) * DifficultyManager.Tuning.projectileDamage));
			}
		}
		float num = this.healthCurrent.value + (float)change;
		this.healthCurrent.value = Mathf.Clamp(num, 0f, this.healthMax.value);
		float num2 = this.healthCurrent.value - value;
		if (change.IsNegative())
		{
			this.Log(string.Format("Damaged for '{0}', actualChange '{1}'", change, num2), "ApplyHealthChange");
			this.IFrameForDuration(this._iframeTimeAfterDamage.value);
			Event<float> onDamage = this._OnDamage;
			if (onDamage != null)
			{
				onDamage.Invoke(num2);
			}
		}
		if (change.IsPositive())
		{
			this.Log(string.Format("Healed for '{0}'", change), "ApplyHealthChange");
			Event<float> onHeal = this._OnHeal;
			if (onHeal != null)
			{
				onHeal.Invoke(num2);
			}
		}
		if (this.healthCurrent.value <= 0f && !flag)
		{
			this.Log("Death", "ApplyHealthChange");
			Event<Void> onDeath = this._OnDeath;
			if (onDeath == null)
			{
				return;
			}
			onDeath.Invoke();
		}
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00008E52 File Offset: 0x00007052
	public void IFrameForDuration(float duration)
	{
		this._ongoingIFrames.Add(duration);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00008E60 File Offset: 0x00007060
	public void Heal()
	{
		this.ChangeHealth(1, null, false);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00008E6B File Offset: 0x0000706B
	public void HealFully()
	{
		this.ChangeHealth((int)this.healthMax.value, null, false);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00008E81 File Offset: 0x00007081
	public void Hurt()
	{
		this.ChangeHealth(-1, null, false);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00008E8C File Offset: 0x0000708C
	public void Kill()
	{
		this.ChangeHealth(-999999, null, false);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00008EB9 File Offset: 0x000070B9
	GameObject IDamageable.get_gameObject()
	{
		return base.gameObject;
	}

	// Token: 0x0400019B RID: 411
	[SerializeField]
	private FloatRef _iframeTimeAfterDamage;

	// Token: 0x0400019D RID: 413
	[Space]
	[SerializeField]
	private float _damageMultiplier = 1f;

	// Token: 0x0400019E RID: 414
	[Tooltip("Combat hitbox/weakpoint only. Puzzles, scenery and player remain unscaled.")]
	[SerializeField]
	private bool _hardPlayerProjectileTarget;

	// Token: 0x0400019F RID: 415
	[Space]
	[SerializeField]
	private List<BoolSO> _statesCausingInvulnerability;

	// Token: 0x040001A0 RID: 416
	[Space]
	[SerializeField]
	private Event<Void> _OnDeath;

	// Token: 0x040001A1 RID: 417
	[SerializeField]
	private Event<float> _OnDamage;

	// Token: 0x040001A2 RID: 418
	[SerializeField]
	private Event<float> _OnHeal;

	// Token: 0x040001A4 RID: 420
	private List<float> _ongoingIFrames = new List<float>();
}
