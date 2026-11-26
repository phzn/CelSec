using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;

// Token: 0x02000125 RID: 293
public class StatusIndicatorHaver : MonoBehaviour
{
	// Token: 0x060007DC RID: 2012 RVA: 0x00021A78 File Offset: 0x0001FC78
	private void OnEnable()
	{
		Timing.CallDelayed(0f, delegate
		{
			foreach (IndicatorConfig indicatorConfig in this._configs)
			{
				indicatorConfig.shouldShow.OnChange_Register(new Action<bool>(this.UpdateIndicators), false);
			}
			this.UpdateIndicators();
		});
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00021A94 File Offset: 0x0001FC94
	private void OnDisable()
	{
		foreach (IndicatorConfig indicatorConfig in this._configs)
		{
			indicatorConfig.shouldShow.OnChange_Unregister(new Action<bool>(this.UpdateIndicators));
		}
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x00021AF8 File Offset: 0x0001FCF8
	private void UpdateIndicators(bool _)
	{
		this.UpdateIndicators();
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00021B00 File Offset: 0x0001FD00
	private void UpdateIndicators()
	{
		foreach (IndicatorConfig indicatorConfig in this._configs)
		{
			bool value = indicatorConfig.shouldShow.value;
			bool flag = this._currentIndicatorsByConfig.ContainsKey(indicatorConfig);
			if (value && !flag)
			{
				this.CreateIndicator(indicatorConfig);
			}
			else if (!value && flag)
			{
				this.DestroyIndicator(indicatorConfig);
			}
		}
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00021B84 File Offset: 0x0001FD84
	private void CreateIndicator(IndicatorConfig config)
	{
		StatusIndicator component = Object.Instantiate<GameObject>(this.indicatorPrefab, this._indicatorParent).GetComponent<StatusIndicator>();
		component.SetSprite(config.icon);
		this._currentIndicatorsByConfig.Add(config, component);
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00021BC1 File Offset: 0x0001FDC1
	private void DestroyIndicator(IndicatorConfig config)
	{
		Object.Destroy(this._currentIndicatorsByConfig[config].gameObject);
		this._currentIndicatorsByConfig.Remove(config);
	}

	// Token: 0x040006A0 RID: 1696
	[SerializeField]
	private List<IndicatorConfig> _configs;

	// Token: 0x040006A1 RID: 1697
	[SerializeField]
	private Transform _indicatorParent;

	// Token: 0x040006A2 RID: 1698
	[SerializeField]
	private GameObject indicatorPrefab;

	// Token: 0x040006A3 RID: 1699
	private Dictionary<IndicatorConfig, StatusIndicator> _currentIndicatorsByConfig = new Dictionary<IndicatorConfig, StatusIndicator>();
}
