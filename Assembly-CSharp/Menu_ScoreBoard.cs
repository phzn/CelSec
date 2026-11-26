using System;
using System.Collections.Generic;
using MEC;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000B6 RID: 182
public class Menu_ScoreBoard : MonoBehaviour
{
	// Token: 0x0600055B RID: 1371 RVA: 0x00018E9C File Offset: 0x0001709C
	public void PlayCountingAnimation()
	{
		Timing.KillCoroutines(base.gameObject, "_DoCountingAnimation");
		Timing.RunCoroutine(this._DoCountingAnimation().CancelWith(base.gameObject), base.gameObject, "_DoCountingAnimation");
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00018ED1 File Offset: 0x000170D1
	private float GetDynamicDuration(float targetValue)
	{
		if (targetValue <= 0.001f)
		{
			return 0.01f;
		}
		return this._baseCountUpDuration + Mathf.Log10(Mathf.Max(1f, targetValue)) * this._valueBasedDurationFactor;
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x00018EFF File Offset: 0x000170FF
	private IEnumerator<float> _CountUpStat(TextMeshProUGUI textElement, float targetValue, float duration)
	{
		Event<Void> onScrollStart = this.OnScrollStart;
		if (onScrollStart != null)
		{
			onScrollStart.Invoke();
		}
		int num = 0;
		textElement.text = num.ToString();
		int lastTickedValue = num;
		if (Mathf.Approximately(targetValue, 0f) || duration <= 0.01f)
		{
			int num2 = Mathf.RoundToInt(targetValue);
			if (num != num2)
			{
				textElement.text = num2.ToString();
				Event<Void> onScrollTick = this.OnScrollTick;
				if (onScrollTick != null)
				{
					onScrollTick.Invoke();
				}
			}
			else
			{
				textElement.text = num2.ToString();
			}
			Event<Void> onScrollEnd = this.OnScrollEnd;
			if (onScrollEnd != null)
			{
				onScrollEnd.Invoke();
			}
			yield break;
		}
		float timer = 0f;
		while (timer < duration)
		{
			float num3 = Mathf.Clamp01(timer / duration);
			num = Mathf.RoundToInt(Mathf.Lerp(0f, targetValue, num3));
			if (num != lastTickedValue)
			{
				textElement.text = num.ToString();
				Event<Void> onScrollTick2 = this.OnScrollTick;
				if (onScrollTick2 != null)
				{
					onScrollTick2.Invoke();
				}
				lastTickedValue = num;
			}
			timer += Time.deltaTime;
			yield return float.NegativeInfinity;
		}
		int num4 = Mathf.RoundToInt(targetValue);
		if (num4 != lastTickedValue)
		{
			textElement.text = num4.ToString();
			Event<Void> onScrollTick3 = this.OnScrollTick;
			if (onScrollTick3 != null)
			{
				onScrollTick3.Invoke();
			}
		}
		else if (!textElement.text.Equals(num4.ToString()))
		{
			textElement.text = num4.ToString();
		}
		Event<Void> onScrollEnd2 = this.OnScrollEnd;
		if (onScrollEnd2 != null)
		{
			onScrollEnd2.Invoke();
		}
		yield break;
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x00018F23 File Offset: 0x00017123
	private IEnumerator<float> ProcessStatEntry(GameObject element, TextMeshProUGUI tmText, FloatRef valueRef, bool applyTimeBetween)
	{
		element.SetActive(true);
		Event<Void> onElementAppear = this.OnElementAppear;
		if (onElementAppear != null)
		{
			onElementAppear.Invoke();
		}
		float dynamicDuration = this.GetDynamicDuration(valueRef.value);
		Timing.KillCoroutines(element, "_CountUpStat");
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this._CountUpStat(tmText, valueRef.value, dynamicDuration).CancelWith(element), element, "_CountUpStat"));
		if (applyTimeBetween)
		{
			yield return Timing.WaitForSeconds(this._timeBetweenValues);
		}
		yield break;
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00018F4F File Offset: 0x0001714F
	private IEnumerator<float> _DoCountingAnimation()
	{
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this.ProcessStatEntry(this._elementEnemiesKilled, this._tmTextEnemiesKilled, this._enemiesKilled, true).CancelWith(base.gameObject)));
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this.ProcessStatEntry(this._elementCreampies, this._tmTextCreampies, this._creampies, true).CancelWith(base.gameObject)));
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this.ProcessStatEntry(this._elementOrgasms, this._tmTextOrgasms, this._orgasms, true).CancelWith(base.gameObject)));
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this.ProcessStatEntry(this._elementWavesSurvived, this._tmTextWavesSurvived, this._wavesSurvived, true).CancelWith(base.gameObject)));
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this.ProcessStatEntry(this._elementRemainingCredits, this._tmTextRemainingCredits, this._remainingCredits, true).CancelWith(base.gameObject)));
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this.ProcessStatEntry(this._elementScore, this._tmTextScore, this._score, true).CancelWith(base.gameObject)));
		yield return Timing.WaitUntilDone(Timing.RunCoroutine(this.ProcessStatEntry(this._elementReward, this._tmTextReward, this._reward, false).CancelWith(base.gameObject)));
		Event<Void> onAnimationComplete = this.OnAnimationComplete;
		if (onAnimationComplete != null)
		{
			onAnimationComplete.Invoke();
		}
		yield break;
	}

	// Token: 0x04000468 RID: 1128
	[SerializeField]
	private float _timeBetweenValues;

	// Token: 0x04000469 RID: 1129
	[SerializeField]
	private float _baseCountUpDuration = 0.3f;

	// Token: 0x0400046A RID: 1130
	[SerializeField]
	private float _valueBasedDurationFactor = 0.2f;

	// Token: 0x0400046B RID: 1131
	[SerializeField]
	private GameObject _elementEnemiesKilled;

	// Token: 0x0400046C RID: 1132
	[SerializeField]
	private GameObject _elementCreampies;

	// Token: 0x0400046D RID: 1133
	[SerializeField]
	private GameObject _elementOrgasms;

	// Token: 0x0400046E RID: 1134
	[SerializeField]
	private GameObject _elementWavesSurvived;

	// Token: 0x0400046F RID: 1135
	[SerializeField]
	private GameObject _elementRemainingCredits;

	// Token: 0x04000470 RID: 1136
	[SerializeField]
	private GameObject _elementScore;

	// Token: 0x04000471 RID: 1137
	[SerializeField]
	private GameObject _elementReward;

	// Token: 0x04000472 RID: 1138
	[SerializeField]
	private TextMeshProUGUI _tmTextEnemiesKilled;

	// Token: 0x04000473 RID: 1139
	[SerializeField]
	private TextMeshProUGUI _tmTextCreampies;

	// Token: 0x04000474 RID: 1140
	[SerializeField]
	private TextMeshProUGUI _tmTextOrgasms;

	// Token: 0x04000475 RID: 1141
	[SerializeField]
	private TextMeshProUGUI _tmTextWavesSurvived;

	// Token: 0x04000476 RID: 1142
	[SerializeField]
	private TextMeshProUGUI _tmTextRemainingCredits;

	// Token: 0x04000477 RID: 1143
	[SerializeField]
	private TextMeshProUGUI _tmTextScore;

	// Token: 0x04000478 RID: 1144
	[SerializeField]
	private TextMeshProUGUI _tmTextReward;

	// Token: 0x04000479 RID: 1145
	[SerializeField]
	private FloatRef _enemiesKilled;

	// Token: 0x0400047A RID: 1146
	[SerializeField]
	private FloatRef _creampies;

	// Token: 0x0400047B RID: 1147
	[SerializeField]
	private FloatRef _orgasms;

	// Token: 0x0400047C RID: 1148
	[SerializeField]
	private FloatRef _wavesSurvived;

	// Token: 0x0400047D RID: 1149
	[SerializeField]
	private FloatRef _remainingCredits;

	// Token: 0x0400047E RID: 1150
	[SerializeField]
	private FloatRef _score;

	// Token: 0x0400047F RID: 1151
	[SerializeField]
	private FloatRef _reward;

	// Token: 0x04000480 RID: 1152
	[SerializeField]
	private Event<Void> OnScrollStart;

	// Token: 0x04000481 RID: 1153
	[SerializeField]
	private Event<Void> OnScrollTick;

	// Token: 0x04000482 RID: 1154
	[SerializeField]
	private Event<Void> OnScrollEnd;

	// Token: 0x04000483 RID: 1155
	[SerializeField]
	private Event<Void> OnElementAppear;

	// Token: 0x04000484 RID: 1156
	[SerializeField]
	private Event<Void> OnAnimationComplete;

	// Token: 0x04000485 RID: 1157
	private const string MainAnimationCoroutineTag = "_DoCountingAnimation";

	// Token: 0x04000486 RID: 1158
	private const string StatCounterCoroutineTag = "_CountUpStat";
}
