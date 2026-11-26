using System;
using UnityEngine;

// Token: 0x0200000E RID: 14
[CreateAssetMenu(fileName = "Achievement_", menuName = "Achievements/Achievement")]
public class AchievementSO : ScriptableObject
{
	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600005E RID: 94 RVA: 0x000037BA File Offset: 0x000019BA
	public string steamApiName
	{
		get
		{
			return this._steamApiName;
		}
	}

	// Token: 0x0400005B RID: 91
	[SerializeField]
	private string _steamApiName;
}
