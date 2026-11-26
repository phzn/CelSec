using System;
using MEC;
using QuickLog;
using UnityEngine;
using UnityEngine.SceneManagement;
using WorkflowSO;

// Token: 0x020000CC RID: 204
public class PlayerCheckpointComponent : MonoBehaviour, ILoggable
{
	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x060005EB RID: 1515 RVA: 0x0001A533 File Offset: 0x00018733
	// (set) Token: 0x060005EC RID: 1516 RVA: 0x0001A53B File Offset: 0x0001873B
	public bool debugMessages { get; private set; }

	// Token: 0x060005ED RID: 1517 RVA: 0x0001A544 File Offset: 0x00018744
	private void OnEnable()
	{
		Timing.CallDelayed(0.01f, delegate
		{
			this.LoadCheckpoint();
			string name = SceneManager.GetActiveScene().name;
			if (name.Contains("Level_"))
			{
				this._savedScene.SetSceneName(name);
			}
		});
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x0001A560 File Offset: 0x00018760
	public void SetCheckpoint(GameObject checkpointGO)
	{
		this.Log(string.Format("Setting player checkpoint position: {0}", checkpointGO.transform.position), "SetCheckpoint");
		this._save.SetVector2("PlayerCheckpointPosition", checkpointGO.transform.position);
		this._savedScene.SetSceneName(SceneManager.GetActiveScene().name);
		this.Log("Saving current scene: " + SceneManager.GetActiveScene().name, "SetCheckpoint");
		this._save.SetString("Scene", SceneManager.GetActiveScene().name);
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x0001A60C File Offset: 0x0001880C
	public void LoadCheckpoint()
	{
		string @string = this._save.GetString("Scene", "");
		if (@string != SceneManager.GetActiveScene().name)
		{
			this.Log(string.Concat(new string[]
			{
				"Saved scene was ",
				@string,
				", but current scene is ",
				SceneManager.GetActiveScene().name,
				". Aborting"
			}), "LoadCheckpoint");
			return;
		}
		Vector2 vector;
		if (this._save.TryGetVector2("PlayerCheckpointPosition", out vector))
		{
			this.Log(string.Format("Loaded player position: {0}", vector), "LoadCheckpoint");
			this.Entity().transform.position = vector;
			Event<Void> onCheckpointLoaded = this._onCheckpointLoaded;
			if (onCheckpointLoaded == null)
			{
				return;
			}
			onCheckpointLoaded.Invoke();
		}
	}

	// Token: 0x040004EC RID: 1260
	[SerializeField]
	private SaveSO _save;

	// Token: 0x040004ED RID: 1261
	[SerializeField]
	private SceneSO _savedScene;

	// Token: 0x040004EE RID: 1262
	[SerializeField]
	private Event<Void> _onCheckpointLoaded;
}
