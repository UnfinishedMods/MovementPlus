using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200002D RID: 45
public class GameManager : MonoBehaviour
{
	// Token: 0x17000002 RID: 2
	// (get) Token: 0x060000F2 RID: 242 RVA: 0x000063E3 File Offset: 0x000045E3
	public static GameManager instance
	{
		get
		{
			return GameManager._instance;
		}
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x000063EA File Offset: 0x000045EA
	private void Awake()
	{
		if (GameManager._instance != null && GameManager._instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		GameManager._instance = this;
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00006418 File Offset: 0x00004618
	private void Start()
	{
		if (this._showIntroText)
		{
			UIManager.instance.ShowTitleText(this._roomNumber, this._roomName, this._roomDescription);
		}
		this._outroText.SetActive(false);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this._audioManager = base.GetComponent<AudioManager>();
		if (SceneManager.GetActiveScene().buildIndex != 0)
		{
			this._audioManager.FadeInSounds();
		}
		this._textLevelNumber.text = this._roomNumber.ToString();
		this._textLevelName.text = this._roomName;
		this._textLevelFeedback.text = this._roomResult;
		this._timeSpent = 0f;
		SpeedrunningStats.isLoading = false;
		SpeedrunningStats.levelTime = 0.0;
		SpeedrunningStats.levelID = this._roomNumber;
		if (SceneManager.GetActiveScene().buildIndex != 0)
		{
			SpeedrunningStats.isRunning = 1;
		}
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00006500 File Offset: 0x00004700
	private void Update()
	{
		this._timeSpent = Mathf.Clamp(this._timeSpent + Time.deltaTime, 0f, 5940f);
		SpeedrunningStats.totalTime += (double)Time.deltaTime;
		SpeedrunningStats.levelTime += (double)(Time.deltaTime * this.isLevelRunning);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00006558 File Offset: 0x00004758
	public void FinishLevel()
	{
		if (this._showOutroText)
		{
			base.StartCoroutine(this.CoroutineFinishLevel());
			return;
		}
		if (SceneManager.GetActiveScene().buildIndex == 1)
		{
			PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
			playerData.levels[0].levelCompleted = true;
			SaveData.SavePlayerDataToJSON(playerData);
		}
		this.GoToNextLevel();
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000065A9 File Offset: 0x000047A9
	private IEnumerator CoroutineFinishLevel()
	{
		SpeedrunningStats.isRunning = 2;
		this.isLevelRunning = 0f;
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		this._ms = (this._timeSpent - (float)Mathf.FloorToInt(this._timeSpent)) * 1000f;
		this._second = Mathf.FloorToInt(this._timeSpent) % 60;
		this._min = Mathf.FloorToInt(this._timeSpent) / 60;
		this._textLevelTime.text = string.Concat(new string[]
		{
			this._min.ToString("00"),
			":",
			this._second.ToString("00"),
			":",
			this._ms.ToString("000")
		});
		int num = 0;
		if (playerData.levels[this._roomNumber].bugFoundFirst)
		{
			num++;
		}
		if (playerData.levels[this._roomNumber].bugFoundSecond)
		{
			num++;
		}
		if (playerData.levels[this._roomNumber].bugFoundThird)
		{
			num++;
		}
		this._textLevelBugs.text = num.ToString() + "/3";
		if (this._roomNumber >= 1 && this._roomNumber < 24)
		{
			playerData.levels[this._roomNumber].levelCompleted = true;
			if (playerData.levels[this._roomNumber].msTimeCompleted < 1f)
			{
				playerData.levels[this._roomNumber].msTimeCompleted = this._timeSpent;
			}
			else if (playerData.levels[this._roomNumber].msTimeCompleted > this._timeSpent)
			{
				playerData.levels[this._roomNumber].msTimeCompleted = this._timeSpent;
			}
			SaveData.SavePlayerDataToJSON(playerData);
			base.gameObject.GetComponent<AchievementManager>().TryUnlockAskForRefund();
		}
		PauseMenu.staticCanOpenMenu = false;
		this._outroText.SetActive(true);
		this._outroText.GetComponent<Animator>().SetTrigger("Start");
		this._firstPersonController.ToggleFreezeCamera(true);
		this._firstPersonController.ToggleFreezeMovement(true);
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		while (!Input.GetButton("Submit"))
		{
			yield return null;
		}
		SpeedrunningStats.isRunning = 1;
		this.GoToNextLevel();
		yield break;
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000065B8 File Offset: 0x000047B8
	public void GoToNextLevel()
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.CoroutineNextLevel());
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000065CD File Offset: 0x000047CD
	private IEnumerator CoroutineNextLevel()
	{
		this._audioManager.FadeOutSounds();
		this._outroText.SetActive(false);
		UIManager.instance.FadeIn(5f);
		yield return new WaitForSeconds(2f);
		this._sceneHandler.LoadScene(this._sceneTeleportID);
		yield break;
	}

	// Token: 0x060000FA RID: 250 RVA: 0x000065DC File Offset: 0x000047DC
	public void GoToLevel(int sceneID)
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.CoroutineGoToLevel(sceneID));
	}

	// Token: 0x060000FB RID: 251 RVA: 0x000065F2 File Offset: 0x000047F2
	private IEnumerator CoroutineGoToLevel(int sceneID)
	{
		this._audioManager.FadeOutSounds();
		this._outroText.SetActive(false);
		UIManager.instance.FadeIn(5f);
		yield return new WaitForSeconds(2f);
		this._sceneHandler.LoadScene(sceneID);
		yield break;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00006608 File Offset: 0x00004808
	public string GetLevelName()
	{
		return this._roomName;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00006610 File Offset: 0x00004810
	public int GetLevelNumber()
	{
		return this._roomNumber;
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00006618 File Offset: 0x00004818
	public AudioManager GetAudioManager()
	{
		return this._audioManager;
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00006620 File Offset: 0x00004820
	public void RestartLevel()
	{
		this._sceneHandler.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	// Token: 0x04000178 RID: 376
	private static GameManager _instance;

	// Token: 0x04000179 RID: 377
	public Transform _playerCamera;

	// Token: 0x0400017A RID: 378
	public FirstPersonController _firstPersonController;

	// Token: 0x0400017B RID: 379
	public SceneHandler _sceneHandler;

	// Token: 0x0400017C RID: 380
	public Transform _startPosition;

	// Token: 0x0400017D RID: 381
	[Header("Intro Text")]
	[SerializeField]
	private bool _showIntroText;

	// Token: 0x0400017E RID: 382
	[SerializeField]
	private int _roomNumber = 1;

	// Token: 0x0400017F RID: 383
	[SerializeField]
	private string _roomName = "Tutorial";

	// Token: 0x04000180 RID: 384
	[SerializeField]
	private string _roomDescription = "We always need one!";

	// Token: 0x04000181 RID: 385
	[Header("Outro text")]
	[SerializeField]
	private bool _showOutroText = true;

	// Token: 0x04000182 RID: 386
	[SerializeField]
	[TextArea(5, 10)]
	private string _roomResult = "You now know how to play";

	// Token: 0x04000183 RID: 387
	[SerializeField]
	private int _sceneTeleportID = 1;

	// Token: 0x04000184 RID: 388
	[SerializeField]
	private GameObject _outroText;

	// Token: 0x04000185 RID: 389
	[SerializeField]
	private TextMeshProUGUI _textLevelNumber;

	// Token: 0x04000186 RID: 390
	[SerializeField]
	private TextMeshProUGUI _textLevelName;

	// Token: 0x04000187 RID: 391
	[SerializeField]
	private TextMeshProUGUI _textLevelFeedback;

	// Token: 0x04000188 RID: 392
	[SerializeField]
	private TextMeshProUGUI _textLevelTime;

	// Token: 0x04000189 RID: 393
	[SerializeField]
	private TextMeshProUGUI _textLevelBugs;

	// Token: 0x0400018A RID: 394
	private float _timeSpent;

	// Token: 0x0400018B RID: 395
	private float _ms;

	// Token: 0x0400018C RID: 396
	private int _second;

	// Token: 0x0400018D RID: 397
	private int _min;

	// Token: 0x0400018E RID: 398
	private float isLevelRunning = 1f;

	// Token: 0x0400018F RID: 399
	private AudioManager _audioManager;
}
