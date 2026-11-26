using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000146 RID: 326
public class UI_PopupConverter_Keycard : MonoBehaviour
{
	// Token: 0x060008C1 RID: 2241 RVA: 0x00024ADC File Offset: 0x00022CDC
	private void OnEnable()
	{
		this._onPickup.Register(new Action<IPickupAction>(this.ShowPopup));
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x00024AF5 File Offset: 0x00022CF5
	private void OnDisable()
	{
		this._onPickup.Unregister(new Action<IPickupAction>(this.ShowPopup));
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x00024B10 File Offset: 0x00022D10
	public void ShowPopup(IPickupAction pickupAction)
	{
		PickupAction_AddKeycard pickupAction_AddKeycard = pickupAction as PickupAction_AddKeycard;
		if (pickupAction_AddKeycard != null)
		{
			this._uiPopupFactory.ShowPopup(pickupAction_AddKeycard.icon, "+", pickupAction_AddKeycard.color);
		}
	}

	// Token: 0x04000757 RID: 1879
	[SerializeField]
	private UI_PopupFactory _uiPopupFactory;

	// Token: 0x04000758 RID: 1880
	[SerializeField]
	private EventSO<IPickupAction> _onPickup;
}
