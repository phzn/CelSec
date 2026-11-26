using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000019 RID: 25
public static class ApplicationUtils
{
	// Token: 0x06000095 RID: 149 RVA: 0x00004A88 File Offset: 0x00002C88
	public static void RestartGame()
	{
		Process.Start(Application.dataPath.Replace("_Data", ".exe"));
		Application.Quit();
	}
}
