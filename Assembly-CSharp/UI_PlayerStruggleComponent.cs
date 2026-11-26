using System;
using UnityEngine;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x0200013D RID: 317
public class UI_PlayerStruggleComponent : MonoBehaviour
{
	// Token: 0x06000894 RID: 2196 RVA: 0x00023EE1 File Offset: 0x000220E1
	private void Awake()
	{
		this._originalFillColor = this._progressBarFill.color;
		if (this._canvas != null)
		{
			this._authoredLocalY = this._canvas.transform.localPosition.y;
		}
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x00023F20 File Offset: 0x00022120
	public void SetHeightOffset(float offset)
	{
		if (this._canvas == null)
		{
			return;
		}
		Vector3 localPosition = this._canvas.transform.localPosition;
		this._canvas.transform.localPosition = new Vector3(localPosition.x, this._authoredLocalY + offset, localPosition.z);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x00023F78 File Offset: 0x00022178
	private void OnEnable()
	{
		this._progress.OnChange_Register(new Action<float>(this.SetProgress), false);
		this._currentInputRequestedRight.OnChange_Register(new Action<bool>(this.SetRequestedArrow), false);
		this._isCurrentlyHypnotized.OnChange_Register(new Action<bool>(this.SetProgressBarFillColor), true);
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x00023FD0 File Offset: 0x000221D0
	private void OnDisable()
	{
		this._progress.OnChange_Unregister(new Action<float>(this.SetProgress));
		this._currentInputRequestedRight.OnChange_Unregister(new Action<bool>(this.SetRequestedArrow));
		this._isCurrentlyHypnotized.OnChange_Unregister(new Action<bool>(this.SetProgressBarFillColor));
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x00024022 File Offset: 0x00022222
	public void Show()
	{
		this.SetRequestedArrow(this._currentInputRequestedRight.value);
		this._canvas.SetActive(true);
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x00024041 File Offset: 0x00022241
	public void Close()
	{
		this._canvas.SetActive(false);
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0002404F File Offset: 0x0002224F
	public void SetProgress(float progress)
	{
		this._progressBarFill.fillAmount = progress;
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x00024060 File Offset: 0x00022260
	public void SetRequestedArrow(bool right)
	{
		this._arrowLeft.transform.localScale = (right ? (Vector3.one * this._arrowInactiveSizeMultiplier) : Vector3.one);
		this._arrowRight.transform.localScale = (right ? Vector3.one : (Vector3.one * this._arrowInactiveSizeMultiplier));
		this._arrowLeft.color = (right ? Color.white : this._arrowActiveColor);
		this._arrowRight.color = (right ? this._arrowActiveColor : Color.white);
		Graphic arrowLeft = this._arrowLeft;
		Color color = this._arrowLeft.color;
		float? num = new float?(right ? this._arrowInactiveOpacity : 1f);
		arrowLeft.color = color.Copy(null, null, null, num);
		Graphic arrowRight = this._arrowRight;
		Color color2 = this._arrowRight.color;
		num = new float?(right ? 1f : this._arrowInactiveOpacity);
		arrowRight.color = color2.Copy(null, null, null, num);
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x00024193 File Offset: 0x00022393
	private void SetProgressBarFillColor(bool isHypnotized)
	{
		this._progressBarFill.color = (isHypnotized ? this._hypnotizedBarColor : this._originalFillColor);
	}

	// Token: 0x04000722 RID: 1826
	[Space]
	[SerializeField]
	private float _arrowInactiveOpacity = 0.8f;

	// Token: 0x04000723 RID: 1827
	[SerializeField]
	private float _arrowInactiveSizeMultiplier = 0.5f;

	// Token: 0x04000724 RID: 1828
	[SerializeField]
	private Color _arrowActiveColor;

	// Token: 0x04000725 RID: 1829
	[SerializeField]
	private Color _hypnotizedBarColor = Color.magenta;

	// Token: 0x04000726 RID: 1830
	[Space]
	[SerializeField]
	private GameObject _canvas;

	// Token: 0x04000727 RID: 1831
	[SerializeField]
	private Image _arrowLeft;

	// Token: 0x04000728 RID: 1832
	[SerializeField]
	private Image _arrowRight;

	// Token: 0x04000729 RID: 1833
	[SerializeField]
	private Image _progressBarFill;

	// Token: 0x0400072A RID: 1834
	[Space]
	[SerializeField]
	private FloatGO _progress;

	// Token: 0x0400072B RID: 1835
	[SerializeField]
	private BoolGO _currentInputRequestedRight;

	// Token: 0x0400072C RID: 1836
	[SerializeField]
	private BoolSO _isCurrentlyHypnotized;

	// Token: 0x0400072D RID: 1837
	private float _authoredLocalY;

	// Token: 0x0400072E RID: 1838
	private Color _originalFillColor;
}
