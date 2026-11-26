using System;
using UnityEngine;

// Token: 0x02000113 RID: 275
public class SpineEventHandler : MonoBehaviour
{
	// Token: 0x1400002B RID: 43
	// (add) Token: 0x06000783 RID: 1923 RVA: 0x00020A68 File Offset: 0x0001EC68
	// (remove) Token: 0x06000784 RID: 1924 RVA: 0x00020AA0 File Offset: 0x0001ECA0
	public event Action<string> OnEvent;

	// Token: 0x06000785 RID: 1925 RVA: 0x00020AD5 File Offset: 0x0001ECD5
	public void SpineEvent(string parameter)
	{
		Action<string> onEvent = this.OnEvent;
		if (onEvent == null)
		{
			return;
		}
		onEvent(parameter);
	}
}
