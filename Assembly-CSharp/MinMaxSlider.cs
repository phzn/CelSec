using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000168 RID: 360
public class MinMaxSlider : MonoBehaviour
{
	// Token: 0x06000992 RID: 2450 RVA: 0x0002720F File Offset: 0x0002540F
	private void Awake()
	{
		this.minSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnMinChanged));
		this.maxSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnMaxChanged));
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x00027249 File Offset: 0x00025449
	private void OnMinChanged(float newMin)
	{
		if (newMin > this.maxSlider.value)
		{
			this.maxSlider.value = newMin;
		}
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x00027265 File Offset: 0x00025465
	private void OnMaxChanged(float newMax)
	{
		if (newMax < this.minSlider.value)
		{
			this.minSlider.value = newMax;
		}
	}

	// Token: 0x0400081B RID: 2075
	[SerializeField]
	private Slider minSlider;

	// Token: 0x0400081C RID: 2076
	[SerializeField]
	private Slider maxSlider;
}
