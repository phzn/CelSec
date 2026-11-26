using System;
using System.Collections.Generic;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;
using WorkflowSO;

// Token: 0x0200007C RID: 124
public class GalleryUnlockManager : MonoBehaviour
{
	// Token: 0x060003BA RID: 954 RVA: 0x0001293C File Offset: 0x00010B3C
	private void Start()
	{
		string name = SceneManager.GetActiveScene().name;
		this.UnlockGalleryEnemies(name);
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00012960 File Offset: 0x00010B60
	private void UnlockGalleryEnemies(string currentSceneName)
	{
		List<StringSO> entityIdsToUnlock = this._entitiesUnlockedWhenLevelEntered.Find((GalleryUnlockManager.EntityAndLevel e) => e.levelSO.sceneName == currentSceneName).entityIdsToUnlock;
		if (entityIdsToUnlock.IsNullOrEmpty<StringSO>())
		{
			return;
		}
		foreach (StringSO stringSO in entityIdsToUnlock)
		{
			this.Unlock(stringSO);
		}
	}

	// Token: 0x060003BC RID: 956 RVA: 0x000129E8 File Offset: 0x00010BE8
	public void UnlockGalleryEntity(Entity entity)
	{
		this.Unlock(entity.id);
	}

	// Token: 0x060003BD RID: 957 RVA: 0x000129F8 File Offset: 0x00010BF8
	private void Unlock(StringSO entityId)
	{
		if (entityId == null)
		{
			return;
		}
		string text = "Unlocked_" + entityId.value;
		if (this._save.GetInt(text, 0) == 1)
		{
			return;
		}
		this._save.SetInt(text, 1);
		EventSO<Void> onGalleryUpdated = this._onGalleryUpdated;
		if (onGalleryUpdated == null)
		{
			return;
		}
		onGalleryUpdated.Invoke();
	}

	// Token: 0x04000342 RID: 834
	[SerializeField]
	private SaveSO _save;

	// Token: 0x04000343 RID: 835
	[SerializeField]
	private List<GalleryUnlockManager.EntityAndLevel> _entitiesUnlockedWhenLevelEntered;

	// Token: 0x04000344 RID: 836
	[Tooltip("Raised once for each entity that was not previously unlocked.")]
	[SerializeField]
	private EventSO<Void> _onGalleryUpdated;

	// Token: 0x020001F7 RID: 503
	[Serializable]
	public struct EntityAndLevel
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x0002EEA4 File Offset: 0x0002D0A4
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x0002EEAC File Offset: 0x0002D0AC
		public SceneSO levelSO { readonly get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x0002EEB5 File Offset: 0x0002D0B5
		// (set) Token: 0x06000C0D RID: 3085 RVA: 0x0002EEBD File Offset: 0x0002D0BD
		public List<StringSO> entityIdsToUnlock { readonly get; private set; }
	}
}
