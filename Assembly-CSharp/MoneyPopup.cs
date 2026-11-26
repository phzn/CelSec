using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using WorkflowSO;

// Token: 0x020000B7 RID: 183
public class MoneyPopup : MonoBehaviour
{
	// Token: 0x06000561 RID: 1377 RVA: 0x00018F7C File Offset: 0x0001717C
	public void Invoke(FloatSO amount)
	{
		this.Invoke(amount.value);
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x00018F8C File Offset: 0x0001718C
	public void Invoke(float amount)
	{
		this._constraint.enabled = false;
		this._isInvoked = true;
		this._canvasGroup.gameObject.SetActive(true);
		base.transform.parent = null;
		base.transform.position += new Vector3(Random.Range(-this._positionRandomizationX, this._positionRandomizationX), Random.Range(-this._positionRandomizationY, this._positionRandomizationY), 0f);
		this._label.text = string.Format("{0}{1}", this._prefix, amount);
		this._canvasGroup.DOFade(0f, this._duration).SetEase(this.ease).OnComplete(delegate
		{
			this._canvasGroup.gameObject.Destroy();
			Object.Destroy(base.gameObject);
		});
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x00019061 File Offset: 0x00017261
	public MoneyPopup InvokeAsInstance(float amount)
	{
		MoneyPopup moneyPopup = Object.Instantiate<MoneyPopup>(this, base.transform.position, Quaternion.identity);
		moneyPopup.Invoke(amount);
		return moneyPopup;
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00019080 File Offset: 0x00017280
	private void Update()
	{
		if (!this._isInvoked)
		{
			return;
		}
		base.transform.position += Vector3.up * this._moveUpSpeed * Time.deltaTime;
	}

	// Token: 0x04000487 RID: 1159
	[SerializeField]
	private float _duration = 1f;

	// Token: 0x04000488 RID: 1160
	[SerializeField]
	private Ease ease = Ease.OutSine;

	// Token: 0x04000489 RID: 1161
	[SerializeField]
	private float _positionRandomizationX;

	// Token: 0x0400048A RID: 1162
	[SerializeField]
	private float _positionRandomizationY;

	// Token: 0x0400048B RID: 1163
	[SerializeField]
	private float _moveUpSpeed = 0.5f;

	// Token: 0x0400048C RID: 1164
	[SerializeField]
	private CanvasGroup _canvasGroup;

	// Token: 0x0400048D RID: 1165
	[SerializeField]
	private TextMeshProUGUI _label;

	// Token: 0x0400048E RID: 1166
	[SerializeField]
	private PositionConstraint _constraint;

	// Token: 0x0400048F RID: 1167
	[SerializeField]
	private string _prefix = "$";

	// Token: 0x04000490 RID: 1168
	private bool _isInvoked;
}
