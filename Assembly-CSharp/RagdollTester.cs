using System;
using MEC;
using UnityEngine;

// Token: 0x020000DE RID: 222
public class RagdollTester : MonoBehaviour
{
	// Token: 0x0600064E RID: 1614 RVA: 0x0001C1EC File Offset: 0x0001A3EC
	public void DuplicateAndKillAll()
	{
		GameObject newAllEnemiesParent = Object.Instantiate<GameObject>(this._allEnemiesParent, this._allEnemiesParent.transform.parent);
		newAllEnemiesParent.SetActive(true);
		Timing.CallDelayed(0.1f, delegate
		{
			newAllEnemiesParent.GetComponentsInChildren<Damageable>().ForEach<Damageable>(delegate(Damageable x)
			{
				x.Kill();
			});
		});
	}

	// Token: 0x04000548 RID: 1352
	[SerializeField]
	private GameObject _allEnemiesParent;
}
