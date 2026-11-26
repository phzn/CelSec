using System;
using System.Collections.Generic;
using System.Linq;
using ExtEvents;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000BC RID: 188
public class OnPlayerEnterExit : MonoBehaviour, ILoggable
{
	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001978B File Offset: 0x0001798B
	// (set) Token: 0x06000590 RID: 1424 RVA: 0x00019793 File Offset: 0x00017993
	public bool debugMessages { get; private set; }

	// Token: 0x06000591 RID: 1425 RVA: 0x0001979C File Offset: 0x0001799C
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			return;
		}
		Entity entity;
		if (other.TryGetComponent<Entity>(out entity) && entity.id.value == "Player")
		{
			this.Log(base.name, "OnTriggerEnter2D");
			Event<Void> onPlayerEnter = this._onPlayerEnter;
			if (onPlayerEnter != null)
			{
				onPlayerEnter.Invoke();
			}
			ExtEvent onPlayerEnter2 = this._OnPlayerEnter;
			if (onPlayerEnter2 == null)
			{
				return;
			}
			onPlayerEnter2.Invoke();
		}
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x0001982C File Offset: 0x00017A2C
	private void OnTriggerExit2D(Collider2D other)
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			return;
		}
		Entity entity;
		if (other.TryGetComponent<Entity>(out entity) && entity.id.value == "Player")
		{
			this.Log(base.name, "OnTriggerExit2D");
			Event<Void> onPlayerExit = this._onPlayerExit;
			if (onPlayerExit != null)
			{
				onPlayerExit.Invoke();
			}
			ExtEvent onPlayerExit2 = this._OnPlayerExit;
			if (onPlayerExit2 == null)
			{
				return;
			}
			onPlayerExit2.Invoke();
		}
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x000198BC File Offset: 0x00017ABC
	private void OnTriggerStay2D(Collider2D collision)
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			return;
		}
		Entity entity;
		if (collision.TryGetComponent<Entity>(out entity) && entity.id.value == "Player")
		{
			this.Log(base.name, "OnTriggerStay2D");
			ExtEvent onPlayerStay = this._OnPlayerStay;
			if (onPlayerStay != null)
			{
				onPlayerStay.Invoke();
			}
			Event<Void> onPlayerStay2 = this._onPlayerStay;
			if (onPlayerStay2 == null)
			{
				return;
			}
			onPlayerStay2.Invoke();
		}
	}

	// Token: 0x040004A2 RID: 1186
	[SerializeField]
	private ExtEvent _OnPlayerEnter;

	// Token: 0x040004A3 RID: 1187
	[SerializeField]
	private ExtEvent _OnPlayerExit;

	// Token: 0x040004A4 RID: 1188
	[SerializeField]
	private ExtEvent _OnPlayerStay;

	// Token: 0x040004A5 RID: 1189
	[SerializeField]
	private Event<Void> _onPlayerEnter;

	// Token: 0x040004A6 RID: 1190
	[SerializeField]
	private Event<Void> _onPlayerExit;

	// Token: 0x040004A7 RID: 1191
	[SerializeField]
	private Event<Void> _onPlayerStay;

	// Token: 0x040004A8 RID: 1192
	[SerializeField]
	private List<BoolRef> _blockers = new List<BoolRef>();
}
