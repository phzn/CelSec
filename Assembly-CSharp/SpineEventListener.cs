using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000114 RID: 276
public class SpineEventListener : MonoBehaviour
{
	// Token: 0x06000787 RID: 1927 RVA: 0x00020AF0 File Offset: 0x0001ECF0
	private void OnValidate()
	{
		if (this._spineEventHandler == null)
		{
			this._spineEventHandler = base.GetComponentInParent<SpineEventHandler>(true);
		}
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x00020B0D File Offset: 0x0001ED0D
	private void OnEnable()
	{
		this._spineEventHandler.OnEvent += this.InvokeIfMatching;
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x00020B26 File Offset: 0x0001ED26
	private void OnDisable()
	{
		this._spineEventHandler.OnEvent -= this.InvokeIfMatching;
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x00020B3F File Offset: 0x0001ED3F
	private void InvokeIfMatching(string parameter)
	{
		if (parameter == this._spineEventName)
		{
			Event<Void> eventToInvoke = this._eventToInvoke;
			if (eventToInvoke == null)
			{
				return;
			}
			eventToInvoke.Invoke();
		}
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x00020B5F File Offset: 0x0001ED5F
	private void GetParentSpineEventHandler()
	{
		this._spineEventHandler = base.GetComponentInParent<SpineEventHandler>(true);
	}

	// Token: 0x04000660 RID: 1632
	[SerializeField]
	private string _spineEventName;

	// Token: 0x04000661 RID: 1633
	[SerializeField]
	private SpineEventHandler _spineEventHandler;

	// Token: 0x04000662 RID: 1634
	[SerializeField]
	private Event<Void> _eventToInvoke;
}
