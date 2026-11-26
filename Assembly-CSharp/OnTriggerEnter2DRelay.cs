using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000042 RID: 66
public class OnTriggerEnter2DRelay : MonoBehaviour, ILoggable
{
	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060001EF RID: 495 RVA: 0x0000A426 File Offset: 0x00008626
	// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000A42E File Offset: 0x0000862E
	public bool debugMessages { get; private set; }

	// Token: 0x060001F1 RID: 497 RVA: 0x0000A437 File Offset: 0x00008637
	private void OnTriggerEnter2D(Collider2D other)
	{
		this.Log(other.name, "OnTriggerEnter2D");
		Event<Collider2D> @event = this.onTriggerEnter;
		if (@event == null)
		{
			return;
		}
		@event.Invoke(other);
	}

	// Token: 0x040001E4 RID: 484
	[SerializeField]
	private Event<Collider2D> onTriggerEnter;
}
