using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000197 RID: 407
	[DisallowMultipleComponent]
	public class SetRigidbodySolverIterations : MonoBehaviour
	{
		// Token: 0x06000A89 RID: 2697 RVA: 0x0002BEEC File Offset: 0x0002A0EC
		private void Awake()
		{
			Rigidbody[] componentsInChildren = base.GetComponentsInChildren<Rigidbody>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].solverIterations = this.solverIterations;
			}
		}

		// Token: 0x04000943 RID: 2371
		public int solverIterations = 30;
	}
}
