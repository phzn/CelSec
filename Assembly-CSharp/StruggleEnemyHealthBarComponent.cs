using System;
using System.Collections.Generic;
using System.Linq;
using ExtEvents;
using UnityEngine;
using WorkflowSO;

// Token: 0x02000127 RID: 295
public class StruggleEnemyHealthBarComponent : MonoBehaviour
{
	// Token: 0x060007E9 RID: 2025 RVA: 0x00021C8E File Offset: 0x0001FE8E
	private void Awake()
	{
		if (this._canvas != null)
		{
			this._authoredLocalY = this._canvas.transform.localPosition.y;
		}
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00021CBC File Offset: 0x0001FEBC
	public void SetHeightOffset(float offset)
	{
		if (this._canvas == null)
		{
			return;
		}
		Vector3 localPosition = this._canvas.transform.localPosition;
		this._canvas.transform.localPosition = new Vector3(localPosition.x, this._authoredLocalY + offset, localPosition.z);
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x00021D14 File Offset: 0x0001FF14
	private void Update()
	{
		if (this._currentRaper.value == null)
		{
			this._canvas.gameObject.SetActive(false);
			return;
		}
		Entity entity = this._currentRaper.value.Entity();
		if (this._idsOfEntitiesWithoutHealthbar.Contains(entity.id))
		{
			this._canvas.gameObject.SetActive(false);
			return;
		}
		Damageable damageable = ((entity != null) ? entity.GetAllNullable<Damageable>().FirstOrDefault<Damageable>() : null);
		if (damageable == null)
		{
			this._canvas.gameObject.SetActive(false);
			return;
		}
		this._currentHealth.value = damageable.healthCurrent.value;
		this._currentMaxHealth.value = damageable.healthMax.value;
		if ((float)this.previousHealth != this._currentHealth.value)
		{
			this.previousHealth = (int)this._currentHealth.value;
			if (this._currentHealth.value > 0f)
			{
				ExtEvent onRaperHealthChange = this._OnRaperHealthChange;
				if (onRaperHealthChange == null)
				{
					return;
				}
				onRaperHealthChange.Invoke();
			}
		}
	}

	// Token: 0x040006A6 RID: 1702
	[SerializeField]
	private ReferenceSO<Raper> _currentRaper;

	// Token: 0x040006A7 RID: 1703
	[SerializeField]
	private FloatGO _currentHealth;

	// Token: 0x040006A8 RID: 1704
	[SerializeField]
	private FloatGO _currentMaxHealth;

	// Token: 0x040006A9 RID: 1705
	[SerializeField]
	private ExtEvent _OnRaperHealthChange;

	// Token: 0x040006AA RID: 1706
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x040006AB RID: 1707
	[SerializeField]
	private List<StringSO> _idsOfEntitiesWithoutHealthbar;

	// Token: 0x040006AC RID: 1708
	private float _authoredLocalY;

	// Token: 0x040006AD RID: 1709
	private int previousHealth;
}
