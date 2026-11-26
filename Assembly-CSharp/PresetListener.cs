using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000D6 RID: 214
public class PresetListener<T> : MonoBehaviour, ILoggable
{
	// Token: 0x170000FB RID: 251
	// (get) Token: 0x0600062E RID: 1582 RVA: 0x0001BC34 File Offset: 0x00019E34
	// (set) Token: 0x0600062F RID: 1583 RVA: 0x0001BC3C File Offset: 0x00019E3C
	public bool debugMessages { get; private set; }

	// Token: 0x06000630 RID: 1584 RVA: 0x0001BC45 File Offset: 0x00019E45
	public void OnEnable()
	{
		EventSO<T> eventSO = this._eventSO;
		if (eventSO != null)
		{
			eventSO.Register(new Action(this.OnEvent));
		}
		Event<T> @event = this._event;
		if (@event == null)
		{
			return;
		}
		@event.Register(new Action(this.OnEvent));
	}

	// Token: 0x06000631 RID: 1585 RVA: 0x0001BC82 File Offset: 0x00019E82
	public void OnDisable()
	{
		EventSO<T> eventSO = this._eventSO;
		if (eventSO != null)
		{
			eventSO.Unregister(new Action(this.OnEvent));
		}
		Event<T> @event = this._event;
		if (@event == null)
		{
			return;
		}
		@event.Unregister(new Action(this.OnEvent));
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x0001BCBF File Offset: 0x00019EBF
	protected virtual void OnEvent()
	{
	}

	// Token: 0x04000529 RID: 1321
	[SerializeField]
	protected Event<T> _event;

	// Token: 0x0400052A RID: 1322
	[SerializeField]
	protected EventSO<T> _eventSO;
}
