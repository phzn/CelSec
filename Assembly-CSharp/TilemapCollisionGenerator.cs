using System;
using System.Collections.Generic;
using ExtEvents;
using UnityEngine;
using UnityEngine.Tilemaps;

// Token: 0x02000130 RID: 304
public class TilemapCollisionGenerator : MonoBehaviour
{
	// Token: 0x0600081D RID: 2077 RVA: 0x000227E8 File Offset: 0x000209E8
	public void GenerateBorders()
	{
		if (this.borderThickness <= 0)
		{
			this.colliderTilemapToDrawOn.ClearAllTiles();
			return;
		}
		this.colliderTilemapToDrawOn.ClearAllTiles();
		BoundsInt cellBounds = this.roomTilemapToOutline.cellBounds;
		if (cellBounds.size.x == 0 && cellBounds.size.y == 0 && cellBounds.size.z == 0)
		{
			return;
		}
		List<Vector3Int> list = new List<Vector3Int>();
		for (int i = cellBounds.xMin; i < cellBounds.xMax; i++)
		{
			for (int j = cellBounds.yMin; j < cellBounds.yMax; j++)
			{
				Vector3Int vector3Int = new Vector3Int(i, j, cellBounds.zMin);
				if (this.roomTilemapToOutline.HasTile(vector3Int))
				{
					list.Add(vector3Int);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
		foreach (Vector3Int vector3Int2 in list)
		{
			for (int k = -this.borderThickness; k <= this.borderThickness; k++)
			{
				for (int l = -this.borderThickness; l <= this.borderThickness; l++)
				{
					Vector3Int vector3Int3 = new Vector3Int(vector3Int2.x + k, vector3Int2.y + l, vector3Int2.z);
					if (!this.roomTilemapToOutline.HasTile(vector3Int3))
					{
						hashSet.Add(vector3Int3);
					}
				}
			}
		}
		foreach (Vector3Int vector3Int4 in hashSet)
		{
			this.colliderTilemapToDrawOn.SetTile(vector3Int4, this.borderTile);
		}
		ExtEvent onGenerate = this._OnGenerate;
		if (onGenerate == null)
		{
			return;
		}
		onGenerate.Invoke();
	}

	// Token: 0x040006CD RID: 1741
	[SerializeField]
	private Tilemap roomTilemapToOutline;

	// Token: 0x040006CE RID: 1742
	[SerializeField]
	private Tilemap colliderTilemapToDrawOn;

	// Token: 0x040006CF RID: 1743
	[SerializeField]
	private Tile borderTile;

	// Token: 0x040006D0 RID: 1744
	[SerializeField]
	private ExtEvent _OnGenerate;

	// Token: 0x040006D1 RID: 1745
	[SerializeField]
	[Range(0f, 10f)]
	private int borderThickness = 6;
}
