using System;
using ExtEvents;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class InputKeyListener : MonoBehaviour
{
	// Token: 0x0600049C RID: 1180 RVA: 0x00015EB0 File Offset: 0x000140B0
	private void Update()
	{
		if (!Input.anyKeyDown)
		{
			return;
		}
		if (this._ctrl && !Input.GetKey(KeyCode.LeftControl))
		{
			return;
		}
		if (this._shift && !Input.GetKey(KeyCode.LeftShift))
		{
			return;
		}
		if (this._alt && !Input.GetKey(KeyCode.LeftAlt))
		{
			return;
		}
		if (Input.GetKeyDown(this._targetKey))
		{
			this._onPressed.Invoke();
		}
	}

	// Token: 0x040003DB RID: 987
	[SerializeField]
	private KeyCode _targetKey;

	// Token: 0x040003DC RID: 988
	[SerializeField]
	private bool _ctrl;

	// Token: 0x040003DD RID: 989
	[SerializeField]
	private bool _shift;

	// Token: 0x040003DE RID: 990
	[SerializeField]
	private bool _alt;

	// Token: 0x040003DF RID: 991
	[SerializeField]
	private ExtEvent _onPressed;
}
