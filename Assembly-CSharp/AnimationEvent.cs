using System;
using ExtEvents;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class AnimationEvent : MonoBehaviour
{
	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000083 RID: 131 RVA: 0x00004788 File Offset: 0x00002988
	// (set) Token: 0x06000084 RID: 132 RVA: 0x00004790 File Offset: 0x00002990
	public string eventName { get; private set; }

	// Token: 0x06000085 RID: 133 RVA: 0x00004799 File Offset: 0x00002999
	public void Invoke()
	{
		ExtEvent @event = this._event;
		if (@event == null)
		{
			return;
		}
		@event.Invoke();
	}

	// Token: 0x040000B2 RID: 178
	[SerializeField]
	private ExtEvent _event;
}
