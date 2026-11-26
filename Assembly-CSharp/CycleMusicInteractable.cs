using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000050 RID: 80
public class CycleMusicInteractable : MonoBehaviour
{
	// Token: 0x06000274 RID: 628 RVA: 0x0000DC14 File Offset: 0x0000BE14
	public void PlayNext()
	{
		if (this._tracks == null || this._tracks.Count == 0)
		{
			return;
		}
		this._currentIndex = (this._currentIndex + 1) % this._tracks.Count;
		AudioMusicSO audioMusicSO = this._tracks[this._currentIndex];
		if (audioMusicSO == null)
		{
			return;
		}
		audioMusicSO.Play();
		if (this._label != null)
		{
			this._label.text = audioMusicSO.name;
		}
	}

	// Token: 0x04000236 RID: 566
	[SerializeField]
	private List<AudioMusicSO> _tracks = new List<AudioMusicSO>();

	// Token: 0x04000237 RID: 567
	[Tooltip("Optional label that displays the name of the track that is currently playing.")]
	[SerializeField]
	private TMP_Text _label;

	// Token: 0x04000238 RID: 568
	[SerializeField]
	private int _currentIndex = -1;
}
