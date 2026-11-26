using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200003F RID: 63
public class OnCollisionEnter2DRelay : MonoBehaviour, ILoggable
{
	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000A360 File Offset: 0x00008560
	// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000A368 File Offset: 0x00008568
	public bool debugMessages { get; private set; }

	// Token: 0x060001E5 RID: 485 RVA: 0x0000A371 File Offset: 0x00008571
	private void OnCollisionEnter2D(Collision2D collision)
	{
		this.Log(collision.gameObject.name, "OnCollisionEnter2D");
		Event<Collision2D> @event = this.onCollisionEnter;
		if (@event == null)
		{
			return;
		}
		@event.Invoke(collision);
	}

	// Token: 0x040001DE RID: 478
	[SerializeField]
	private Event<Collision2D> onCollisionEnter;
}
