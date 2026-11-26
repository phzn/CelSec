using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200004F RID: 79
public class CycleAmbienceInteractable : MonoBehaviour
{
	// Token: 0x06000272 RID: 626 RVA: 0x0000DB7C File Offset: 0x0000BD7C
	public void PlayNext()
	{
		if (this._ambiences == null || this._ambiences.Count == 0)
		{
			return;
		}
		this._currentIndex = (this._currentIndex + 1) % this._ambiences.Count;
		AudioAmbienceSO audioAmbienceSO = this._ambiences[this._currentIndex];
		if (audioAmbienceSO == null)
		{
			return;
		}
		audioAmbienceSO.Play();
		if (this._label != null)
		{
			this._label.text = audioAmbienceSO.name;
		}
	}

	// Token: 0x04000233 RID: 563
	[SerializeField]
	private List<AudioAmbienceSO> _ambiences = new List<AudioAmbienceSO>();

	// Token: 0x04000234 RID: 564
	[Tooltip("Optional label that displays the name of the ambience that is currently playing.")]
	[SerializeField]
	private TMP_Text _label;

	// Token: 0x04000235 RID: 565
	[SerializeField]
	private int _currentIndex = -1;
}
