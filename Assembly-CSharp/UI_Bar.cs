using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using QuickLog;
using UnityEngine;
using UnityEngine.UI;
using WorkflowSO;

// Token: 0x0200013A RID: 314
public class UI_Bar : MonoBehaviour, ILoggable
{
	// Token: 0x1700014D RID: 333
	// (get) Token: 0x0600087B RID: 2171 RVA: 0x00023AFD File Offset: 0x00021CFD
	// (set) Token: 0x0600087C RID: 2172 RVA: 0x00023B05 File Offset: 0x00021D05
	public bool debugMessages { get; private set; }

	// Token: 0x0600087D RID: 2173 RVA: 0x00023B10 File Offset: 0x00021D10
	private void Awake()
	{
		this._hashShowForDuration = this.GetHashCode().ToString() + "ShowForDuration";
		this._hashUpdateLazyFillAmount = this.GetHashCode().ToString() + "_UpdateLazyFillAmount";
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x00023B59 File Offset: 0x00021D59
	private void Update()
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			this.Hide();
		}
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00023B90 File Offset: 0x00021D90
	public void ShowForDuration()
	{
		if (this._blockers.Any<BoolRef>((BoolRef x) => x.value))
		{
			return;
		}
		this._handle = Timing.DoDelayDo(this._showDuration, delegate
		{
			this._canvasGO.SetActive(true);
		}, delegate
		{
			this._canvasGO.SetActive(false);
		}, base.gameObject, this._hashShowForDuration, SingletonBehavior.Overwrite);
		this.UpdateFillAmount();
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x00023C06 File Offset: 0x00021E06
	public void Hide()
	{
		Timing.KillCoroutines(this._handle);
		this._canvasGO.SetActive(false);
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x00023C20 File Offset: 0x00021E20
	private void OnDisable()
	{
		this._canvasGO.SetActive(false);
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x00023C30 File Offset: 0x00021E30
	private void UpdateFillAmount()
	{
		this._imageFill.fillAmount = this._current.value / this._max.value;
		this.Log(string.Join(", ", new string[]
		{
			"healthCurrent: " + this._current.value.ToString(),
			"healthMax: " + this._max.value.ToString(),
			"fillAmount: " + (this._current.value / this._max.value).ToString()
		}), "UpdateFillAmount");
		Timing.RunCoroutineSingleton(this._UpdateLazyFillAmount().CancelWith(this), this._hashUpdateLazyFillAmount, SingletonBehavior.Overwrite);
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x00023CFF File Offset: 0x00021EFF
	private IEnumerator<float> _UpdateLazyFillAmount()
	{
		this.Log("Start, wait for lazy delay", "_UpdateLazyFillAmount");
		yield return Timing.WaitForSeconds(this._lazyDelay);
		this.Log("Lazy delay done, start fading lazy delay out", "_UpdateLazyFillAmount");
		float startFillAmount = this._imageFillLazy.fillAmount;
		float targetLazyFillAmount = this._current.value / this._max.value;
		float progress = 0f;
		while (progress < this._lazyDecreaseDuration)
		{
			progress += Time.deltaTime;
			this._imageFillLazy.fillAmount = Mathf.Lerp(startFillAmount, targetLazyFillAmount, Mathf.InverseLerp(0f, this._lazyDecreaseDuration, progress));
			yield return float.NegativeInfinity;
		}
		this.Log("Fade done", "_UpdateLazyFillAmount");
		this._imageFillLazy.fillAmount = targetLazyFillAmount;
		yield break;
	}

	// Token: 0x0400070C RID: 1804
	[SerializeField]
	private FloatRef _current;

	// Token: 0x0400070D RID: 1805
	[SerializeField]
	private FloatRef _max;

	// Token: 0x0400070E RID: 1806
	[Space]
	[SerializeField]
	private float _showDuration = 4f;

	// Token: 0x0400070F RID: 1807
	[SerializeField]
	private float _lazyDelay = 0.2f;

	// Token: 0x04000710 RID: 1808
	[SerializeField]
	private float _lazyDecreaseDuration = 0.25f;

	// Token: 0x04000711 RID: 1809
	[Space]
	[SerializeField]
	private Image _imageFill;

	// Token: 0x04000712 RID: 1810
	[SerializeField]
	private Image _imageFillLazy;

	// Token: 0x04000713 RID: 1811
	[SerializeField]
	private GameObject _canvasGO;

	// Token: 0x04000714 RID: 1812
	[SerializeField]
	private List<BoolRef> _blockers = new List<BoolRef>();

	// Token: 0x04000716 RID: 1814
	private CoroutineHandle _handle;

	// Token: 0x04000717 RID: 1815
	private string _hashShowForDuration;

	// Token: 0x04000718 RID: 1816
	private string _hashUpdateLazyFillAmount;
}
