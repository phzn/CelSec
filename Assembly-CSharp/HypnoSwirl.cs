using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000162 RID: 354
public class HypnoSwirl : MonoBehaviour
{
	// Token: 0x0600097E RID: 2430 RVA: 0x00026CE2 File Offset: 0x00024EE2
	private void Start()
	{
		this.startScale = this._swirlTransform.localScale;
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x00026CF5 File Offset: 0x00024EF5
	private void Update()
	{
		this.HandleSpin();
		if (this.enablePulse)
		{
			this.HandlePulse();
		}
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x00026D0B File Offset: 0x00024F0B
	private void HandleSpin()
	{
		this._swirlTransform.Rotate(0f, 0f, this.rotationSpeed * Time.deltaTime);
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x00026D30 File Offset: 0x00024F30
	private void HandlePulse()
	{
		float num = Mathf.Sin(Time.time * this.pulseSpeed);
		float num2 = num * this.pulseAmount;
		this._swirlTransform.localScale = this.startScale + Vector3.one * num2;
		this._swirlImage.color = new Color(this._swirlImage.color.r, this._swirlImage.color.g, this._swirlImage.color.b, Mathf.Lerp(this._minMaxOpacity.x, this._minMaxOpacity.y, (num + 1f) / 2f));
	}

	// Token: 0x04000804 RID: 2052
	[Header("Spin Settings")]
	public float rotationSpeed = 100f;

	// Token: 0x04000805 RID: 2053
	[Header("Pulse Settings")]
	public bool enablePulse = true;

	// Token: 0x04000806 RID: 2054
	public float pulseSpeed = 2f;

	// Token: 0x04000807 RID: 2055
	public float pulseAmount = 0.1f;

	// Token: 0x04000808 RID: 2056
	[SerializeField]
	private Vector2 _minMaxOpacity = new Vector2(0.1f, 0.2f);

	// Token: 0x04000809 RID: 2057
	private Vector3 startScale;

	// Token: 0x0400080A RID: 2058
	[SerializeField]
	private Transform _swirlTransform;

	// Token: 0x0400080B RID: 2059
	[SerializeField]
	private Image _swirlImage;
}
