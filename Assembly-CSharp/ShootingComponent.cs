using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000FF RID: 255
public class ShootingComponent : MonoBehaviour, ILoggable
{
	// Token: 0x17000120 RID: 288
	// (get) Token: 0x0600070B RID: 1803 RVA: 0x0001F39F File Offset: 0x0001D59F
	// (set) Token: 0x0600070C RID: 1804 RVA: 0x0001F3A7 File Offset: 0x0001D5A7
	public bool debugMessages { get; private set; }

	// Token: 0x0600070D RID: 1805 RVA: 0x0001F3B0 File Offset: 0x0001D5B0
	private void Update()
	{
		this._isHoldingGun.value = this._currentWeapon.value != null;
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			if (this._currentWeapon.value != null)
			{
				this._currentWeapon.value.ReleaseTrigger();
			}
			return;
		}
		if (this._isFacingForwards.value)
		{
			Transform transform = base.transform;
			Vector3 localEulerAngles = base.transform.localEulerAngles;
			float? num = new float?(0f);
			transform.localEulerAngles = localEulerAngles.Copy(null, num, null);
			Transform heldWeaponTransform = this._heldWeaponTransform;
			Vector3 localScale = this._heldWeaponTransform.localScale;
			num = new float?((float)1);
			heldWeaponTransform.localScale = localScale.Copy(null, num, null);
		}
		else
		{
			Transform transform2 = base.transform;
			Vector3 localEulerAngles2 = base.transform.localEulerAngles;
			float? num = new float?((float)180);
			transform2.localEulerAngles = localEulerAngles2.Copy(null, num, null);
			Transform heldWeaponTransform2 = this._heldWeaponTransform;
			Vector3 localScale2 = this._heldWeaponTransform.localScale;
			num = new float?((float)(-1));
			heldWeaponTransform2.localScale = localScale2.Copy(null, num, null);
		}
		this.AimWeaponAtCursor();
		this.HandleShootingInput();
		this.HandleReloadInput();
		if (this._fireBufferTimeRemaining > 0f)
		{
			this._fireBufferTimeRemaining -= Time.deltaTime;
		}
		this.HandleAutomaticReload();
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x0001F554 File Offset: 0x0001D754
	private void AimWeaponAtCursor()
	{
		if (this._currentWeapon.value == null)
		{
			return;
		}
		Vector2 vector = this._rotationOriginTransform.DirTo(this._input.aimPosition);
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this._rotationOriginTransform.rotation = Quaternion.Euler(0f, 0f, num);
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x0001F5C0 File Offset: 0x0001D7C0
	private void HandleShootingInput()
	{
		if (this._currentWeapon.value == null)
		{
			return;
		}
		if (this._currentWeapon.value.isAutomatic)
		{
			if (this._input.fireHold)
			{
				this._fireBufferTimeRemaining = 0.001f;
			}
		}
		else if (this._input.fire)
		{
			this._fireBufferTimeRemaining = this._fireBufferDuration;
		}
		if (this._fireBufferTimeRemaining <= 0f)
		{
			this._currentWeapon.value.ReleaseTrigger();
			return;
		}
		if (Timing.IsRunning(this._reloadHandle) && this._currentWeapon.value.currentAmmo.value > 0f)
		{
			Timing.KillCoroutines(this._reloadHandle);
			this._isReloading.value = false;
			Event<Void> onReloadCancelled = this._OnReloadCancelled;
			if (onReloadCancelled != null)
			{
				onReloadCancelled.Invoke();
			}
			this.Log("Reload cancelled.", "HandleShootingInput");
		}
		if (this._currentWeapon.value.PullTrigger())
		{
			this._fireBufferTimeRemaining = 0f;
			Event<Void> onFire = this._OnFire;
			if (onFire == null)
			{
				return;
			}
			onFire.Invoke();
		}
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x0001F6D4 File Offset: 0x0001D8D4
	private void HandleReloadInput()
	{
		if (this._currentWeapon.value == null)
		{
			return;
		}
		if (this._input.reload && this._currentWeapon.value.canReload && !Timing.IsRunning(this._reloadHandle))
		{
			this._reloadHandle = Timing.RunCoroutine(this.ReloadCoroutine().CancelWith(base.gameObject));
		}
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x0001F740 File Offset: 0x0001D940
	private void HandleAutomaticReload()
	{
		if (this._automaticReload && this._currentWeapon.value != null && this._currentWeapon.value.currentAmmo.value == 0f && this._currentWeapon.value.canReload)
		{
			bool flag = Timing.IsRunning(this._reloadHandle);
			if (!Timing.IsRunning(this._reloadHandle))
			{
				this._reloadHandle = Timing.RunCoroutine(this.ReloadCoroutine().CancelWith(base.gameObject));
				this.Log("Automatic reload started. Was the coroutine running before? Answer: " + flag.ToString() + ", Is the coroutine running now? Answer: " + Timing.IsRunning(this._reloadHandle).ToString(), "HandleAutomaticReload");
			}
		}
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x0001F805 File Offset: 0x0001DA05
	private IEnumerator<float> ReloadCoroutine()
	{
		this.Log(string.Format("Reload started. {0}s", this._currentWeapon.value.reloadTime.value), "ReloadCoroutine");
		this._isReloading.value = true;
		Event<Void> onReloadStarted = this._OnReloadStarted;
		if (onReloadStarted != null)
		{
			onReloadStarted.Invoke();
		}
		this._currentWeapon.value.ReleaseTrigger();
		this._currentWeapon.value.StartReload();
		try
		{
			for (;;)
			{
				Event<Void> onReloadSegmentStarted = this._OnReloadSegmentStarted;
				if (onReloadSegmentStarted != null)
				{
					onReloadSegmentStarted.Invoke();
				}
				for (float elapsedTime = 0f; elapsedTime < this._currentWeapon.value.reloadTime.value; elapsedTime += Time.deltaTime)
				{
					if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
					{
						goto Block_7;
					}
					this._reloadProgress.runtimeSO.value = elapsedTime / this._currentWeapon.value.reloadTime.value;
					yield return float.NegativeInfinity;
				}
				this._currentWeapon.value.TryReload();
				yield return float.NegativeInfinity;
				if (!this._currentWeapon.value.canReload)
				{
					goto Block_10;
				}
			}
			Block_7:
			Event<Void> onReloadCancelled = this._OnReloadCancelled;
			if (onReloadCancelled != null)
			{
				onReloadCancelled.Invoke();
			}
			yield break;
			Block_10:;
		}
		finally
		{
			this._isReloading.value = false;
		}
		Event<Void> onReloadCompleted = this._OnReloadCompleted;
		if (onReloadCompleted != null)
		{
			onReloadCompleted.Invoke();
		}
		this.Log("Reload completed.", "ReloadCoroutine");
		yield break;
		yield break;
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x0001F814 File Offset: 0x0001DA14
	public void CancelReloads()
	{
		this.Log("Cancelling reloads due to weapon switch or disable.", "CancelReloads");
		if (Timing.IsRunning(this._reloadHandle))
		{
			this._isReloading.value = false;
			Timing.KillCoroutines(this._reloadHandle);
			Event<Void> onReloadCancelled = this._OnReloadCancelled;
			if (onReloadCancelled != null)
			{
				onReloadCancelled.Invoke();
			}
			this.Log("Reload cancelled due to weapon switch.", "CancelReloads");
		}
	}

	// Token: 0x04000602 RID: 1538
	[SerializeField]
	private bool _automaticReload;

	// Token: 0x04000603 RID: 1539
	[SerializeField]
	private float _fireBufferDuration = 0.1f;

	// Token: 0x04000604 RID: 1540
	[SerializeField]
	private Transform _rotationOriginTransform;

	// Token: 0x04000605 RID: 1541
	[SerializeField]
	private Transform _heldWeaponTransform;

	// Token: 0x04000606 RID: 1542
	[SerializeField]
	private InputSO _input;

	// Token: 0x04000607 RID: 1543
	[SerializeField]
	private FloatGONew _reloadProgress;

	// Token: 0x04000608 RID: 1544
	[SerializeField]
	private BoolGO _isReloading;

	// Token: 0x04000609 RID: 1545
	[SerializeField]
	private Event<Void> _OnReloadStarted;

	// Token: 0x0400060A RID: 1546
	[SerializeField]
	private Event<Void> _OnReloadSegmentStarted;

	// Token: 0x0400060B RID: 1547
	[SerializeField]
	private Event<Void> _OnReloadCancelled;

	// Token: 0x0400060C RID: 1548
	[SerializeField]
	private Event<Void> _OnReloadCompleted;

	// Token: 0x0400060D RID: 1549
	[SerializeField]
	private Event<Void> _OnFire;

	// Token: 0x0400060E RID: 1550
	[SerializeField]
	private BoolGO _isFacingForwards;

	// Token: 0x0400060F RID: 1551
	[SerializeField]
	private RuntimeListSO<Weapon> _weapons;

	// Token: 0x04000610 RID: 1552
	[SerializeField]
	private BoolGO _isHoldingGun;

	// Token: 0x04000611 RID: 1553
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x04000612 RID: 1554
	[SerializeField]
	private List<BoolRef> _blockers;

	// Token: 0x04000614 RID: 1556
	private CoroutineHandle _reloadHandle;

	// Token: 0x04000615 RID: 1557
	private float _fireBufferTimeRemaining;
}
