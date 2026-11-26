using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WorkflowSO;

// Token: 0x0200007F RID: 127
public class GameStateManager : MonoBehaviour, IManager
{
	// Token: 0x060003C5 RID: 965 RVA: 0x00012B1C File Offset: 0x00010D1C
	private void Update()
	{
		if (this._pausers.Any<BoolSO>((BoolSO x) => x.value) && this._currentGameState.value == GameState.Running)
		{
			this.SetGameStatePaused(true);
			return;
		}
		if (this._pausers.All<BoolSO>((BoolSO x) => !x.value) && this._currentGameState.value == GameState.Paused)
		{
			this.SetGameStatePaused(false);
		}
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00012BAC File Offset: 0x00010DAC
	private void SetGameStatePaused(bool isPaused)
	{
		this._currentGameState.value = (isPaused ? GameState.Paused : GameState.Running);
		if (this._debugMessages)
		{
			Debug.Log(string.Format("Game state changed to {0}", this._currentGameState.value));
		}
		this._timeScaleMultiplier.value = (float)((this._currentGameState.value == GameState.Paused) ? 0 : 1);
	}

	// Token: 0x04000346 RID: 838
	[SerializeField]
	private EnumSO<GameState> _currentGameState;

	// Token: 0x04000347 RID: 839
	[SerializeField]
	private List<BoolSO> _pausers;

	// Token: 0x04000348 RID: 840
	[SerializeField]
	private FloatSO _timeScaleMultiplier;

	// Token: 0x04000349 RID: 841
	[SerializeField]
	private bool _debugMessages;
}
