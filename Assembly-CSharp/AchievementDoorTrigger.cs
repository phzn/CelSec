using System;
using UnityEngine;

// Token: 0x0200000C RID: 12
public class AchievementDoorTrigger : MonoBehaviour
{
	// Token: 0x06000026 RID: 38 RVA: 0x00002779 File Offset: 0x00000979
	public void Unlock()
	{
		AchievementManager instance = AchievementManager.Instance;
		if (instance == null)
		{
			return;
		}
		instance.TryUnlock(this._achievement);
	}

	// Token: 0x04000024 RID: 36
	[SerializeField]
	private AchievementSO _achievement;
}
