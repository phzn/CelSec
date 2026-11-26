using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;

// Token: 0x02000159 RID: 345
public class Editor_SetPositionConstraintToHeadAutomatically : MonoBehaviour
{
	// Token: 0x06000942 RID: 2370 RVA: 0x00025F34 File Offset: 0x00024134
	private void OnValidate()
	{
		Transform transform = base.transform.root.GetAllDescendants().FirstOrDefault<Transform>((Transform x) => x.name == "Head");
		if (transform == null)
		{
			Object.Destroy(this);
			return;
		}
		PositionConstraint component = base.GetComponent<PositionConstraint>();
		List<ConstraintSource> list = new List<ConstraintSource>
		{
			new ConstraintSource
			{
				sourceTransform = transform,
				weight = 1f
			}
		};
		component.SetSources(list);
		Object.Destroy(this);
	}
}
