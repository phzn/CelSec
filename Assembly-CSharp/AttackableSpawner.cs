using System;
using System.Collections.Generic;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200001A RID: 26
public class AttackableSpawner : MonoBehaviour, ILoggable
{
	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000096 RID: 150 RVA: 0x00004AA9 File Offset: 0x00002CA9
	public bool canBeAttacked
	{
		get
		{
			return !this._isBroken.value && !this._isUnderAttack.value;
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000097 RID: 151 RVA: 0x00004AC8 File Offset: 0x00002CC8
	// (set) Token: 0x06000098 RID: 152 RVA: 0x00004AD0 File Offset: 0x00002CD0
	public bool debugMessages { get; private set; }

	// Token: 0x06000099 RID: 153 RVA: 0x00004AD9 File Offset: 0x00002CD9
	private void OnEnable()
	{
		this._currentHealth.value = (float)Random.Range((int)this._minStartHealth.value, (int)this._maxStartHealth.value + 1);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00004B08 File Offset: 0x00002D08
	private void Update()
	{
		this._isDamaged.value = this._currentHealth.value < this._maxHealth.value;
		this._isBroken.value = this._currentHealth.value <= 0f;
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00004B58 File Offset: 0x00002D58
	public void StartAttack()
	{
		if (!this.canBeAttacked)
		{
			Debug.LogError("Spawner that can't be attacked tried to be attacked", base.gameObject);
		}
		this.Log(base.name + " is being attacked!", "StartAttack");
		this._isUnderAttack.value = true;
		this._handleAttack = Timing.RunCoroutine(this._DoAttack().CancelWith(base.gameObject));
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00004BC0 File Offset: 0x00002DC0
	public void StopAttack()
	{
		this.Log(base.name + " is no longer under attack.", "StopAttack");
		this._isUnderAttack.value = false;
		Timing.KillCoroutines(this._handleAttack);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00004BF8 File Offset: 0x00002DF8
	public void Repair()
	{
		if (!this._isDamaged.value)
		{
			Debug.LogError("Spawner that isn't damaged tried to be repaired", base.gameObject);
		}
		FloatRef currentHealth = this._currentHealth;
		float value = currentHealth.value;
		currentHealth.value = value + 1f;
		if (this._currentHealth.value == this._maxHealth.value)
		{
			this.Log(base.name + " has been fully repaired!", "Repair");
			this._OnRepairFully.Invoke();
			if (this._isUnderAttack.value)
			{
				this.StopAttack();
				return;
			}
		}
		else
		{
			this._OnRepair.Invoke();
		}
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00004C98 File Offset: 0x00002E98
	private IEnumerator<float> _DoAttack()
	{
		this._OnAttackStart.Invoke();
		for (;;)
		{
			FloatRef currentHealth = this._currentHealth;
			float value = currentHealth.value;
			currentHealth.value = value - 1f;
			this._OnDamage.Invoke();
			this.Log(string.Format("{0} took damage! Health: {1}", base.name, this._currentHealth.value), "_DoAttack");
			if (this._currentHealth.value <= 0f)
			{
				break;
			}
			yield return Timing.WaitForSeconds(this._damageInterval);
		}
		this.Log(base.name + " is broken!", "_DoAttack");
		this._OnBroken.Invoke();
		this._isUnderAttack.value = false;
		this._isBroken.value = true;
		yield break;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00004CA8 File Offset: 0x00002EA8
	public void DebugDamage()
	{
		FloatRef currentHealth = this._currentHealth;
		float value = currentHealth.value;
		currentHealth.value = value - 1f;
		this._OnDamage.Invoke();
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00004CD9 File Offset: 0x00002ED9
	public void DebugBreak()
	{
		this._currentHealth.value = 0f;
		this._OnBroken.Invoke();
	}

	// Token: 0x040000BA RID: 186
	[SerializeField]
	private FloatRef _maxHealth;

	// Token: 0x040000BB RID: 187
	[SerializeField]
	private FloatRef _currentHealth;

	// Token: 0x040000BC RID: 188
	[SerializeField]
	private FloatRef _minStartHealth;

	// Token: 0x040000BD RID: 189
	[SerializeField]
	private FloatRef _maxStartHealth;

	// Token: 0x040000BE RID: 190
	[SerializeField]
	private float _damageInterval = 3f;

	// Token: 0x040000BF RID: 191
	[SerializeField]
	private BoolRef _isUnderAttack;

	// Token: 0x040000C0 RID: 192
	[SerializeField]
	private BoolRef _isDamaged;

	// Token: 0x040000C1 RID: 193
	[SerializeField]
	private BoolRef _isBroken;

	// Token: 0x040000C2 RID: 194
	[SerializeField]
	private Event<Void> _OnDamage;

	// Token: 0x040000C3 RID: 195
	[SerializeField]
	private Event<Void> _OnBroken;

	// Token: 0x040000C4 RID: 196
	[SerializeField]
	private Event<Void> _OnAttackStart;

	// Token: 0x040000C5 RID: 197
	[SerializeField]
	private Event<Void> _OnRepair;

	// Token: 0x040000C6 RID: 198
	[SerializeField]
	private Event<Void> _OnRepairFully;

	// Token: 0x040000C7 RID: 199
	private CoroutineHandle _handleAttack;
}
