using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000F6 RID: 246
[RequireComponent(typeof(HorizontalOrVerticalLayoutGroup))]
[ExecuteInEditMode]
public class SelectableNavigationSetter : MonoBehaviour, ILoggable
{
	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0001EB9E File Offset: 0x0001CD9E
	// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0001EBA6 File Offset: 0x0001CDA6
	public bool debugMessages { get; private set; }

	// Token: 0x060006E4 RID: 1764 RVA: 0x0001EBB0 File Offset: 0x0001CDB0
	private void LateUpdate()
	{
		if (this._layoutGroup == null)
		{
			this._layoutGroup = base.GetComponent<HorizontalOrVerticalLayoutGroup>();
		}
		List<global::UnityEngine.UI.Selectable> list = this.BuildOrderedSelectables();
		if (!this._previousSelectables.SequenceEqual<global::UnityEngine.UI.Selectable>(list))
		{
			this.Log("Selectables have changed since last frame", "LateUpdate");
			this._previousSelectables = list;
			this.SetExplicitNavigationInAccordanceToHierarchy(this._previousSelectables);
		}
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x0001EC14 File Offset: 0x0001CE14
	private List<global::UnityEngine.UI.Selectable> BuildOrderedSelectables()
	{
		List<global::UnityEngine.UI.Selectable> list = new List<global::UnityEngine.UI.Selectable>();
		foreach (object obj in base.transform)
		{
			global::UnityEngine.UI.Selectable componentInChildren = ((Transform)obj).GetComponentInChildren<global::UnityEngine.UI.Selectable>(true);
			if (SelectableNavigationSetter.IsNavigable(componentInChildren) && !list.Contains(componentInChildren))
			{
				list.Add(componentInChildren);
			}
		}
		if (this._additionalSelectables != null)
		{
			foreach (global::UnityEngine.UI.Selectable selectable in this._additionalSelectables)
			{
				if (SelectableNavigationSetter.IsNavigable(selectable) && !list.Contains(selectable))
				{
					list.Add(selectable);
				}
			}
		}
		return list;
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0001ECEC File Offset: 0x0001CEEC
	private static bool IsNavigable(global::UnityEngine.UI.Selectable selectable)
	{
		return selectable != null && selectable.IsActive() && selectable.IsInteractable();
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0001ED08 File Offset: 0x0001CF08
	private void SetExplicitNavigationInAccordanceToHierarchy(List<global::UnityEngine.UI.Selectable> selectables)
	{
		this.Log(string.Join(", ", selectables.Select<global::UnityEngine.UI.Selectable, string>((global::UnityEngine.UI.Selectable x) => x.name)), "SetExplicitNavigationInAccordanceToHierarchy");
		foreach (global::UnityEngine.UI.Selectable selectable in selectables)
		{
			selectable.SetNavigationUp(null);
			selectable.SetNavigationDown(null);
			selectable.SetNavigationLeft(null);
			selectable.SetNavigationRight(null);
		}
		if (selectables.Count <= 1)
		{
			return;
		}
		if (this._layoutGroup is VerticalLayoutGroup)
		{
			for (int i = 0; i < selectables.Count; i++)
			{
				int num = (i - 1 + selectables.Count) % selectables.Count;
				selectables[i].SetNavigationUp(selectables[num]);
				int num2 = (i + 1) % selectables.Count;
				selectables[i].SetNavigationDown(selectables[num2]);
			}
			return;
		}
		if (this._layoutGroup is HorizontalLayoutGroup)
		{
			for (int j = 0; j < selectables.Count; j++)
			{
				int num3 = (j - 1 + selectables.Count) % selectables.Count;
				selectables[j].SetNavigationLeft(selectables[num3]);
				int num4 = (j + 1) % selectables.Count;
				selectables[j].SetNavigationRight(selectables[num4]);
			}
		}
	}

	// Token: 0x040005E1 RID: 1505
	[SerializeField]
	private HorizontalOrVerticalLayoutGroup _layoutGroup;

	// Token: 0x040005E2 RID: 1506
	[Tooltip("Selectables that live outside this layout but belong to the same navigation loop. They are appended after the layout's own controls, in order.")]
	[SerializeField]
	private List<global::UnityEngine.UI.Selectable> _additionalSelectables = new List<global::UnityEngine.UI.Selectable>();

	// Token: 0x040005E3 RID: 1507
	[SerializeField]
	private List<global::UnityEngine.UI.Selectable> _previousSelectables = new List<global::UnityEngine.UI.Selectable>();
}
