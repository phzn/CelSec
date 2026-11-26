using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000C9 RID: 201
public class Pickupable : MonoBehaviour, ILoggable
{
	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00019F0E File Offset: 0x0001810E
	// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00019F16 File Offset: 0x00018116
	public bool debugMessages { get; private set; }

	// Token: 0x060005D7 RID: 1495 RVA: 0x00019F1F File Offset: 0x0001811F
	public void PickUp(Entity pickuper)
	{
		this.Log((pickuper != null) ? pickuper.ToString() : null, "PickUp");
		Event<Entity> onPickedUp = this.OnPickedUp;
		if (onPickedUp == null)
		{
			return;
		}
		onPickedUp.Invoke(pickuper);
	}

	// Token: 0x040004CD RID: 1229
	[SerializeField]
	private Event<Entity> OnPickedUp;
}
