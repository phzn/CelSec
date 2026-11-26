using System;
using UnityEngine;

// Token: 0x0200007B RID: 123
public class GalleryCursorManager : MonoBehaviour
{
	// Token: 0x060003B8 RID: 952 RVA: 0x00012925 File Offset: 0x00010B25
	private void Start()
	{
		Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
	}
}
