using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000B4 RID: 180
public class Menu_Gallery_EnemySelectionButtons : MonoBehaviour
{
	// Token: 0x06000551 RID: 1361 RVA: 0x00018AD8 File Offset: 0x00016CD8
	private void OnEnable()
	{
		for (int i = 0; i < this._enemySelections.Count; i++)
		{
			Menu_Gallery_EnemySelectionButtons.EnemySelection enemySelection = this._enemySelections[i];
			Menu_Gallery_EnemySelectionButton menu_Gallery_EnemySelectionButton = this._buttons[i];
			menu_Gallery_EnemySelectionButton.icon.sprite = SpriteOverrideManager.Get(enemySelection.icon);
			if (this._save.GetInt("Unlocked_" + enemySelection.entityTag.value, 0) == 1 || this._unlockAll)
			{
				menu_Gallery_EnemySelectionButton.button.onClick.AddListener(delegate
				{
					this.OnButtonClicked(enemySelection.entityTag);
				});
			}
			else
			{
				menu_Gallery_EnemySelectionButton.icon.color = Color.black;
			}
		}
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x00018BA8 File Offset: 0x00016DA8
	private void OnDisable()
	{
		foreach (Menu_Gallery_EnemySelectionButton menu_Gallery_EnemySelectionButton in this._buttons)
		{
			menu_Gallery_EnemySelectionButton.button.onClick.RemoveAllListeners();
			menu_Gallery_EnemySelectionButton.icon.sprite = null;
		}
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00018C10 File Offset: 0x00016E10
	private void OnButtonClicked(StringSO clickedAnimationTag)
	{
		if (this._selectedGalleryEntityTag.value == clickedAnimationTag)
		{
			this._selectedGalleryEntityTag.value = null;
			return;
		}
		this._selectedGalleryEntityTag.value = clickedAnimationTag;
	}

	// Token: 0x0400045F RID: 1119
	[SerializeField]
	private List<Menu_Gallery_EnemySelectionButtons.EnemySelection> _enemySelections;

	// Token: 0x04000460 RID: 1120
	[SerializeField]
	private List<Menu_Gallery_EnemySelectionButton> _buttons;

	// Token: 0x04000461 RID: 1121
	[SerializeField]
	private ReferenceSO<StringSO> _selectedGalleryEntityTag;

	// Token: 0x04000462 RID: 1122
	[SerializeField]
	private bool _unlockAll;

	// Token: 0x04000463 RID: 1123
	[SerializeField]
	private SaveSO _save;

	// Token: 0x02000210 RID: 528
	[Serializable]
	public class EnemySelection
	{
		// Token: 0x04000AA7 RID: 2727
		public StringSO entityTag;

		// Token: 0x04000AA8 RID: 2728
		public Sprite icon;
	}
}
