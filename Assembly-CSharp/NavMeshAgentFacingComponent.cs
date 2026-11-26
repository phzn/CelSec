using System;
using System.Collections.Generic;
using System.Linq;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000BA RID: 186
public class NavMeshAgentFacingComponent : MonoBehaviour, ILoggable
{
	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000585 RID: 1413 RVA: 0x000195C1 File Offset: 0x000177C1
	// (set) Token: 0x06000586 RID: 1414 RVA: 0x000195C9 File Offset: 0x000177C9
	[SerializeField]
	public bool debugMessages { get; private set; }

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000587 RID: 1415 RVA: 0x000195D2 File Offset: 0x000177D2
	private bool canFaceNewDirection
	{
		get
		{
			if (this._currentGameState.value == GameState.Running)
			{
				return this._blockers.All<BoolSO>((BoolSO x) => !x.value);
			}
			return false;
		}
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x00019610 File Offset: 0x00017810
	private void LateUpdate()
	{
		if (!this.canFaceNewDirection)
		{
			return;
		}
		if (this._agent.desiredVelocity != Vector2.zero)
		{
			this._facingDirection.value = this.DirectionFromInput(this._agent.desiredVelocity);
		}
		this.Log(this._agent.desiredVelocity.ToString(), "LateUpdate");
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x0001967D File Offset: 0x0001787D
	private Direction DirectionFromInput(Vector2 input)
	{
		if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
		{
			if (input.x > 0f)
			{
				return Direction.Right;
			}
			return Direction.Left;
		}
		else
		{
			if (input.y > 0f)
			{
				return Direction.Up;
			}
			return Direction.Down;
		}
	}

	// Token: 0x04000499 RID: 1177
	[SerializeField]
	private NavMeshAgent2D _agent;

	// Token: 0x0400049A RID: 1178
	[SerializeField]
	private EnumGO<Direction> _facingDirection;

	// Token: 0x0400049B RID: 1179
	[SerializeField]
	private EnumSO<GameState> _currentGameState;

	// Token: 0x0400049C RID: 1180
	[SerializeField]
	private List<BoolSO> _blockers;
}
