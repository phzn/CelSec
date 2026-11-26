using System;
using UnityEngine.Playables;
using WorkflowSO;

// Token: 0x02000009 RID: 9
public class BoolSOControlBehaviour : PlayableBehaviour
{
	// Token: 0x06000020 RID: 32 RVA: 0x000026ED File Offset: 0x000008ED
	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (this.variable == null || this.valueWasSet)
		{
			return;
		}
		this.variable.value = this.valueToSet;
		this.valueWasSet = true;
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0000271E File Offset: 0x0000091E
	public override void OnPlayableCreate(Playable playable)
	{
		this.valueWasSet = false;
	}

	// Token: 0x0400001F RID: 31
	public BoolSO variable;

	// Token: 0x04000020 RID: 32
	public bool valueToSet;

	// Token: 0x04000021 RID: 33
	private bool valueWasSet;
}
