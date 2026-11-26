using System;
using QuickLog;
using UnityEngine;
using WorkflowSO;

// Token: 0x020000CB RID: 203
public class PlayerAnimationComponent : MonoBehaviour, ILoggable
{
	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001A025 File Offset: 0x00018225
	// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001A02D File Offset: 0x0001822D
	public bool debugMessages { get; private set; }

	// Token: 0x060005DF RID: 1503 RVA: 0x0001A036 File Offset: 0x00018236
	private static float StruggleLoops(string entityId)
	{
		if (!(entityId == "HypnotizedMan") && !(entityId == "RobotQuadriped"))
		{
			return 3f;
		}
		return 1f;
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x0001A05D File Offset: 0x0001825D
	private static bool AlwaysPlaysFullStruggle(string entityId)
	{
		return entityId == "Barnacle" || entityId == "RobotQuadriped";
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x0001A07C File Offset: 0x0001827C
	private void OnEnable()
	{
		this._inSexAnimation = false;
		this._onRapeSexStart.Register(new Action<Entity>(this.PlaySexAnimation));
		this._onRapeStop.Register(new Action(this.StopSexStruggleAnimation));
		this._onPlayerOrgasm.Register(new Action(this.TriggerPlayerOrgasm));
		this._onEnemyOrgasm.Register(new Action(this.TriggerEnemyOrgasm));
		this._currentWeapon.OnChange_Register(new Action<Weapon>(this.UpdateReloadSpeed), true);
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x0001A104 File Offset: 0x00018304
	private void OnDisable()
	{
		this._inSexAnimation = false;
		this._onRapeSexStart.Unregister(new Action<Entity>(this.PlaySexAnimation));
		this._onRapeStop.Unregister(new Action(this.StopSexStruggleAnimation));
		this._onPlayerOrgasm.Unregister(new Action(this.TriggerPlayerOrgasm));
		this._onEnemyOrgasm.Unregister(new Action(this.TriggerEnemyOrgasm));
		this._currentWeapon.OnChange_Unregister(new Action<Weapon>(this.UpdateReloadSpeed));
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x0001A18C File Offset: 0x0001838C
	private void LateUpdate()
	{
		float num = (this._isFacingForward.value ? this._rigidbody.velocity.x : (-this._rigidbody.velocity.x));
		if (Mathf.Abs(num) <= 0.1f)
		{
			num = 0f;
		}
		this._smoothedMoveSpeedCurrent = Mathf.SmoothDamp(this._smoothedMoveSpeedCurrent, num, ref this._smoothedMoveSpeedVelocity, this._moveSpeedSmoothTime);
		this._animator.SetFloat("MoveSpeed", this._smoothedMoveSpeedCurrent);
		this._animator.SetFloat("AbsMoveSpeed", Mathf.Abs(this._smoothedMoveSpeedCurrent));
		this._animator.SetBool("IsFalling", this._isFalling.value);
		this._animator.SetBool("IsKnockedDown", this._isKnockedDown.value);
		this._animator.SetFloat("verticalVelocity", this._rigidbody.velocity.y);
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x0001A284 File Offset: 0x00018484
	public void UpdateReloadSpeed(Weapon newWeapon)
	{
		if (newWeapon == null)
		{
			return;
		}
		float value = newWeapon.reloadTime.value;
		float num = 1.33f / value;
		this._animator.SetFloat("ReloadSpeed", num);
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x0001A2C0 File Offset: 0x000184C0
	public void PlayBirthAnimation(Entity fatherEntity)
	{
		this.Log(string.Format("{0}", fatherEntity.id), "PlayBirthAnimation");
		string text = "Birth_" + fatherEntity.id.value;
		this._animator.PlayValidated(text, 7, 0f);
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x0001A310 File Offset: 0x00018510
	private void PlaySexAnimation(Entity raperEntity)
	{
		this.Log(string.Format("{0}", raperEntity.id), "PlaySexAnimation");
		string text = (this._inSexAnimation ? "Stage1" : "Struggle");
		string text2 = raperEntity.id.value + "_" + text;
		float num = 0f;
		if (text == "Struggle" && !PlayerAnimationComponent.AlwaysPlaysFullStruggle(raperEntity.id.value))
		{
			num = Mathf.Lerp(PlayerAnimationComponent.StruggleLoops(raperEntity.id.value) - 0.0001f, 0f, this._playerClothingPercentage.value);
			if (raperEntity.id.value == "HypnotizedMan")
			{
				num = Mathf.Min(num, 0.465f);
			}
		}
		this._animator.PlayValidated(text2, 4, num);
		this._animator.SetLayerWeight(1, 0f);
		this._animator.SetLayerWeight(3, 0f);
		this._animator.Update(0f);
		this._inSexAnimation = true;
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x0001A420 File Offset: 0x00018620
	private void StopSexStruggleAnimation()
	{
		this._inSexAnimation = false;
		this._animator.PlayValidated("StruggleSexStop", 4, 0f);
		this._animator.SetLayerWeight(1, 1f);
		this._animator.SetLayerWeight(3, 1f);
		this._animator.Update(0f);
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0001A47C File Offset: 0x0001867C
	private void TriggerEnemyOrgasm()
	{
		Raper value = this._currentRaper.value;
		if (value == null)
		{
			return;
		}
		string text = value.Entity().id.value + "_Creampie";
		this._animator.PlayValidated(text, 4, 0f);
		this._animator.SetLayerWeight(1, 0f);
		this._animator.SetLayerWeight(3, 0f);
		this._animator.Update(0f);
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x0001A4FE File Offset: 0x000186FE
	private void TriggerPlayerOrgasm()
	{
		this._animator.SetTrigger("OnPlayerOrgasm");
		this._animator.Update(0f);
	}

	// Token: 0x040004D3 RID: 1235
	[SerializeField]
	private Rigidbody2D _rigidbody;

	// Token: 0x040004D4 RID: 1236
	[SerializeField]
	private Animator _animator;

	// Token: 0x040004D5 RID: 1237
	[SerializeField]
	private BoolGO _isFacingForward;

	// Token: 0x040004D6 RID: 1238
	[SerializeField]
	private BoolGO _isFalling;

	// Token: 0x040004D7 RID: 1239
	[SerializeField]
	private BoolSO _isKnockedDown;

	// Token: 0x040004D8 RID: 1240
	[SerializeField]
	private BoolRef _isSprinting;

	// Token: 0x040004D9 RID: 1241
	[SerializeField]
	private Event<Entity> _onRapeSexStart;

	// Token: 0x040004DA RID: 1242
	[SerializeField]
	private Event<Entity> _onRapeStartResist;

	// Token: 0x040004DB RID: 1243
	[SerializeField]
	private Event<Entity> _onRapeStop;

	// Token: 0x040004DC RID: 1244
	[SerializeField]
	private Event<Void> _onPlayerOrgasm;

	// Token: 0x040004DD RID: 1245
	[SerializeField]
	private Event<Void> _onEnemyOrgasm;

	// Token: 0x040004DE RID: 1246
	[SerializeField]
	private ReferenceSO<Raper> _currentRaper;

	// Token: 0x040004DF RID: 1247
	[SerializeField]
	private FloatSO _playerClothingPercentage;

	// Token: 0x040004E0 RID: 1248
	[SerializeField]
	private ReferenceSO<Weapon> _currentWeapon;

	// Token: 0x040004E2 RID: 1250
	private float _smoothedMoveSpeedCurrent;

	// Token: 0x040004E3 RID: 1251
	private float _smoothedMoveSpeedVelocity;

	// Token: 0x040004E4 RID: 1252
	[SerializeField]
	private float _moveSpeedSmoothTime = 0.2f;

	// Token: 0x040004E5 RID: 1253
	private bool _inSexAnimation;

	// Token: 0x040004E6 RID: 1254
	private const string HypnotizedManId = "HypnotizedMan";

	// Token: 0x040004E7 RID: 1255
	private const string RobotQuadripedId = "RobotQuadriped";

	// Token: 0x040004E8 RID: 1256
	private const string BarnacleId = "Barnacle";

	// Token: 0x040004E9 RID: 1257
	private const float DefaultStruggleLoops = 3f;

	// Token: 0x040004EA RID: 1258
	private const float SinglePlayStruggleLoops = 1f;

	// Token: 0x040004EB RID: 1259
	private const float HypnotizedManMaxStruggleProgress = 0.465f;
}
