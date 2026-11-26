using System;
using ExtEvents;
using UnityEngine;
using UnityEngine.Tilemaps;

// Token: 0x02000132 RID: 306
public class TilemapForegroundGenerator : MonoBehaviour
{
	// Token: 0x06000820 RID: 2080 RVA: 0x000229F0 File Offset: 0x00020BF0
	public void GenerateOverlay()
	{
		this.targetForegroundTilemap.ClearAllTiles();
		BoundsInt cellBounds = this.sourceRoomTilemap.cellBounds;
		if (cellBounds.size.x == 0 && cellBounds.size.y == 0 && cellBounds.size.z == 0)
		{
			return;
		}
		int num = 0;
		for (int i = cellBounds.xMin; i < cellBounds.xMax; i++)
		{
			for (int j = cellBounds.yMin; j < cellBounds.yMax; j++)
			{
				Vector3Int vector3Int = new Vector3Int(i, j, cellBounds.zMin);
				if (this.sourceRoomTilemap.HasTile(vector3Int))
				{
					this.targetForegroundTilemap.SetTile(vector3Int, this.foregroundTile);
					num++;
				}
			}
		}
		ExtEvent onGenerate = this._OnGenerate;
		if (onGenerate == null)
		{
			return;
		}
		onGenerate.Invoke();
	}

	// Token: 0x040006D2 RID: 1746
	[SerializeField]
	private Tile foregroundTile;

	// Token: 0x040006D3 RID: 1747
	[SerializeField]
	private Tilemap sourceRoomTilemap;

	// Token: 0x040006D4 RID: 1748
	[SerializeField]
	private Tilemap targetForegroundTilemap;

	// Token: 0x040006D5 RID: 1749
	[SerializeField]
	private ExtEvent _OnGenerate;
}
