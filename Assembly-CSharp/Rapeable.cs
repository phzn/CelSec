using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000E3 RID: 227
public class Rapeable : MonoBehaviour, ILoggable
{
	// Token: 0x17000102 RID: 258
	// (get) Token: 0x06000660 RID: 1632 RVA: 0x0001C6E3 File Offset: 0x0001A8E3
	// (set) Token: 0x06000661 RID: 1633 RVA: 0x0001C6EB File Offset: 0x0001A8EB
	public Event<Entity> OnRapeStart { get; private set; }

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x06000662 RID: 1634 RVA: 0x0001C6F4 File Offset: 0x0001A8F4
	// (set) Token: 0x06000663 RID: 1635 RVA: 0x0001C6FC File Offset: 0x0001A8FC
	public Event<Entity> OnRapeSexStart { get; private set; }

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06000664 RID: 1636 RVA: 0x0001C705 File Offset: 0x0001A905
	// (set) Token: 0x06000665 RID: 1637 RVA: 0x0001C70D File Offset: 0x0001A90D
	public Event<Entity> OnRapeStop { get; private set; }

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001C716 File Offset: 0x0001A916
	// (set) Token: 0x06000667 RID: 1639 RVA: 0x0001C71E File Offset: 0x0001A91E
	public Event<Entity> OnRapeStartResist { get; private set; }

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x06000668 RID: 1640 RVA: 0x0001C727 File Offset: 0x0001A927
	// (set) Token: 0x06000669 RID: 1641 RVA: 0x0001C72F File Offset: 0x0001A92F
	public Event<Entity> OnRapeStartAccept { get; private set; }

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x0600066A RID: 1642 RVA: 0x0001C738 File Offset: 0x0001A938
	// (set) Token: 0x0600066B RID: 1643 RVA: 0x0001C740 File Offset: 0x0001A940
	public Event<Entity> OnRapeFinished { get; private set; }

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x0600066C RID: 1644 RVA: 0x0001C749 File Offset: 0x0001A949
	// (set) Token: 0x0600066D RID: 1645 RVA: 0x0001C751 File Offset: 0x0001A951
	public Event<Entity> OnBreakFree { get; private set; }

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x0600066E RID: 1646 RVA: 0x0001C75A File Offset: 0x0001A95A
	// (set) Token: 0x0600066F RID: 1647 RVA: 0x0001C762 File Offset: 0x0001A962
	public bool debugMessages { get; private set; }

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001C76B File Offset: 0x0001A96B
	public bool IsCaptured
	{
		get
		{
			return this._isBeingRaped.value;
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x06000671 RID: 1649 RVA: 0x0001C778 File Offset: 0x0001A978
	public bool canBeRaped
	{
		get
		{
			return (this._noGrab == null || !this._noGrab.value) && !this._isHavingSex.value && !this._isBeingRaped.value && !this._isBirthing.value && !this._isTeleporting.value && this._remainingIFrameTime <= 0f;
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x06000672 RID: 1650 RVA: 0x0001C7E0 File Offset: 0x0001A9E0
	private bool ableToResistRapeStart
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x06000673 RID: 1651 RVA: 0x0001C7E3 File Offset: 0x0001A9E3
	private bool ableToResistSex
	{
		get
		{
			return this._horniness.value < 80f && !this._isMindBroken.value;
		}
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x0001C807 File Offset: 0x0001AA07
	private void OnEnable()
	{
		this._isBeingRaped.value = false;
		this._struggleComponent.OnStruggleStop.Register(new Action<StruggleComponent.Result>(this.BreakFreeIfBeingRapedAndStruggleWon));
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0001C831 File Offset: 0x0001AA31
	private void OnDisable()
	{
		this._struggleComponent.OnStruggleStop.Unregister(new Action<StruggleComponent.Result>(this.BreakFreeIfBeingRapedAndStruggleWon));
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x0001C850 File Offset: 0x0001AA50
	private void Update()
	{
		this._remainingIFrameTime -= Time.deltaTime;
		this._isIframed.value = this._remainingIFrameTime > 0f;
		if (this._isBeingRaped.value && this._currentRaper.value != null)
		{
			this._currentRaper.value.Entity().position = this.Entity().position;
		}
	}

	// Token: 0x06000677 RID: 1655 RVA: 0x0001C8C8 File Offset: 0x0001AAC8
	public bool TryRape(Raper raper)
	{
		this.Log(string.Format("'{0}' is trying to rape '{1}'", raper.Entity(), this.Entity()), "TryRape");
		if (!this.canBeRaped)
		{
			this.Log(string.Format("'{0}' can't be raped, aborting", this.Entity()), "TryRape");
			return false;
		}
		this.Log(string.Format("'{0}' is successfully raping '{1}'", raper.Entity(), this.Entity()), "TryRape");
		this._raper = raper;
		this._isBeingRaped.value = true;
		this._currentRaper.value = raper;
		if (this.ableToResistRapeStart)
		{
			this.Log(string.Format("'{0}' can resist rape start, starting struggle", this.Entity()), "TryRape");
			this._struggleComponent.Struggle(true, delegate(StruggleComponent.Result result)
			{
				if (result == StruggleComponent.Result.OnLost)
				{
					this.StartRapeSex(raper);
				}
			}, 1f);
			Event<Entity> onRapeStartResist = this.OnRapeStartResist;
			if (onRapeStartResist != null)
			{
				onRapeStartResist.Invoke(raper.Entity());
			}
		}
		else
		{
			this.Log(string.Format("'{0}' can't resist rape start, starting sex", this.Entity()), "TryRape");
			this.StartRapeSex(raper);
			Event<Entity> onRapeStartAccept = this.OnRapeStartAccept;
			if (onRapeStartAccept != null)
			{
				onRapeStartAccept.Invoke(raper.Entity());
			}
		}
		Event<Entity> onRapeStart = this.OnRapeStart;
		if (onRapeStart != null)
		{
			onRapeStart.Invoke(raper.Entity());
		}
		return true;
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x0001CA44 File Offset: 0x0001AC44
	private void StartRapeSex(Raper raper)
	{
		this.Log(string.Format("'{0}' is starting rape sex with '{1}'", this.Entity(), raper.Entity()), "StartRapeSex");
		if (raper.requiresVictimTeleportOnRape)
		{
			this.Entity().position = raper.Entity().position;
		}
		if (this.ableToResistSex)
		{
			this.Log(string.Format("'{0}' can resist sex, starting struggle", this.Entity()), "StartRapeSex");
			this._struggleComponent.Struggle(false, null, 1f);
		}
		Event<Entity> onRapeSexStart = this.OnRapeSexStart;
		if (onRapeSexStart == null)
		{
			return;
		}
		onRapeSexStart.Invoke(raper.Entity());
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x0001CADC File Offset: 0x0001ACDC
	private void BreakFreeIfBeingRapedAndStruggleWon(StruggleComponent.Result result)
	{
		if (result != StruggleComponent.Result.OnWon)
		{
			return;
		}
		this.Log(string.Format("'{0}' is trying to break free", this.Entity()), "BreakFreeIfBeingRapedAndStruggleWon");
		if (!this._isBeingRaped.value)
		{
			this.Log(string.Format("'{0}' is not being raped, aborting break free", this.Entity()), "BreakFreeIfBeingRapedAndStruggleWon");
			return;
		}
		Raper raperBrokenFreeFrom = this._raper;
		if (!this._idsOfEntitiesNotToDestroyOnStruggleFree.Any<StringSO>((StringSO id) => id == raperBrokenFreeFrom.Entity().id))
		{
			Entity entity = raperBrokenFreeFrom.Entity();
			Damageable damageable = ((entity != null) ? entity.GetAllNullable<Damageable>().FirstOrDefault<Damageable>() : null);
			if (damageable)
			{
				if (damageable.healthCurrent.value - (float)((int)this._struggleDamage.finalValue) > 0f)
				{
					damageable.ChangeHealth(-(int)this._struggleDamage.finalValue, null, false);
					this._struggleComponent.Struggle(false, null, 1f);
					return;
				}
				this.StopRape();
				Event<Entity> onBreakFree = this.OnBreakFree;
				if (onBreakFree != null)
				{
					onBreakFree.Invoke(raperBrokenFreeFrom.Entity());
				}
				damageable.Kill();
			}
			return;
		}
		this.StopRape();
		Event<Entity> onBreakFree2 = this.OnBreakFree;
		if (onBreakFree2 == null)
		{
			return;
		}
		onBreakFree2.Invoke(raperBrokenFreeFrom.Entity());
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x0001CC14 File Offset: 0x0001AE14
	public void StopRape()
	{
		this.Log(string.Format("'{0}' is trying to stop rape", this.Entity()), "StopRape");
		if (!this._isBeingRaped.value)
		{
			this.Log(string.Format("'{0}' is not being raped, aborting rape stop", this.Entity()), "StopRape");
			return;
		}
		this.Log(string.Format("'{0}' successfully stopped rape", this.Entity()), "StopRape");
		Raper raper = this._raper;
		this._raper = null;
		this._isBeingRaped.value = false;
		this._currentRaper.value = null;
		Event<Entity> onRapeStop = this.OnRapeStop;
		if (onRapeStop != null)
		{
			onRapeStop.Invoke(raper.Entity());
		}
		this._remainingIFrameTime = this._iFrameTime;
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0001CCCC File Offset: 0x0001AECC
	public void FinishRape()
	{
		Raper value = this._currentRaper.value;
		Entity entity = ((value != null) ? value.Entity() : null);
		bool flag = entity != null && (entity.id.value == "MaggotSmall" || entity.id.value == "SlimeSmall");
		if (this._noReleaseAfterH.value && entity != null && !flag)
		{
			Event<Entity> onRapeSexStart = this.OnRapeSexStart;
			if (onRapeSexStart == null)
			{
				return;
			}
			onRapeSexStart.Invoke(entity);
			return;
		}
		else
		{
			this.StopRape();
			Event<Entity> onRapeFinished = this.OnRapeFinished;
			if (onRapeFinished == null)
			{
				return;
			}
			onRapeFinished.Invoke(entity);
			return;
		}
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x0001CD6F File Offset: 0x0001AF6F
	public void SetIFrameTime(float time)
	{
		this._remainingIFrameTime = time;
	}

	// Token: 0x0400055E RID: 1374
	[SerializeField]
	private Attribute _struggleDamage;

	// Token: 0x0400055F RID: 1375
	[SerializeField]
	private FloatRef _horniness;

	// Token: 0x04000560 RID: 1376
	[SerializeField]
	private BoolRef _isBeingRaped;

	// Token: 0x04000561 RID: 1377
	[SerializeField]
	private BoolRef _isHavingSex;

	// Token: 0x04000562 RID: 1378
	[SerializeField]
	private BoolRef _isKnockedDown;

	// Token: 0x04000563 RID: 1379
	[SerializeField]
	private BoolRef _isBirthing;

	// Token: 0x04000564 RID: 1380
	[SerializeField]
	private BoolRef _isMindBroken;

	// Token: 0x04000565 RID: 1381
	[SerializeField]
	private BoolRef _isIframed;

	// Token: 0x04000566 RID: 1382
	[SerializeField]
	private BoolRef _isTeleporting;

	// Token: 0x04000567 RID: 1383
	[SerializeField]
	private BoolRef _noReleaseAfterH;

	// Token: 0x04000568 RID: 1384
	[SerializeField]
	private BoolRef _noGrab;

	// Token: 0x04000569 RID: 1385
	[SerializeField]
	private ReferenceSO<Raper> _currentRaper;

	// Token: 0x0400056A RID: 1386
	[SerializeField]
	private float _iFrameTime = 1f;

	// Token: 0x0400056B RID: 1387
	[SerializeField]
	private List<StringSO> _idsOfEntitiesNotToDestroyOnStruggleFree;

	// Token: 0x0400056C RID: 1388
	[Space]
	[SerializeField]
	private StruggleComponent _struggleComponent;

	// Token: 0x04000575 RID: 1397
	private float _remainingIFrameTime;

	// Token: 0x04000576 RID: 1398
	private Raper _raper;
}
