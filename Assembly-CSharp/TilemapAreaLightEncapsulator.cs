using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Token: 0x0200012F RID: 303
public class TilemapAreaLightEncapsulator : MonoBehaviour
{
	// Token: 0x06000819 RID: 2073 RVA: 0x000224E4 File Offset: 0x000206E4
	[ContextMenu("Update Light Shape to Encapsulate Tilemap")]
	private void OnValidate()
	{
		this.areaLight = base.GetComponent<Light2D>();
		Transform transform = base.transform.parent.GetAllDescendants().FirstOrDefault<Transform>((Transform x) => x.name == "Collision");
		this.targetTilemap = ((transform != null) ? transform.GetComponent<Tilemap>() : null);
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x00022544 File Offset: 0x00020744
	public void UpdateLightShape()
	{
		if (this.areaLight == null)
		{
			Debug.LogError("Area Light is not assigned.", this);
			return;
		}
		if (this.targetTilemap == null)
		{
			Debug.LogError("Target Tilemap is not assigned.", this);
			return;
		}
		if (this.areaLight.lightType != Light2D.LightType.Freeform)
		{
			Debug.LogWarning("Assigned Area Light is not of type 'Freeform'. Please change its type.", this.areaLight);
			return;
		}
		Bounds localBounds = this.targetTilemap.localBounds;
		Vector3 min = localBounds.min;
		Vector3 max = localBounds.max;
		Vector3 center = localBounds.center;
		bool flag = localBounds.size == Vector3.zero;
		float num;
		float num2;
		float num3;
		float num4;
		if (flag)
		{
			if (Mathf.Approximately(this.padding, 0f))
			{
				Debug.LogWarning("Target Tilemap is empty and padding is zero. Light shape will be collapsed at the Tilemap's local bounds center.", this);
			}
			else
			{
				Debug.Log("Target Tilemap appears to be empty. Light shape will be based on its local bounds center and padding.", this);
			}
			num = center.x - this.padding;
			num2 = center.y - this.padding;
			num3 = center.x + this.padding;
			num4 = center.y + this.padding;
		}
		else
		{
			num = min.x - this.padding;
			num2 = min.y - this.padding;
			num3 = max.x + this.padding;
			num4 = max.y + this.padding;
		}
		if (num > num3)
		{
			num = (num3 = (flag ? center.x : ((min.x + max.x) / 2f)));
		}
		if (num2 > num4)
		{
			num2 = (num4 = (flag ? center.y : ((min.y + max.y) / 2f)));
		}
		Vector3[] array = new Vector3[]
		{
			new Vector3(num, num2, 0f),
			new Vector3(num3, num2, 0f),
			new Vector3(num3, num4, 0f),
			new Vector3(num, num4, 0f)
		};
		Vector3[] array2 = new Vector3[4];
		for (int i = 0; i < 4; i++)
		{
			array2[i] = this.targetTilemap.transform.TransformPoint(array[i]);
		}
		Vector3[] array3 = new Vector3[4];
		for (int j = 0; j < 4; j++)
		{
			array3[j] = this.areaLight.transform.InverseTransformPoint(array2[j]);
			array3[j].z = 0f;
		}
		this.SetLightShape(array3);
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x000227C6 File Offset: 0x000209C6
	private void SetLightShape(Vector3[] shapePath)
	{
		this.areaLight.SetShapePath(shapePath);
	}

	// Token: 0x040006CA RID: 1738
	[Tooltip("The 2D Freeform Area Light to modify.")]
	public Light2D areaLight;

	// Token: 0x040006CB RID: 1739
	[Tooltip("The Tilemap whose content the light should encapsulate.")]
	public Tilemap targetTilemap;

	// Token: 0x040006CC RID: 1740
	[Tooltip("Padding to add around the tilemap bounds. Positive values expand, negative values shrink. Measured in the Tilemap's local units.")]
	public float padding = 1f;
}
