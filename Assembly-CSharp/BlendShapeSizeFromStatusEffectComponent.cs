using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using StatusEffects;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200001F RID: 31
public class BlendShapeSizeFromStatusEffectComponent : MonoBehaviour, ILoggable
{
	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004F70 File Offset: 0x00003170
	// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004F78 File Offset: 0x00003178
	public bool debugMessages { get; private set; }

	// Token: 0x060000B4 RID: 180 RVA: 0x00004F84 File Offset: 0x00003184
	private void LateUpdate()
	{
		float num = 0f;
		using (List<BlendShapeSizeFromStatusEffectComponent.BlendFromStatusEffectTranslation>.Enumerator enumerator = this._blendShapeTranslations.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				BlendShapeSizeFromStatusEffectComponent.BlendFromStatusEffectTranslation blendShapeTranslation = enumerator.Current;
				StatusEffectHaver.EffectAndDuration effectAndDuration = this.effectAndDurations.FirstOrDefault<StatusEffectHaver.EffectAndDuration>((StatusEffectHaver.EffectAndDuration x) => x.effect == blendShapeTranslation.targetStatusEffect);
				if (effectAndDuration != null)
				{
					float num2 = effectAndDuration.remainingDuration / effectAndDuration.maxDuration;
					if (blendShapeTranslation.invertEffectProgress)
					{
						num2 = 1f - num2;
					}
					num += num2 * blendShapeTranslation.weight;
				}
			}
		}
		num *= this._maxBellySizeMultiplier.value;
		this._blendShapeValue.value = num + this._debugOverride;
	}

	// Token: 0x040000D7 RID: 215
	[SerializeField]
	private List<BlendShapeSizeFromStatusEffectComponent.BlendFromStatusEffectTranslation> _blendShapeTranslations;

	// Token: 0x040000D8 RID: 216
	[SerializeField]
	private ListSO<StatusEffectHaver.EffectAndDuration> effectAndDurations;

	// Token: 0x040000D9 RID: 217
	[SerializeField]
	private FloatRef _blendShapeValue;

	// Token: 0x040000DA RID: 218
	[SerializeField]
	private FloatRef _maxBellySizeMultiplier;

	// Token: 0x040000DB RID: 219
	[SerializeField]
	[Range(0f, 1f)]
	private float _debugOverride;

	// Token: 0x020001BB RID: 443
	[Serializable]
	public class BlendFromStatusEffectTranslation
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0002D7F4 File Offset: 0x0002B9F4
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x0002D7FC File Offset: 0x0002B9FC
		public StatusEffect targetStatusEffect { get; private set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0002D805 File Offset: 0x0002BA05
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x0002D80D File Offset: 0x0002BA0D
		public float weight { get; private set; } = 1f;

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0002D816 File Offset: 0x0002BA16
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x0002D81E File Offset: 0x0002BA1E
		public bool invertEffectProgress { get; private set; }
	}
}
