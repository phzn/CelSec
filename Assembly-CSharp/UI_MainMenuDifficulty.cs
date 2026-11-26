using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200005A RID: 90
public sealed class UI_MainMenuDifficulty : MonoBehaviour
{
	// Token: 0x17000068 RID: 104
	// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000E7A7 File Offset: 0x0000C9A7
	private MenuController Menu
	{
		get
		{
			return base.GetComponentInParent<MenuController>();
		}
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000E7AF File Offset: 0x0000C9AF
	private DifficultyManager Manager
	{
		get
		{
			return DifficultyManager.Instance;
		}
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x0000E7B6 File Offset: 0x0000C9B6
	public void StartOrContinue()
	{
		if (this.Manager != null && this.Manager.HasSave)
		{
			this._transition.Transition(this._savedScene);
			return;
		}
		this.Menu.PushPage(this._newRunPage);
	}

	// Token: 0x04000266 RID: 614
	[SerializeField]
	private Page _newRunPage;

	// Token: 0x04000267 RID: 615
	[SerializeField]
	private SceneTransition _transition;

	// Token: 0x04000268 RID: 616
	[SerializeField]
	private SceneSO _savedScene;
}
