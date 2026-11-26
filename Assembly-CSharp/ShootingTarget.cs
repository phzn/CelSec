using System;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000100 RID: 256
public class ShootingTarget : MonoBehaviour, IDamageable
{
	// Token: 0x06000715 RID: 1813 RVA: 0x0001F88A File Offset: 0x0001DA8A
	private void OnDisable()
	{
		Timing.KillCoroutines(this._handle);
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0001F898 File Offset: 0x0001DA98
	public void ChangeHealth(int change, GameObject source = null, bool isCritical = false)
	{
		if (change <= 0)
		{
			this.OnDamage();
		}
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x0001F8A4 File Offset: 0x0001DAA4
	private void OnDamage()
	{
		if (this._type == ShootingTarget.Type.Toggle_Flip)
		{
			this._isEnabled.value = !this._isEnabled.value;
			Event<bool> onToggle = this._OnToggle;
			if (onToggle == null)
			{
				return;
			}
			onToggle.Invoke(this._isEnabled.value);
			return;
		}
		else
		{
			if (this._type == ShootingTarget.Type.Toggle_Duration)
			{
				this._isEnabled.value = true;
				Event<bool> onToggle2 = this._OnToggle;
				if (onToggle2 != null)
				{
					onToggle2.Invoke(this._isEnabled.value);
				}
				this._handle = Timing.CallDelayed(this._toggleDuration, delegate
				{
					this._isEnabled.value = false;
					Event<bool> onToggle4 = this._OnToggle;
					if (onToggle4 == null)
					{
						return;
					}
					onToggle4.Invoke(this._isEnabled.value);
				}, base.gameObject);
				return;
			}
			if (this._type == ShootingTarget.Type.Toggle_Permanent && !this._isEnabled.value)
			{
				this._isEnabled.value = true;
				Event<bool> onToggle3 = this._OnToggle;
				if (onToggle3 == null)
				{
					return;
				}
				onToggle3.Invoke(this._isEnabled.value);
			}
			return;
		}
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000718 RID: 1816 RVA: 0x0001F980 File Offset: 0x0001DB80
	public Team team
	{
		get
		{
			return Team.Enemy;
		}
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x0001F996 File Offset: 0x0001DB96
	GameObject IDamageable.get_gameObject()
	{
		return base.gameObject;
	}

	// Token: 0x04000616 RID: 1558
	[SerializeField]
	private ShootingTarget.Type _type;

	// Token: 0x04000617 RID: 1559
	[SerializeField]
	private float _toggleDuration = 2f;

	// Token: 0x04000618 RID: 1560
	[SerializeField]
	private Event<bool> _OnToggle;

	// Token: 0x04000619 RID: 1561
	[SerializeField]
	private BoolRef _isEnabled;

	// Token: 0x0400061A RID: 1562
	private CoroutineHandle _handle;

	// Token: 0x02000237 RID: 567
	public enum Type
	{
		// Token: 0x04000B13 RID: 2835
		Toggle_Flip,
		// Token: 0x04000B14 RID: 2836
		Toggle_Duration,
		// Token: 0x04000B15 RID: 2837
		Toggle_Permanent
	}
}
