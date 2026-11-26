using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000EF RID: 239
public class ScrapPile : MonoBehaviour
{
	// Token: 0x060006C2 RID: 1730 RVA: 0x0001E515 File Offset: 0x0001C715
	private void Awake()
	{
		this._currentAmount = Random.Range((int)this._minAmount.value, (int)this._maxAmount.value + 1);
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x0001E53C File Offset: 0x0001C73C
	public void Mine(int amount)
	{
		int currentAmount = this._currentAmount;
		this._currentAmount -= amount;
		if (this._currentAmount < 0)
		{
			this._currentAmount = 0;
		}
		int num = this._currentAmount - currentAmount;
		Event<float> onMine = this._OnMine;
		if (onMine != null)
		{
			onMine.Invoke((float)(-(float)num));
		}
		if (this._currentAmount <= 0)
		{
			Event<Void> onExhausted = this._OnExhausted;
			if (onExhausted == null)
			{
				return;
			}
			onExhausted.Invoke();
		}
	}

	// Token: 0x040005BE RID: 1470
	[SerializeField]
	private FloatRef _minAmount;

	// Token: 0x040005BF RID: 1471
	[SerializeField]
	private FloatRef _maxAmount;

	// Token: 0x040005C0 RID: 1472
	[SerializeField]
	private int _currentAmount;

	// Token: 0x040005C1 RID: 1473
	[SerializeField]
	private Event<float> _OnMine;

	// Token: 0x040005C2 RID: 1474
	[SerializeField]
	private Event<Void> _OnExhausted;
}
