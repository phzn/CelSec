using System;
using UnityEngine;
using UnityEngine.Playables;
using WorkflowSO;

// Token: 0x0200000A RID: 10
public class BoolSOControlClip : PlayableAsset
{
	// Token: 0x06000023 RID: 35 RVA: 0x00002730 File Offset: 0x00000930
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<BoolSOControlBehaviour> scriptPlayable = ScriptPlayable<BoolSOControlBehaviour>.Create(graph, 0);
		BoolSOControlBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.variable = this.variable;
		behaviour.valueToSet = this.valueToSet;
		return scriptPlayable;
	}

	// Token: 0x04000022 RID: 34
	[Tooltip("The ScriptableObject variable to change.")]
	public BoolSO variable;

	// Token: 0x04000023 RID: 35
	[Tooltip("The value to set the variable to when this clip starts.")]
	public bool valueToSet;
}
