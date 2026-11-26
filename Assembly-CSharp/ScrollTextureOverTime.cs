using System;
using UnityEngine;

// Token: 0x02000176 RID: 374
public class ScrollTextureOverTime : MonoBehaviour
{
	// Token: 0x060009C8 RID: 2504 RVA: 0x00028070 File Offset: 0x00026270
	private void OnValidate()
	{
		if (this._renderer == null)
		{
			this._renderer = base.GetComponent<MeshRenderer>();
		}
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x0002808C File Offset: 0x0002628C
	private void Awake()
	{
		this.currentOffset = this._renderer.material.mainTextureOffset;
		float num = Random.Range(-this._ySpeedRandomness, this._ySpeedRandomness);
		this.scrollSpeed.y = this.scrollSpeed.y + num;
		if (this._randomizeStartProgress)
		{
			this._startProgress = Random.Range(0f, 1f);
		}
		if (this._startProgress > 0f)
		{
			Vector2 mainTextureScale = this._renderer.material.mainTextureScale;
			this.currentOffset += new Vector2(mainTextureScale.x * this._startProgress, mainTextureScale.y * this._startProgress);
			this._renderer.material.mainTextureOffset = this.currentOffset;
		}
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x00028154 File Offset: 0x00026354
	private void Update()
	{
		Vector3 lossyScale = base.transform.lossyScale;
		float num = this.scrollSpeed.x * Time.deltaTime / this._tilingAmountX;
		float num2 = this.scrollSpeed.y * Time.deltaTime / this._tilingAmountX;
		this.currentOffset += new Vector2(num, num2);
		this._renderer.material.mainTextureOffset = this.currentOffset;
		Vector2 vector = new Vector2
		{
			x = (this._tileX ? (lossyScale.x / this._tilingAmountX) : 1f),
			y = (this._tileY ? (lossyScale.z / this._tilingAmountY) : 1f)
		};
		this._renderer.material.mainTextureScale = vector;
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0002822F File Offset: 0x0002642F
	private void OnDestroy()
	{
		Object.Destroy(this._renderer.material);
	}

	// Token: 0x04000861 RID: 2145
	[SerializeField]
	private Vector2 scrollSpeed = new Vector2(0f, -1f);

	// Token: 0x04000862 RID: 2146
	[SerializeField]
	private bool _tileX;

	// Token: 0x04000863 RID: 2147
	[SerializeField]
	private float _tilingAmountX = 1f;

	// Token: 0x04000864 RID: 2148
	[SerializeField]
	private bool _tileY;

	// Token: 0x04000865 RID: 2149
	[SerializeField]
	private float _tilingAmountY = 1f;

	// Token: 0x04000866 RID: 2150
	[SerializeField]
	[Range(0f, 1f)]
	private float _startProgress;

	// Token: 0x04000867 RID: 2151
	[SerializeField]
	private bool _randomizeStartProgress;

	// Token: 0x04000868 RID: 2152
	[SerializeField]
	private float _ySpeedRandomness;

	// Token: 0x04000869 RID: 2153
	private Vector2 currentOffset;

	// Token: 0x0400086A RID: 2154
	[SerializeField]
	private MeshRenderer _renderer;
}
