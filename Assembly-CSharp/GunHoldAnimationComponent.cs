using System;
using System.Collections.Generic;
using QuickLog;
using Sirenix.OdinInspector;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000084 RID: 132
public class GunHoldAnimationComponent : SerializedMonoBehaviour, ILoggable
{
	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000420 RID: 1056 RVA: 0x00013D86 File Offset: 0x00011F86
	// (set) Token: 0x06000421 RID: 1057 RVA: 0x00013D8E File Offset: 0x00011F8E
	public bool debugMessages { get; private set; }

	// Token: 0x06000422 RID: 1058 RVA: 0x00013D98 File Offset: 0x00011F98
	public void UpdateGunHoldAnimation(Weapon weapon)
	{
		string text;
		if (!this._gunHoldAnimationByTag.TryGetValue(weapon.Entity().id, out text))
		{
			string text2 = "No holding animation found for entity: ";
			Entity entity = weapon.Entity();
			Debug.LogError(text2 + ((entity != null) ? entity.ToString() : null));
		}
		this._animator.Play(text, this._targetLayer, 0f);
		this.Log(string.Format("Playing hold animation for weapon: {0}, (animation: {1}", weapon.Entity().id, text), "UpdateGunHoldAnimation");
	}

	// Token: 0x04000373 RID: 883
	[SerializeField]
	private Dictionary<StringSO, string> _gunHoldAnimationByTag = new Dictionary<StringSO, string>();

	// Token: 0x04000374 RID: 884
	[SerializeField]
	private Animator _animator;

	// Token: 0x04000375 RID: 885
	[SerializeField]
	private int _targetLayer;
}
