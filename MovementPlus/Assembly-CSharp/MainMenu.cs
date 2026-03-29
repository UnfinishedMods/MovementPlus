using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class MainMenu : MonoBehaviour
{
	// Token: 0x06000169 RID: 361 RVA: 0x00008A73 File Offset: 0x00006C73
	private void Start()
	{
		this._mainMenuCanvas.SetActive(false);
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		this._optionMenu.SetGraphicsOption();
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		SpeedrunningStats.isRunning = 0;
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00008AA9 File Offset: 0x00006CA9
	private void Update()
	{
		if (Input.GetButtonDown("Cancel"))
		{
			return;
		}
		if (Input.anyKeyDown && this.isSplashScreenOpen)
		{
			this.ContinueSplashScreen();
		}
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00008ACD File Offset: 0x00006CCD
	private void ContinueSplashScreen()
	{
		Debug.Log("ZoomingOutToMainMenu");
		this._animatorCamera.SetTrigger("ZoomOutSplash");
		this._pressAnyButtonCanvas.SetActive(false);
		this.isSplashScreenOpen = false;
		this._mainMenuCanvas.SetActive(true);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00008B08 File Offset: 0x00006D08
	private void BackToSplashScreen()
	{
		this.isSplashScreenOpen = true;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00008B11 File Offset: 0x00006D11
	public void StartGame()
	{
		base.StartCoroutine(this.CoroutineStartGame());
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00008B20 File Offset: 0x00006D20
	public void QuitGame()
	{
		Application.Quit();
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00008B27 File Offset: 0x00006D27
	private IEnumerator CoroutineStartGame()
	{
		Debug.Log("Starting the game");
		this._uiAudioSource.PlayOneShot(this._uiBeep);
		UIManager.instance.FadeIn(4f);
		GameManager.instance.gameObject.GetComponent<AudioManager>().FadeOutSounds();
		SpeedrunningStats.isRunning = 1;
		SpeedrunningStats.totalTime = 0.0;
		this._mainMenuCanvas.SetActive(false);
		this._animatorCamera.SetTrigger("ZoomInComputer");
		yield return new WaitForSeconds(3f);
		if (this._playerData.levels[0].levelCompleted)
		{
			this._sceneHandler.LoadScene(2);
		}
		else
		{
			this._sceneHandler.LoadScene(1);
		}
		yield break;
	}

	// Token: 0x0400023F RID: 575
	[SerializeField]
	private SceneHandler _sceneHandler;

	// Token: 0x04000240 RID: 576
	[SerializeField]
	private Animator _animatorCamera;

	// Token: 0x04000241 RID: 577
	[SerializeField]
	private GameObject _pressAnyButtonCanvas;

	// Token: 0x04000242 RID: 578
	[SerializeField]
	private GameObject _mainMenuCanvas;

	// Token: 0x04000243 RID: 579
	[Header("Audio")]
	[SerializeField]
	private AudioSource _uiAudioSource;

	// Token: 0x04000244 RID: 580
	[SerializeField]
	private AudioClip _uiBeep;

	// Token: 0x04000245 RID: 581
	[SerializeField]
	private OptionMenu _optionMenu;

	// Token: 0x04000246 RID: 582
	private bool isSplashScreenOpen = true;

	// Token: 0x04000247 RID: 583
	private PlayerData _playerData;
}
