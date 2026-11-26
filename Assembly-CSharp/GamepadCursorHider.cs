using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200007E RID: 126
public class GamepadCursorHider : MonoBehaviour
{
	// Token: 0x060003C3 RID: 963 RVA: 0x00012AFE File Offset: 0x00010CFE
	private void Update()
	{
		Cursor.visible = !this._isGamepadMode.value;
	}

	// Token: 0x04000345 RID: 837
	[SerializeField]
	private BoolRef _isGamepadMode;
}
