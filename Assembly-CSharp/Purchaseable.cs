using System;
using QuickLog;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000D9 RID: 217
public class Purchaseable : MonoBehaviour, ILoggable
{
	// Token: 0x1400002A RID: 42
	// (add) Token: 0x0600063A RID: 1594 RVA: 0x0001BDC8 File Offset: 0x00019FC8
	// (remove) Token: 0x0600063B RID: 1595 RVA: 0x0001BDD6 File Offset: 0x00019FD6
	public event Action OnPurchase
	{
		add
		{
			this._OnPurchase.Register(value);
		}
		remove
		{
			this._OnPurchase.Unregister(value);
		}
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x0600063C RID: 1596 RVA: 0x0001BDE4 File Offset: 0x00019FE4
	private string priceLabel
	{
		get
		{
			return string.Format(this._interactionLabel, string.Format("{0}", this._price));
		}
	}

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001BE06 File Offset: 0x0001A006
	// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001BE0E File Offset: 0x0001A00E
	public bool debugMessages { get; private set; }

	// Token: 0x0600063F RID: 1599 RVA: 0x0001BE17 File Offset: 0x0001A017
	private void Awake()
	{
		if (this._purchaseableType != Purchaseable.PurchaseableType.Keycard)
		{
			return;
		}
		if (!this._saveSO.GetBool(this._targetKeycardString.value + "_Used", false))
		{
			return;
		}
		Event<Void> onPurchase = this._OnPurchase;
		if (onPurchase == null)
		{
			return;
		}
		onPurchase.Invoke();
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x0001BE57 File Offset: 0x0001A057
	private void OnEnable()
	{
		if (this._purchaseableType == Purchaseable.PurchaseableType.Currency)
		{
			this._tmTextPriceLabel.text = this.priceLabel;
			return;
		}
		this._tmTextPriceLabel.text = string.Empty;
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x0001BE84 File Offset: 0x0001A084
	public void TryPurchase()
	{
		bool flag = false;
		if (this._purchaseableType == Purchaseable.PurchaseableType.Currency)
		{
			flag = this._currentGold.value >= (float)this._price;
		}
		else if (this._purchaseableType == Purchaseable.PurchaseableType.Keycard)
		{
			flag = this._saveSO.GetBool(this._targetKeycardString.value + "_Owned", false);
		}
		this.Log("Can afford: " + flag.ToString(), "TryPurchase");
		if (flag)
		{
			Event<Void> onPurchase = this._OnPurchase;
			if (onPurchase != null)
			{
				onPurchase.Invoke();
			}
			if (this._purchaseableType == Purchaseable.PurchaseableType.Currency)
			{
				this._currentGold.value -= (float)this._price;
			}
			if (this._purchaseableType == Purchaseable.PurchaseableType.Keycard)
			{
				this._saveSO.SetBool(this._targetKeycardString.value + "_Used", true);
				return;
			}
		}
		else
		{
			Event<Void> onPurchase_Fail = this._OnPurchase_Fail;
			if (onPurchase_Fail == null)
			{
				return;
			}
			onPurchase_Fail.Invoke();
		}
	}

	// Token: 0x0400052F RID: 1327
	[SerializeField]
	private int _price;

	// Token: 0x04000530 RID: 1328
	[SerializeField]
	private FloatRef _currentGold;

	// Token: 0x04000531 RID: 1329
	[SerializeField]
	private StringRef _targetKeycardString;

	// Token: 0x04000532 RID: 1330
	[SerializeField]
	private SaveSO _saveSO;

	// Token: 0x04000533 RID: 1331
	[SerializeField]
	private Purchaseable.PurchaseableType _purchaseableType;

	// Token: 0x04000534 RID: 1332
	[SerializeField]
	private string _interactionLabel = "(E) Purchase ({0})";

	// Token: 0x04000535 RID: 1333
	[SerializeField]
	private Event<Void> _OnPurchase;

	// Token: 0x04000536 RID: 1334
	[SerializeField]
	private Event<Void> _OnPurchase_Fail;

	// Token: 0x04000537 RID: 1335
	[SerializeField]
	private TextMeshProUGUI _tmTextPriceLabel;

	// Token: 0x02000221 RID: 545
	public enum PurchaseableType
	{
		// Token: 0x04000ADB RID: 2779
		Currency,
		// Token: 0x04000ADC RID: 2780
		Keycard
	}
}
