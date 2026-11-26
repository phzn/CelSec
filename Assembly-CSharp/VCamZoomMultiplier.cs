using System;
using Cinemachine;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000152 RID: 338
public class VCamZoomMultiplier : MonoBehaviour
{
	// Token: 0x060008F4 RID: 2292 RVA: 0x000254F8 File Offset: 0x000236F8
	private void Awake()
	{
		this._transposer = this._vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0002550B File Offset: 0x0002370B
	private void Start()
	{
		this._originalZoom = this._vcam.m_Lens.OrthographicSize;
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x00025524 File Offset: 0x00023724
	private void Update()
	{
		float num = 0f;
		foreach (FloatSO floatSO in this._zoomChangers)
		{
			num += floatSO.value;
		}
		float num2 = 1f;
		foreach (FloatSO floatSO2 in this._zoomMultipliers)
		{
			num2 *= floatSO2.value;
		}
		this._vcam.m_Lens.OrthographicSize = (this._originalZoom + num) / num2;
		if (this._centerOnZoom)
		{
			float num3 = Mathf.InverseLerp(1f, this._maxZoom, num2);
			this._transposer.m_ScreenY = Mathf.Lerp(0.75f, 0.5f, num3);
		}
	}

	// Token: 0x0400077E RID: 1918
	[SerializeField]
	private ListSO<FloatSO> _zoomMultipliers;

	// Token: 0x0400077F RID: 1919
	[SerializeField]
	private ListSO<FloatSO> _zoomChangers;

	// Token: 0x04000780 RID: 1920
	[SerializeField]
	private CinemachineVirtualCamera _vcam;

	// Token: 0x04000781 RID: 1921
	[SerializeField]
	private float _maxZoom = 2.5f;

	// Token: 0x04000782 RID: 1922
	[SerializeField]
	private bool _centerOnZoom;

	// Token: 0x04000783 RID: 1923
	private CinemachineFramingTransposer _transposer;

	// Token: 0x04000784 RID: 1924
	private float _originalZoom;
}
