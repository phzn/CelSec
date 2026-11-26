using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200001E RID: 30
public class BlendShapeComponent : MonoBehaviour
{
	// Token: 0x060000B0 RID: 176 RVA: 0x00004EFC File Offset: 0x000030FC
	private void LateUpdate()
	{
		foreach (BlendShapeComponent.BlendShape blendShape in this._blendShapes)
		{
			this._animator.Play(blendShape.stateName, blendShape.layer, blendShape.normalizedTime);
		}
	}

	// Token: 0x040000D5 RID: 213
	[SerializeField]
	private List<BlendShapeComponent.BlendShape> _blendShapes;

	// Token: 0x040000D6 RID: 214
	[SerializeField]
	private Animator _animator;

	// Token: 0x020001BA RID: 442
	[Serializable]
	public class BlendShape
	{
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0002D75B File Offset: 0x0002B95B
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0002D763 File Offset: 0x0002B963
		public FloatRef amount { get; private set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0002D76C File Offset: 0x0002B96C
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x0002D774 File Offset: 0x0002B974
		public string stateName { get; private set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0002D77D File Offset: 0x0002B97D
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x0002D785 File Offset: 0x0002B985
		public int layer { get; private set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x0002D790 File Offset: 0x0002B990
		public float normalizedTime
		{
			get
			{
				float num = Mathf.Clamp01(this.amount.value);
				if (!this._overrideRange)
				{
					return num;
				}
				FloatRef min = this._min;
				float num2 = ((min != null) ? min.value : 0f);
				FloatRef max = this._max;
				float num3 = ((max != null) ? max.value : 1f);
				return Mathf.Lerp(num2, num3, num);
			}
		}

		// Token: 0x040009B9 RID: 2489
		[SerializeField]
		private bool _overrideRange;

		// Token: 0x040009BA RID: 2490
		[SerializeField]
		private FloatRef _min;

		// Token: 0x040009BB RID: 2491
		[SerializeField]
		private FloatRef _max;
	}
}
