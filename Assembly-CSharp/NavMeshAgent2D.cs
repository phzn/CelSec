using System;
using QuickLog;
using UnityEngine;
using UnityEngine.AI;
using WorkflowSO;

// Token: 0x020000B9 RID: 185
public class NavMeshAgent2D : MonoBehaviour, ILoggable, IKnockbackable
{
	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000568 RID: 1384 RVA: 0x00019117 File Offset: 0x00017317
	// (set) Token: 0x06000569 RID: 1385 RVA: 0x0001911F File Offset: 0x0001731F
	public bool debugMessages { get; private set; }

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x0600056A RID: 1386 RVA: 0x00019128 File Offset: 0x00017328
	// (set) Token: 0x0600056B RID: 1387 RVA: 0x00019135 File Offset: 0x00017335
	public float speed
	{
		get
		{
			return this._agent.speed;
		}
		set
		{
			this._agent.speed = value;
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x0600056C RID: 1388 RVA: 0x00019143 File Offset: 0x00017343
	// (set) Token: 0x0600056D RID: 1389 RVA: 0x00019150 File Offset: 0x00017350
	public float acceleration
	{
		get
		{
			return this._agent.acceleration;
		}
		set
		{
			this._agent.acceleration = value;
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x0600056E RID: 1390 RVA: 0x0001915E File Offset: 0x0001735E
	public bool hasPath
	{
		get
		{
			return this._agent.hasPath;
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001916B File Offset: 0x0001736B
	public Vector2 velocity
	{
		get
		{
			return this._agent.velocity;
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001917D File Offset: 0x0001737D
	public Vector2 desiredVelocity
	{
		get
		{
			return this._agent.desiredVelocity;
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001918F File Offset: 0x0001738F
	public NavMeshPath path
	{
		get
		{
			return this._agent.path;
		}
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06000572 RID: 1394 RVA: 0x0001919C File Offset: 0x0001739C
	public Vector2 destination
	{
		get
		{
			return this._agent.destination;
		}
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x000191AE File Offset: 0x000173AE
	private void OnValidate()
	{
		this._agent = ((this._agent != null) ? this._agent : base.GetComponentInParent<NavMeshAgent>());
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x000191D4 File Offset: 0x000173D4
	private void Awake()
	{
		this._agent = ((this._agent != null) ? this._agent : base.GetComponentInParent<NavMeshAgent>());
		this._startZ = base.transform.position.z;
		this._agent.updateUpAxis = false;
		this._agent.updateRotation = false;
		this._agent.speed = this._speed.value;
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x00019248 File Offset: 0x00017448
	private void FixedUpdate()
	{
		if (this._debugDrawPath)
		{
			for (int i = 0; i < this._agent.path.corners.Length - 1; i++)
			{
				Debug.DrawLine(this._agent.path.corners[i], this._agent.path.corners[i + 1], this._debugPathColor, 0.2f);
			}
		}
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x000192BC File Offset: 0x000174BC
	private void LateUpdate()
	{
		Transform transform = base.transform;
		Vector3 position = base.transform.position;
		float? num = new float?(this._startZ);
		transform.position = position.Copy(null, null, num);
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00019304 File Offset: 0x00017504
	private void OnEnable()
	{
		this._agent.enabled = true;
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00019312 File Offset: 0x00017512
	private void OnDisable()
	{
		this._agent.enabled = false;
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x00019320 File Offset: 0x00017520
	public void Warp(Vector2 position)
	{
		this._agent.Warp(position);
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x00019334 File Offset: 0x00017534
	public bool SetDestination(Component destination)
	{
		NavMeshAgent agent = this._agent;
		Vector3 position = destination.transform.position;
		float? num = new float?(0f);
		return agent.SetDestination(position.Copy(null, null, num));
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x0001937C File Offset: 0x0001757C
	public bool SetDestination(GameObject destination)
	{
		NavMeshAgent agent = this._agent;
		Vector3 position = destination.transform.position;
		float? num = new float?(0f);
		return agent.SetDestination(position.Copy(null, null, num));
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x000193C3 File Offset: 0x000175C3
	public bool SetDestination(Vector2 destination)
	{
		return this._agent.SetDestination(destination);
	}

	// Token: 0x0600057D RID: 1405 RVA: 0x000193D6 File Offset: 0x000175D6
	public bool SetDestination(Vector3 destination)
	{
		return this._agent.SetDestination(destination);
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x000193E4 File Offset: 0x000175E4
	public bool SetDestination(Vector2SO destination)
	{
		bool flag = this._agent.SetDestination(destination.value);
		if (!flag)
		{
			this._agent.gameObject.SetActive(false);
			this._agent.gameObject.SetActive(true);
		}
		return flag;
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x00019424 File Offset: 0x00017624
	public void ClearDestination()
	{
		this.Log(string.Format("{0}", this.Entity()), "ClearDestination");
		if (this._agent.isActiveAndEnabled && this._agent.isOnNavMesh)
		{
			this._agent.ResetPath();
		}
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x00019474 File Offset: 0x00017674
	public bool HasPathTo(Vector3 destination)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (!this._agent.CalculatePath(destination, navMeshPath))
		{
			this.Log(string.Format("{0}: couldn't find a path", this.Entity()), "HasPathTo");
			return false;
		}
		if (navMeshPath.status == NavMeshPathStatus.PathPartial)
		{
			this.Log(string.Format("{0}: found path, but it was incomplete", this.Entity()), "HasPathTo");
			return false;
		}
		this.Log(string.Format("{0}: found path", this.Entity()), "HasPathTo");
		return true;
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x000194F5 File Offset: 0x000176F5
	public void ResetVelocity()
	{
		this._agent.velocity = Vector2.zero;
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x0001950C File Offset: 0x0001770C
	public void DebugKnockback()
	{
		this._agent.velocity += Vector3.left * 5f;
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x00019534 File Offset: 0x00017734
	public void Knockback(KnockbackRequest dto)
	{
		if (base.gameObject != null && this._agent.isActiveAndEnabled && this._agent.isOnNavMesh)
		{
			this._agent.ResetPath();
		}
		this._agent.velocity += dto.force.AsVector3() * this._knockbackMultiplier;
	}

	// Token: 0x04000492 RID: 1170
	[SerializeField]
	private FloatRef _speed;

	// Token: 0x04000493 RID: 1171
	[Space]
	[SerializeField]
	private bool _debugDrawPath;

	// Token: 0x04000494 RID: 1172
	[SerializeField]
	private Color _debugPathColor = Color.green;

	// Token: 0x04000496 RID: 1174
	[SerializeField]
	private NavMeshAgent _agent;

	// Token: 0x04000497 RID: 1175
	[SerializeField]
	private float _knockbackMultiplier = 1f;

	// Token: 0x04000498 RID: 1176
	private float _startZ;
}
