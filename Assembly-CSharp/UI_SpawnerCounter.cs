using System;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200014B RID: 331
public class UI_SpawnerCounter : MonoBehaviour
{
	// Token: 0x060008D8 RID: 2264 RVA: 0x00024D35 File Offset: 0x00022F35
	private void OnEnable()
	{
		this._spawnedSpawners.OnChange_Register(new Action<ListSO<GameObject>>(this.UpdateText));
		this.UpdateText();
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00024D54 File Offset: 0x00022F54
	private void OnDisable()
	{
		this._spawnedSpawners.OnChange_Unregister(new Action<ListSO<GameObject>>(this.UpdateText));
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x00024D6D File Offset: 0x00022F6D
	private void UpdateText(ListSO<GameObject> _)
	{
		this.UpdateText();
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x00024D78 File Offset: 0x00022F78
	private void UpdateText()
	{
		this._tmText.text = this._prefix + this._spawnedSpawners.Count.ToString("#,0");
	}

	// Token: 0x04000766 RID: 1894
	[SerializeField]
	private TextMeshProUGUI _tmText;

	// Token: 0x04000767 RID: 1895
	[SerializeField]
	private ListSO<GameObject> _spawnedSpawners;

	// Token: 0x04000768 RID: 1896
	[SerializeField]
	private string _prefix;
}
