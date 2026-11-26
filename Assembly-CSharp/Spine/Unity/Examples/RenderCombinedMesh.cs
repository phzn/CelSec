using System;
using System.Linq;
using UnityEngine;

namespace Spine.Unity.Examples
{
	// Token: 0x02000194 RID: 404
	[ExecuteAlways]
	public class RenderCombinedMesh : MonoBehaviour
	{
		// Token: 0x06000A71 RID: 2673 RVA: 0x0002B5C0 File Offset: 0x000297C0
		protected void GatherRenderers()
		{
			this.referenceRenderers = base.GetComponentsInChildren<MeshRenderer>();
			if (this.referenceRenderers.Length == 0 || (this.referenceRenderers.Length == 1 && this.referenceRenderers[0].gameObject == base.gameObject))
			{
				Transform parent = base.transform.parent;
				if (parent)
				{
					this.referenceRenderers = parent.GetComponentsInChildren<MeshRenderer>();
				}
			}
			this.referenceRenderers = this.referenceRenderers.Where<MeshRenderer>((MeshRenderer val, int idx) => val.gameObject != base.gameObject && val.enabled).ToArray<MeshRenderer>();
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0002B64C File Offset: 0x0002984C
		private void Awake()
		{
			if (this.skeletonRenderer == null)
			{
				this.skeletonRenderer = base.GetComponentInParent<SkeletonRenderer>();
			}
			if (this.referenceRenderers == null || this.referenceRenderers.Length == 0)
			{
				this.GatherRenderers();
			}
			if (this.renderSeparator == null)
			{
				if (this.skeletonRenderer)
				{
					this.renderSeparator = this.skeletonRenderer.GetComponent<SkeletonRenderSeparator>();
				}
				else
				{
					this.renderSeparator = base.GetComponentInParent<SkeletonRenderSeparator>();
				}
			}
			int num = this.referenceRenderers.Length;
			this.referenceMeshFilters = new MeshFilter[num];
			for (int i = 0; i < num; i++)
			{
				this.referenceMeshFilters[i] = this.referenceRenderers[i].GetComponent<MeshFilter>();
			}
			this.ownRenderer = base.GetComponent<MeshRenderer>();
			if (this.ownRenderer == null)
			{
				this.ownRenderer = base.gameObject.AddComponent<MeshRenderer>();
			}
			this.ownMeshFilter = base.GetComponent<MeshFilter>();
			if (this.ownMeshFilter == null)
			{
				this.ownMeshFilter = base.gameObject.AddComponent<MeshFilter>();
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0002B750 File Offset: 0x00029950
		private void OnEnable()
		{
			if (this.skeletonRenderer)
			{
				this.skeletonRenderer.OnMeshAndMaterialsUpdated -= this.UpdateOnCallback;
				this.skeletonRenderer.OnMeshAndMaterialsUpdated += this.UpdateOnCallback;
				this.updateViaSkeletonCallback = true;
			}
			if (this.renderSeparator)
			{
				this.renderSeparator.OnMeshAndMaterialsUpdated -= this.UpdateOnCallback;
				this.renderSeparator.OnMeshAndMaterialsUpdated += this.UpdateOnCallback;
				this.updateViaSkeletonCallback = true;
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0002B7E4 File Offset: 0x000299E4
		private void OnDisable()
		{
			if (this.skeletonRenderer)
			{
				this.skeletonRenderer.OnMeshAndMaterialsUpdated -= this.UpdateOnCallback;
			}
			if (this.renderSeparator)
			{
				this.renderSeparator.OnMeshAndMaterialsUpdated -= this.UpdateOnCallback;
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0002B83C File Offset: 0x00029A3C
		private void OnDestroy()
		{
			for (int i = 0; i < 2; i++)
			{
				Object.Destroy(this.doubleBufferedMesh.GetNext());
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0002B865 File Offset: 0x00029A65
		private void LateUpdate()
		{
			if (this.updateViaSkeletonCallback)
			{
				return;
			}
			this.UpdateMesh();
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0002B876 File Offset: 0x00029A76
		private void UpdateOnCallback(SkeletonRenderer r)
		{
			this.UpdateMesh();
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0002B880 File Offset: 0x00029A80
		protected void EnsureBufferSizes(int combinedVertexCount, int combinedIndexCount)
		{
			if (this.positionBuffer == null)
			{
				this.positionBuffer = new ExposedList<Vector3>(combinedVertexCount);
				this.uvBuffer = new ExposedList<Vector2>(combinedVertexCount);
				this.colorBuffer = new ExposedList<Color32>(combinedVertexCount);
				this.indexBuffer = new ExposedList<int>(combinedIndexCount);
			}
			if (this.positionBuffer.Count != combinedVertexCount)
			{
				this.positionBuffer.Resize(combinedVertexCount);
				this.uvBuffer.Resize(combinedVertexCount);
				this.colorBuffer.Resize(combinedVertexCount);
			}
			if (this.indexBuffer.Count != combinedIndexCount)
			{
				this.indexBuffer.Resize(combinedIndexCount);
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0002B918 File Offset: 0x00029B18
		private void InitMesh()
		{
			if (this.doubleBufferedMesh == null)
			{
				this.doubleBufferedMesh = new DoubleBuffered<Mesh>();
				for (int i = 0; i < 2; i++)
				{
					Mesh next = this.doubleBufferedMesh.GetNext();
					next.MarkDynamic();
					next.name = "RenderCombinedMesh" + i.ToString();
					next.subMeshCount = 1;
				}
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0002B974 File Offset: 0x00029B74
		private void UpdateMesh()
		{
			this.InitMesh();
			int num = 0;
			int num2 = 0;
			this.GetCombinedMeshInfo(ref num, ref num2);
			this.EnsureBufferSizes(num, num2);
			int num3 = 0;
			int num4 = 0;
			int i = 0;
			int num5 = this.referenceMeshFilters.Length;
			while (i < num5)
			{
				Mesh sharedMesh = this.referenceMeshFilters[i].sharedMesh;
				if (!(sharedMesh == null))
				{
					int vertexCount = sharedMesh.vertexCount;
					Vector3[] vertices = sharedMesh.vertices;
					Vector2[] uv = sharedMesh.uv;
					Array colors = sharedMesh.colors32;
					Array.Copy(vertices, 0, this.positionBuffer.Items, num3, vertexCount);
					Array.Copy(uv, 0, this.uvBuffer.Items, num3, vertexCount);
					Array.Copy(colors, 0, this.colorBuffer.Items, num3, vertexCount);
					int j = 0;
					int subMeshCount = sharedMesh.subMeshCount;
					while (j < subMeshCount)
					{
						int indexCount = (int)sharedMesh.GetIndexCount(j);
						int[] indices = sharedMesh.GetIndices(j);
						int[] items = this.indexBuffer.Items;
						for (int k = 0; k < indexCount; k++)
						{
							items[k + num4] = indices[k] + num3;
						}
						num4 += indexCount;
						j++;
					}
					num3 += vertexCount;
				}
				i++;
			}
			Mesh next = this.doubleBufferedMesh.GetNext();
			next.Clear();
			next.SetVertices(this.positionBuffer.Items, 0, this.positionBuffer.Count);
			next.SetUVs(0, this.uvBuffer.Items, 0, this.uvBuffer.Count);
			next.SetColors(this.colorBuffer.Items, 0, this.colorBuffer.Count);
			next.SetTriangles(this.indexBuffer.Items, 0, this.indexBuffer.Count, 0, true, 0);
			this.ownMeshFilter.sharedMesh = next;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0002BB44 File Offset: 0x00029D44
		private void GetCombinedMeshInfo(ref int vertexCount, ref int indexCount)
		{
			int i = 0;
			int num = this.referenceMeshFilters.Length;
			while (i < num)
			{
				Mesh sharedMesh = this.referenceMeshFilters[i].sharedMesh;
				if (!(sharedMesh == null))
				{
					vertexCount += sharedMesh.vertexCount;
					int j = 0;
					int subMeshCount = sharedMesh.subMeshCount;
					while (j < subMeshCount)
					{
						indexCount += (int)sharedMesh.GetIndexCount(j);
						j++;
					}
				}
				i++;
			}
		}

		// Token: 0x04000924 RID: 2340
		public SkeletonRenderer skeletonRenderer;

		// Token: 0x04000925 RID: 2341
		public SkeletonRenderSeparator renderSeparator;

		// Token: 0x04000926 RID: 2342
		public MeshRenderer[] referenceRenderers;

		// Token: 0x04000927 RID: 2343
		private bool updateViaSkeletonCallback;

		// Token: 0x04000928 RID: 2344
		private MeshFilter[] referenceMeshFilters;

		// Token: 0x04000929 RID: 2345
		private MeshRenderer ownRenderer;

		// Token: 0x0400092A RID: 2346
		private MeshFilter ownMeshFilter;

		// Token: 0x0400092B RID: 2347
		protected DoubleBuffered<Mesh> doubleBufferedMesh;

		// Token: 0x0400092C RID: 2348
		protected ExposedList<Vector3> positionBuffer;

		// Token: 0x0400092D RID: 2349
		protected ExposedList<Color32> colorBuffer;

		// Token: 0x0400092E RID: 2350
		protected ExposedList<Vector2> uvBuffer;

		// Token: 0x0400092F RID: 2351
		protected ExposedList<int> indexBuffer;
	}
}
