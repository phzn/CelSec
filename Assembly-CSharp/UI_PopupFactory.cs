using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using UnityEngine;

// Token: 0x02000147 RID: 327
public class UI_PopupFactory : MonoBehaviour
{
	// Token: 0x060008C5 RID: 2245 RVA: 0x00024B4B File Offset: 0x00022D4B
	public void ShowPopup(Sprite icon, string text)
	{
		this.ShowPopup(icon, text, Color.white);
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x00024B5C File Offset: 0x00022D5C
	public void ShowPopup(Sprite icon, string text, Color color)
	{
		Timing.RunCoroutineSingleton(this._DoShowPopup(icon, text, color).CancelWith(base.gameObject), this.GetHashCode().ToString() + "_DoShowPopup", SingletonBehavior.Wait);
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x00024B9C File Offset: 0x00022D9C
	private IEnumerator<float> _DoShowPopup(Sprite icon, string text, Color color)
	{
		GameObject gameObject = Object.Instantiate<GameObject>(this._popupPrefab, this._popupContainer);
		UI_Popup_Popup component = gameObject.GetComponent<UI_Popup_Popup>();
		CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
		gameObject.transform.localScale = Vector3.zero;
		canvasGroup.alpha = 0f;
		component.label.text = text;
		component.icon.sprite = icon;
		component.icon.color = color;
		component.FadeOutAfterDelay(this._fadeoutDelay, this._fadeoutDuration);
		gameObject.transform.DOScale(1f, this._animationDuration).SetEase(this._animationEase);
		canvasGroup.DOFade(1f, this._animationDuration * 0.5f);
		yield return Timing.WaitForSeconds(this._minimumDelay);
		yield break;
	}

	// Token: 0x04000759 RID: 1881
	[SerializeField]
	private float _minimumDelay = 0.2f;

	// Token: 0x0400075A RID: 1882
	[SerializeField]
	private float _fadeoutDelay = 2f;

	// Token: 0x0400075B RID: 1883
	[SerializeField]
	private float _fadeoutDuration = 0.5f;

	// Token: 0x0400075C RID: 1884
	[SerializeField]
	private float _animationDuration = 0.4f;

	// Token: 0x0400075D RID: 1885
	[SerializeField]
	private Ease _animationEase = Ease.OutBack;

	// Token: 0x0400075E RID: 1886
	[SerializeField]
	private Transform _popupContainer;

	// Token: 0x0400075F RID: 1887
	[SerializeField]
	private GameObject _popupPrefab;
}
