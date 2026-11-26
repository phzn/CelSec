using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000043 RID: 67
public class OnTriggerExit2DRelay : MonoBehaviour, ILoggable
{
	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000A463 File Offset: 0x00008663
	// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000A46B File Offset: 0x0000866B
	public bool debugMessages { get; private set; }

	// Token: 0x060001F5 RID: 501 RVA: 0x0000A474 File Offset: 0x00008674
	private void OnTriggerExit2D(Collider2D other)
	{
		this.Log(other.name, "OnTriggerExit2D");
		Event<Collider2D> @event = this.onTriggerExit;
		if (@event == null)
		{
			return;
		}
		@event.Invoke(other);
	}

	// Token: 0x040001E6 RID: 486
	[SerializeField]
	private Event<Collider2D> onTriggerExit;
}
