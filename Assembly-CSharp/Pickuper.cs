using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000CA RID: 202
public class Pickuper : MonoBehaviour, ILoggable
{
	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00019F51 File Offset: 0x00018151
	// (set) Token: 0x060005DA RID: 1498 RVA: 0x00019F59 File Offset: 0x00018159
	public bool debugMessages { get; private set; }

	// Token: 0x060005DB RID: 1499 RVA: 0x00019F64 File Offset: 0x00018164
	private void OnTriggerStay2D(Collider2D collision)
	{
		Pickupable componentInChildren = collision.GetComponentInChildren<Pickupable>();
		if (componentInChildren == null)
		{
			return;
		}
		if (this.DistanceTo(componentInChildren) > this._pickupRange)
		{
			this.Log("Pulling " + componentInChildren.name, "OnTriggerStay2D");
			componentInChildren.GetComponentInChildren<Rigidbody2D>().velocity = componentInChildren.DirTo(base.gameObject) * this._pullStrength;
			return;
		}
		this.Log("Picking up " + componentInChildren.name, "OnTriggerStay2D");
		componentInChildren.PickUp(this.Entity());
		Event<Pickupable> onPickupablePickedUp = this.OnPickupablePickedUp;
		if (onPickupablePickedUp == null)
		{
			return;
		}
		onPickupablePickedUp.Invoke(componentInChildren);
	}

	// Token: 0x040004CF RID: 1231
	[SerializeField]
	private Event<Pickupable> OnPickupablePickedUp;

	// Token: 0x040004D0 RID: 1232
	[SerializeField]
	private float _pickupRange = 0.1f;

	// Token: 0x040004D1 RID: 1233
	[SerializeField]
	private float _pullStrength = 1f;
}
