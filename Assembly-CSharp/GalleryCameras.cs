using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

// Token: 0x0200007A RID: 122
public class GalleryCameras : MonoBehaviour
{
	// Token: 0x060003B5 RID: 949 RVA: 0x00012830 File Offset: 0x00010A30
	private void Start()
	{
		for (int i = 0; i < this._vCams.Count; i++)
		{
			this._vCams[i].Priority = ((i == this._currentCamIndex) ? 11 : 10);
		}
		if (this._currentCamIndex < this._vCams.Count)
		{
			this._vCams[this._currentCamIndex].Priority = 11;
		}
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x000128A0 File Offset: 0x00010AA0
	public void CycleZoom()
	{
		if (this._currentCamIndex < this._vCams.Count)
		{
			this._vCams[this._currentCamIndex].Priority = 10;
		}
		this._currentCamIndex = (this._currentCamIndex + 1) % this._vCams.Count;
		if (this._currentCamIndex < this._vCams.Count)
		{
			this._vCams[this._currentCamIndex].Priority = 11;
		}
	}

	// Token: 0x0400033E RID: 830
	[SerializeField]
	private List<CinemachineVirtualCamera> _vCams;

	// Token: 0x0400033F RID: 831
	private int _currentCamIndex;

	// Token: 0x04000340 RID: 832
	private const int ActivePriority = 11;

	// Token: 0x04000341 RID: 833
	private const int InactivePriority = 10;
}
