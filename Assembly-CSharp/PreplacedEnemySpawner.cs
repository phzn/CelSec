using System;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000D5 RID: 213
public class PreplacedEnemySpawner : MonoBehaviour
{
	// Token: 0x06000628 RID: 1576 RVA: 0x0001B8F0 File Offset: 0x00019AF0
	private void Update()
	{
		if (this._enemyGO == null)
		{
			if (this._enemySpawned)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			Vector2 vector = new Vector2(base.transform.position.x, base.transform.position.y);
			bool flag;
			if (this._shape == PreplacedEnemySpawner.SpawnWindowShape.Rectangle)
			{
				float num = Mathf.Abs(vector.x - this._playerPosition.value.x);
				float num2 = Mathf.Abs(vector.y - this._playerPosition.value.y);
				float x = this._spawnWindowInnerHalfExtents.x;
				float y = this._spawnWindowInnerHalfExtents.y;
				float num3 = this._spawnWindowInnerHalfExtents.x + this._spawnWindowPadding;
				float num4 = this._spawnWindowInnerHalfExtents.y + this._spawnWindowPadding;
				flag = num <= num3 && num2 <= num4 && (num >= x || num2 >= y);
			}
			else
			{
				float num5 = Vector2.Distance(vector, this._playerPosition.value);
				float num6 = this._spawnWindowInnerRadius + this._spawnWindowPadding;
				flag = num5 >= this._spawnWindowInnerRadius && num5 <= num6;
			}
			if (flag)
			{
				this.Spawn();
				this._outOfRangeTimer = 0f;
				return;
			}
		}
		else if (this._enemyGO.DistanceTo(this._playerPosition.value) > this._rangeFromEnemyToDespawn)
		{
			this._outOfRangeTimer += Time.deltaTime;
			if (this._outOfRangeTimer >= this._despawnDelayy)
			{
				this.Despawn();
				this._enemySpawned = false;
				return;
			}
		}
		else
		{
			this._outOfRangeTimer = 0f;
		}
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x0001BA97 File Offset: 0x00019C97
	public void Spawn()
	{
		this._enemyGO = Object.Instantiate<GameObject>(this._enemyPrefab, base.transform.position, Quaternion.identity);
		this._enemySpawned = true;
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x0001BAC1 File Offset: 0x00019CC1
	public void Despawn()
	{
		Object.Destroy(this._enemyGO);
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x0001BACE File Offset: 0x00019CCE
	public void SetPrefab(GameObject prefab)
	{
		if (!Application.isEditor && !Application.isPlaying && Application.isPlaying)
		{
			return;
		}
		this._enemyPrefab = prefab;
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x0001BAF0 File Offset: 0x00019CF0
	private void OnDrawGizmosSelected()
	{
		Vector3 position = base.transform.position;
		if (this._shape == PreplacedEnemySpawner.SpawnWindowShape.Rectangle)
		{
			Gizmos.color = Color.yellow;
			Vector3 vector = new Vector3(this._spawnWindowInnerHalfExtents.x * 2f, this._spawnWindowInnerHalfExtents.y * 2f, 0f);
			Gizmos.DrawWireCube(position, vector);
			float num = this._spawnWindowInnerHalfExtents.x + this._spawnWindowPadding;
			float num2 = this._spawnWindowInnerHalfExtents.y + this._spawnWindowPadding;
			Gizmos.color = Color.red;
			Vector3 vector2 = new Vector3(num * 2f, num2 * 2f, 0f);
			Gizmos.DrawWireCube(position, vector2);
			return;
		}
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(position, this._spawnWindowInnerRadius);
		Gizmos.color = Color.red;
		float num3 = this._spawnWindowInnerRadius + this._spawnWindowPadding;
		Gizmos.DrawWireSphere(position, num3);
	}

	// Token: 0x0400051E RID: 1310
	[SerializeField]
	private GameObject _enemyPrefab;

	// Token: 0x0400051F RID: 1311
	[SerializeField]
	private PreplacedEnemySpawner.SpawnWindowShape _shape;

	// Token: 0x04000520 RID: 1312
	[SerializeField]
	private Vector2 _spawnWindowInnerHalfExtents = Vector2.one * 10f;

	// Token: 0x04000521 RID: 1313
	[SerializeField]
	private float _spawnWindowInnerRadius = 10f;

	// Token: 0x04000522 RID: 1314
	[SerializeField]
	private float _spawnWindowPadding = 2f;

	// Token: 0x04000523 RID: 1315
	[SerializeField]
	private float _rangeFromEnemyToDespawn = 20f;

	// Token: 0x04000524 RID: 1316
	[SerializeField]
	private float _despawnDelayy = 1f;

	// Token: 0x04000525 RID: 1317
	[SerializeField]
	private Vector2SO _playerPosition;

	// Token: 0x04000526 RID: 1318
	private GameObject _enemyGO;

	// Token: 0x04000527 RID: 1319
	private bool _enemySpawned;

	// Token: 0x04000528 RID: 1320
	private float _outOfRangeTimer;

	// Token: 0x02000220 RID: 544
	public enum SpawnWindowShape
	{
		// Token: 0x04000AD8 RID: 2776
		Rectangle,
		// Token: 0x04000AD9 RID: 2777
		Circle
	}
}
