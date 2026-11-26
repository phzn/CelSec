using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000041 RID: 65
public class OnCollisionStay2DRelay : MonoBehaviour, ILoggable
{
	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060001EB RID: 491 RVA: 0x0000A3E4 File Offset: 0x000085E4
	// (set) Token: 0x060001EC RID: 492 RVA: 0x0000A3EC File Offset: 0x000085EC
	public bool debugMessages { get; private set; }

	// Token: 0x060001ED RID: 493 RVA: 0x0000A3F5 File Offset: 0x000085F5
	private void OnCollisionStay2D(Collision2D collision)
	{
		this.Log(collision.gameObject.name, "OnCollisionStay2D");
		Event<Collision2D> @event = this.onCollisionStay;
		if (@event == null)
		{
			return;
		}
		@event.Invoke(collision);
	}

	// Token: 0x040001E2 RID: 482
	[SerializeField]
	private Event<Collision2D> onCollisionStay;
}
