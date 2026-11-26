using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Spine.Unity.Prototyping
{
	// Token: 0x02000191 RID: 401
	public class SpineEventUnityHandler : MonoBehaviour
	{
		// Token: 0x06000A67 RID: 2663 RVA: 0x0002B23C File Offset: 0x0002943C
		private void Start()
		{
			if (this.skeletonComponent == null)
			{
				this.skeletonComponent = base.GetComponent<ISkeletonComponent>();
			}
			if (this.skeletonComponent == null)
			{
				return;
			}
			if (this.animationStateComponent == null)
			{
				this.animationStateComponent = this.skeletonComponent as IAnimationStateComponent;
			}
			if (this.animationStateComponent == null)
			{
				return;
			}
			Skeleton skeleton = this.skeletonComponent.Skeleton;
			if (skeleton == null)
			{
				return;
			}
			SkeletonData data = skeleton.Data;
			AnimationState animationState = this.animationStateComponent.AnimationState;
			using (List<SpineEventUnityHandler.EventPair>.Enumerator enumerator = this.events.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SpineEventUnityHandler.EventPair ep = enumerator.Current;
					EventData eventData = data.FindEvent(ep.spineEvent);
					ep.eventDelegate = ep.eventDelegate ?? delegate(TrackEntry trackEntry, Event e)
					{
						if (e.Data == eventData)
						{
							ep.unityHandler.Invoke();
						}
					};
					animationState.Event += ep.eventDelegate;
				}
			}
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0002B34C File Offset: 0x0002954C
		private void OnDestroy()
		{
			if (this.animationStateComponent == null)
			{
				this.animationStateComponent = base.GetComponent<IAnimationStateComponent>();
			}
			if (this.animationStateComponent.IsNullOrDestroyed())
			{
				return;
			}
			AnimationState animationState = this.animationStateComponent.AnimationState;
			foreach (SpineEventUnityHandler.EventPair eventPair in this.events)
			{
				if (eventPair.eventDelegate != null)
				{
					animationState.Event -= eventPair.eventDelegate;
				}
				eventPair.eventDelegate = null;
			}
		}

		// Token: 0x04000916 RID: 2326
		public List<SpineEventUnityHandler.EventPair> events = new List<SpineEventUnityHandler.EventPair>();

		// Token: 0x04000917 RID: 2327
		private ISkeletonComponent skeletonComponent;

		// Token: 0x04000918 RID: 2328
		private IAnimationStateComponent animationStateComponent;

		// Token: 0x02000296 RID: 662
		[Serializable]
		public class EventPair
		{
			// Token: 0x04000C0C RID: 3084
			[SpineEvent("", "", true, false, false)]
			public string spineEvent;

			// Token: 0x04000C0D RID: 3085
			public UnityEvent unityHandler;

			// Token: 0x04000C0E RID: 3086
			public AnimationState.TrackEntryEventDelegate eventDelegate;
		}
	}
}
