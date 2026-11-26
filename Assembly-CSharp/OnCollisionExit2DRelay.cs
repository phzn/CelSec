using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000040 RID: 64
public class OnCollisionExit2DRelay : MonoBehaviour, ILoggable
{
	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000A3A2 File Offset: 0x000085A2
	// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000A3AA File Offset: 0x000085AA
	public bool debugMessages { get; private set; }

	// Token: 0x060001E9 RID: 489 RVA: 0x0000A3B3 File Offset: 0x000085B3
	private void OnCollisionExit2D(Collision2D collision)
	{
		this.Log(collision.gameObject.name, "OnCollisionExit2D");
		Event<Collision2D> @event = this.onCollisionExit;
		if (@event == null)
		{
			return;
		}
		@event.Invoke(collision);
	}

	// Token: 0x040001E0 RID: 480
	[SerializeField]
	private Event<Collision2D> onCollisionExit;
}
