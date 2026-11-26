using System;
using System.Collections.Generic;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000EA RID: 234
public class SandboxReset : MonoBehaviour
{
	// Token: 0x0600069E RID: 1694 RVA: 0x0001D3CE File Offset: 0x0001B5CE
	public void Configure(List<GameObject> toggleSections)
	{
		this._toggleSections = toggleSections;
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0001D3D7 File Offset: 0x0001B5D7
	[ContextMenu("Reset All")]
	public void ResetAll()
	{
		this.ForceAllTogglesOff();
		this.KillSpawnedEnemies();
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0001D3E8 File Offset: 0x0001B5E8
	private void ForceAllTogglesOff()
	{
		if (this._toggleSections == null)
		{
			return;
		}
		foreach (GameObject gameObject in this._toggleSections)
		{
			if (!(gameObject == null))
			{
				foreach (object obj in gameObject.transform)
				{
					Transform transform = (Transform)obj;
					Transform transform2 = transform.Find("On");
					if (transform2 != null)
					{
						transform2.gameObject.SetActive(false);
					}
					Transform transform3 = transform.Find("Off");
					if (transform3 != null)
					{
						transform3.gameObject.SetActive(true);
					}
				}
			}
		}
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0001D4D4 File Offset: 0x0001B6D4
	private void KillSpawnedEnemies()
	{
		EntitySpawner[] array = Object.FindObjectsOfType<EntitySpawner>(true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].KillAll();
		}
		if (this._spawnedEnemies == null)
		{
			return;
		}
		foreach (GameObject gameObject in new List<GameObject>(this._spawnedEnemies.value))
		{
			if (!(gameObject == null) && !(gameObject.GetComponentInParent<SandboxHazard>(true) != null))
			{
				Entity entity = gameObject.GetComponent<Entity>();
				if (entity == null)
				{
					entity = gameObject.GetComponentInChildren<Entity>(true);
				}
				if (entity == null)
				{
					Object.Destroy(gameObject);
				}
				else
				{
					List<Damageable> all = entity.GetAll<Damageable>();
					if (all.Count > 0)
					{
						all[0].Kill();
					}
					else
					{
						Object.Destroy(gameObject);
					}
				}
			}
		}
	}

	// Token: 0x0400059B RID: 1435
	[Tooltip("Root sections whose direct children are toggle buttons with On/Off child GameObjects.")]
	[SerializeField]
	private List<GameObject> _toggleSections = new List<GameObject>();

	// Token: 0x0400059C RID: 1436
	[Tooltip("Runtime list all spawned enemies register themselves in. Only objects in this list are cleared, so things like owned weapons are left alone.")]
	[SerializeField]
	private RuntimeListSO<GameObject> _spawnedEnemies;
}
