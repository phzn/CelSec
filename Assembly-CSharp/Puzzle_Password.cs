using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000DC RID: 220
public class Puzzle_Password : MonoBehaviour
{
	// Token: 0x06000646 RID: 1606 RVA: 0x0001C010 File Offset: 0x0001A210
	public void Enter()
	{
		if (!this._entries.All<Puzzle_Password.PasswordEntry>((Puzzle_Password.PasswordEntry x) => x.isCorrect))
		{
			Event<Void> onIncorrect = this._OnIncorrect;
			if (onIncorrect != null)
			{
				onIncorrect.Invoke();
			}
			this._enterButton.SetActive(false);
			Timing.CallDelayed(this._delayBeforeReset, delegate
			{
				this._enterButton.SetActive(true);
			});
			return;
		}
		Event<Void> onCorrect = this._OnCorrect;
		if (onCorrect == null)
		{
			return;
		}
		onCorrect.Invoke();
	}

	// Token: 0x0400053E RID: 1342
	[SerializeField]
	private List<Puzzle_Password.PasswordEntry> _entries;

	// Token: 0x0400053F RID: 1343
	[SerializeField]
	private float _delayBeforeReset = 1f;

	// Token: 0x04000540 RID: 1344
	[SerializeField]
	private GameObject _enterButton;

	// Token: 0x04000541 RID: 1345
	[SerializeField]
	private Event<Void> _OnCorrect;

	// Token: 0x04000542 RID: 1346
	[SerializeField]
	private Event<Void> _OnIncorrect;

	// Token: 0x02000223 RID: 547
	[Serializable]
	public class PasswordEntry
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0002FC82 File Offset: 0x0002DE82
		public bool isCorrect
		{
			get
			{
				return this._multiSwitch.currentValue == this._value;
			}
		}

		// Token: 0x04000AE0 RID: 2784
		[SerializeField]
		private InteractableMultiSwitch _multiSwitch;

		// Token: 0x04000AE1 RID: 2785
		[SerializeField]
		private int _value;
	}
}
