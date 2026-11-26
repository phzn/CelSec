using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000120 RID: 288
public class Station_CharacterCustomization : MonoBehaviour
{
	// Token: 0x060007C0 RID: 1984 RVA: 0x000215CB File Offset: 0x0001F7CB
	private void OnEnable()
	{
		this._clothingPercentage.OnChange_Register(new Action<float>(this.UpdateActiveness), true);
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x000215E5 File Offset: 0x0001F7E5
	private void OnDisable()
	{
		this._clothingPercentage.OnChange_Unregister(new Action<float>(this.UpdateActiveness));
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x00021600 File Offset: 0x0001F800
	private void UpdateActiveness(float newClothingPercentage)
	{
		bool flag = newClothingPercentage >= 1f;
		this._interactableCan.SetActive(flag);
		this._interactableCannot.SetActive(!flag);
	}

	// Token: 0x0400068C RID: 1676
	[SerializeField]
	private GameObject _interactableCan;

	// Token: 0x0400068D RID: 1677
	[SerializeField]
	private GameObject _interactableCannot;

	// Token: 0x0400068E RID: 1678
	[SerializeField]
	private FloatSO _clothingPercentage;
}
