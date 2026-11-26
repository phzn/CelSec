using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200009F RID: 159
public class InteractableMultiSwitch : MonoBehaviour
{
	// Token: 0x170000BA RID: 186
	// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0001639E File Offset: 0x0001459E
	public int currentValue
	{
		get
		{
			return (int)this._currentStateIndex.value;
		}
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x000163AC File Offset: 0x000145AC
	private void OnEnable()
	{
		this.SetStateIndex();
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x000163B4 File Offset: 0x000145B4
	public void Increment()
	{
		this._currentStateIndex.value = (float)(((int)this._currentStateIndex.value + 1) % this._stateGOs.Count);
		this.SetStateIndex();
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x000163E2 File Offset: 0x000145E2
	public void Decrement()
	{
		this._currentStateIndex.value = (float)(((int)this._currentStateIndex.value - 1 + this._stateGOs.Count) % this._stateGOs.Count);
		this.SetStateIndex();
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x0001641C File Offset: 0x0001461C
	private void SetStateIndex()
	{
		for (int i = 0; i < this._stateGOs.Count; i++)
		{
			this._stateGOs[i].SetActive((float)i == this._currentStateIndex.value);
		}
	}

	// Token: 0x040003F4 RID: 1012
	[SerializeField]
	private List<GameObject> _stateGOs;

	// Token: 0x040003F5 RID: 1013
	[SerializeField]
	private FloatRef _currentStateIndex;
}
