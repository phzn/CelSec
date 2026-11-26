using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000044 RID: 68
public class OnTriggerStay2DRelay : MonoBehaviour, ILoggable
{
	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000A4A0 File Offset: 0x000086A0
	// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000A4A8 File Offset: 0x000086A8
	public bool debugMessages { get; private set; }

	// Token: 0x060001F9 RID: 505 RVA: 0x0000A4B1 File Offset: 0x000086B1
	private void OnTriggerStay2D(Collider2D other)
	{
		this.Log(other.name, "OnTriggerStay2D");
		Event<Collider2D> @event = this.onTriggerStay;
		if (@event == null)
		{
			return;
		}
		@event.Invoke(other);
	}

	// Token: 0x040001E8 RID: 488
	[SerializeField]
	private Event<Collider2D> onTriggerStay;
}
