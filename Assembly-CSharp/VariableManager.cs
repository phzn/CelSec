using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using WorkflowSO;

// Token: 0x02000151 RID: 337
[DefaultExecutionOrder(-100000)]
public class VariableManager : MonoBehaviour
{
	// Token: 0x060008EF RID: 2287 RVA: 0x0002544C File Offset: 0x0002364C
	private void OnEnable()
	{
		SceneManager.sceneUnloaded += this.ResetAllBools;
		this.ResetAllBools(default(Scene));
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x00025479 File Offset: 0x00023679
	private void OnDisable()
	{
		SceneManager.sceneUnloaded -= this.ResetAllBools;
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0002548C File Offset: 0x0002368C
	private void OnDestroy()
	{
		SceneManager.sceneUnloaded -= this.ResetAllBools;
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x000254A0 File Offset: 0x000236A0
	private void ResetAllBools(Scene _)
	{
		foreach (BoolSO boolSO in this._boolsToResetOnSceneChange)
		{
			boolSO.Reset();
		}
	}

	// Token: 0x0400077D RID: 1917
	[SerializeField]
	private List<BoolSO> _boolsToResetOnSceneChange;
}
