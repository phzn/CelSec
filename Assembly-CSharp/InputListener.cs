using System;
using System.Collections.Generic;
using System.Linq;
using ExtEvents;
using UnityEngine;
using UnityEngine.InputSystem;
using WorkflowSO;

// Token: 0x0200009C RID: 156
public class InputListener : MonoBehaviour
{
	// Token: 0x0600049E RID: 1182 RVA: 0x00015F24 File Offset: 0x00014124
	public void OnEnable()
	{
		if (this._debugMessages)
		{
			Debug.Log(base.name + ".OnEnable()", this);
		}
		this._input.action.actionMap.Enable();
		this._input.action.Enable();
		this._input.action.performed += this.TryInvoke;
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00015F90 File Offset: 0x00014190
	public void OnDisable()
	{
		if (this._debugMessages)
		{
			Debug.Log(base.name + ".OnDisable()", this);
		}
		this._input.action.performed -= this.TryInvoke;
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x00015FCC File Offset: 0x000141CC
	public void TryInvoke(InputAction.CallbackContext context)
	{
		if (this._blockers.Any<BoolSO>((BoolSO x) => x.value))
		{
			return;
		}
		if (this._debugMessages)
		{
			Debug.Log(string.Format("{0}.{1}({2})", base.name, "TryInvoke", context), this);
		}
		ExtEvent response = this._response;
		if (response == null)
		{
			return;
		}
		response.Invoke();
	}

	// Token: 0x040003E0 RID: 992
	[SerializeField]
	private List<BoolSO> _blockers;

	// Token: 0x040003E1 RID: 993
	[SerializeField]
	private InputActionReference _input;

	// Token: 0x040003E2 RID: 994
	[SerializeField]
	private ExtEvent _response;

	// Token: 0x040003E3 RID: 995
	[SerializeField]
	private bool _debugMessages;
}
