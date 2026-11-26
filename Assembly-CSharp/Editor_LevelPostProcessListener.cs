using System;
using ExtEvents;
using UnityEngine;

// Token: 0x02000158 RID: 344
public class Editor_LevelPostProcessListener : MonoBehaviour
{
	// Token: 0x06000940 RID: 2368 RVA: 0x00025F1A File Offset: 0x0002411A
	public void Invoke()
	{
		ExtEvent response = this._response;
		if (response == null)
		{
			return;
		}
		response.Invoke();
	}

	// Token: 0x040007B2 RID: 1970
	[SerializeField]
	private ExtEvent _response;
}
