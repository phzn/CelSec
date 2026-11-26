using System;
using UnityEngine;

// Token: 0x02000018 RID: 24
public class ApplicationStateManager : MonoBehaviour
{
	// Token: 0x06000093 RID: 147 RVA: 0x00004A78 File Offset: 0x00002C78
	private void OnApplicationQuit()
	{
		ApplicationStateManager.IsQuitting = true;
	}

	// Token: 0x040000B9 RID: 185
	public static bool IsQuitting;
}
