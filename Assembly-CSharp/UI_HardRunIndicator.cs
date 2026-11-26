using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000059 RID: 89
public sealed class UI_HardRunIndicator : MonoBehaviour
{
	// Token: 0x060002B1 RID: 689 RVA: 0x0000E6B2 File Offset: 0x0000C8B2
	private void OnEnable()
	{
		this.Refresh();
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0000E6BC File Offset: 0x0000C8BC
	public void Refresh()
	{
		if (this._icon == null)
		{
			return;
		}
		DifficultyManager instance = DifficultyManager.Instance;
		UI_HardRunIndicator.HardRunState hardRunState = ((instance != null && instance.Completed) ? UI_HardRunIndicator.HardRunState.Completed : ((instance != null && instance.Eligible) ? UI_HardRunIndicator.HardRunState.Eligible : UI_HardRunIndicator.HardRunState.NotEligible));
		Sprite sprite;
		if (hardRunState != UI_HardRunIndicator.HardRunState.Eligible)
		{
			if (hardRunState == UI_HardRunIndicator.HardRunState.Completed)
			{
				sprite = this._completedSprite;
			}
			else
			{
				sprite = this._notEligibleSprite;
			}
		}
		else
		{
			sprite = this._eligibleSprite;
		}
		Sprite sprite2 = sprite;
		this._icon.sprite = sprite2;
		Image icon = this._icon;
		Color color;
		if (hardRunState != UI_HardRunIndicator.HardRunState.Eligible)
		{
			if (hardRunState == UI_HardRunIndicator.HardRunState.Completed)
			{
				color = this._completedColor;
			}
			else
			{
				color = this._notEligibleColor;
			}
		}
		else
		{
			color = this._eligibleColor;
		}
		icon.color = color;
		this._icon.enabled = sprite2 != null;
	}

	// Token: 0x0400025F RID: 607
	[SerializeField]
	private Image _icon;

	// Token: 0x04000260 RID: 608
	[SerializeField]
	private Sprite _notEligibleSprite;

	// Token: 0x04000261 RID: 609
	[SerializeField]
	private Sprite _eligibleSprite;

	// Token: 0x04000262 RID: 610
	[SerializeField]
	private Sprite _completedSprite;

	// Token: 0x04000263 RID: 611
	[Space]
	[SerializeField]
	private Color _notEligibleColor = Color.white;

	// Token: 0x04000264 RID: 612
	[SerializeField]
	private Color _eligibleColor = Color.white;

	// Token: 0x04000265 RID: 613
	[SerializeField]
	private Color _completedColor = Color.white;

	// Token: 0x020001E1 RID: 481
	private enum HardRunState
	{
		// Token: 0x04000A20 RID: 2592
		NotEligible,
		// Token: 0x04000A21 RID: 2593
		Eligible,
		// Token: 0x04000A22 RID: 2594
		Completed
	}
}
