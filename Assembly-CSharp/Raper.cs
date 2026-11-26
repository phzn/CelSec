using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000E4 RID: 228
[RequireComponent(typeof(Collider2D))]
public class Raper : MonoBehaviour, ILoggable
{
	// Token: 0x1700010E RID: 270
	// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001CD8B File Offset: 0x0001AF8B
	// (set) Token: 0x0600067F RID: 1663 RVA: 0x0001CD93 File Offset: 0x0001AF93
	public bool requiresVictimTeleportOnRape { get; private set; }

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001CD9C File Offset: 0x0001AF9C
	// (set) Token: 0x06000681 RID: 1665 RVA: 0x0001CDA4 File Offset: 0x0001AFA4
	public Event<Entity> OnRapeStart { get; private set; }

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001CDAD File Offset: 0x0001AFAD
	// (set) Token: 0x06000683 RID: 1667 RVA: 0x0001CDB5 File Offset: 0x0001AFB5
	public Event<Entity> OnRapeStop { get; private set; }

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001CDBE File Offset: 0x0001AFBE
	// (set) Token: 0x06000685 RID: 1669 RVA: 0x0001CDC6 File Offset: 0x0001AFC6
	public bool debugMessages { get; private set; }

	// Token: 0x06000686 RID: 1670 RVA: 0x0001CDCF File Offset: 0x0001AFCF
	private void Awake()
	{
		this._collider = base.GetComponent<Collider2D>();
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0001CDE0 File Offset: 0x0001AFE0
	private void Update()
	{
		bool flag = this.DistanceTo(this._playerPosition.value) <= 2f;
		this._collider.enabled = flag;
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0001CE18 File Offset: 0x0001B018
	private void OnTriggerStay2D(Collider2D collider)
	{
		Rapeable rapeable;
		if (collider.TryGetComponent<Rapeable>(out rapeable))
		{
			this.Log("Collided with rapeComponent", "OnTriggerStay2D");
			List<Damageable> list;
			bool flag;
			if (this.Entity().TryGetAll<Damageable>(out list))
			{
				flag = list.All<Damageable>((Damageable x) => x.healthCurrent.value <= 0f);
			}
			else
			{
				flag = false;
			}
			if (flag)
			{
				return;
			}
			if (rapeable.TryRape(this))
			{
				this.Log("Rape successfully started", "OnTriggerStay2D");
				this._isRaping.value = true;
				this._currentVictm = rapeable;
				Event<Entity> onRapeStart = this.OnRapeStart;
				if (onRapeStart != null)
				{
					onRapeStart.Invoke(this.Entity());
				}
				rapeable.OnRapeStop.Register(new Action<Entity>(this.InvokeOnRapeStop));
			}
		}
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x0001CED8 File Offset: 0x0001B0D8
	private void InvokeOnRapeStop(Entity _)
	{
		this.Log("Rape stopped", "InvokeOnRapeStop");
		this._isRaping.value = false;
		this._currentVictm.OnRapeStop.Unregister(new Action<Entity>(this.InvokeOnRapeStop));
		this._currentVictm = null;
		Event<Entity> onRapeStop = this.OnRapeStop;
		if (onRapeStop == null)
		{
			return;
		}
		onRapeStop.Invoke(this.Entity());
	}

	// Token: 0x04000578 RID: 1400
	[SerializeField]
	private BoolRef _isRaping;

	// Token: 0x04000579 RID: 1401
	[SerializeField]
	private Vector2SO _playerPosition;

	// Token: 0x0400057D RID: 1405
	private Collider2D _collider;

	// Token: 0x0400057E RID: 1406
	private Rapeable _currentVictm;
}
