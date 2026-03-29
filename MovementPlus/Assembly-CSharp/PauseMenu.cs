using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x0200004A RID: 74
public class PauseMenu : MonoBehaviour
{
	// Token: 0x060001A8 RID: 424 RVA: 0x0000ADC2 File Offset: 0x00008FC2
	public void SetCanOpenMenu(bool state)
	{
		if (state)
		{
			base.StartCoroutine(this.CoroutineDelayOpenMenu(state));
			return;
		}
		this.canOpenMenu = state;
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000ADDD File Offset: 0x00008FDD
	private IEnumerator CoroutineDelayOpenMenu(bool state)
	{
		yield return new WaitForSeconds(0.5f);
		this.canOpenMenu = state;
		yield break;
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000ADF3 File Offset: 0x00008FF3
	public bool GetIsPauseMenuOpen()
	{
		return this.isPauseMenuOpen;
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000ADFC File Offset: 0x00008FFC
	private void Start()
	{
		this._canvasPauseMenu.SetActive(false);
		this.canOpenMenu = true;
		PauseMenu.staticCanOpenMenu = true;
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		if (!this._playerData.levels[0].levelCompleted)
		{
			this._buttonReturnToLobby.interactable = false;
		}
		if (SceneManager.GetActiveScene().buildIndex >= 3)
		{
			this.textBugs.gameObject.SetActive(true);
			return;
		}
		this.textBugs.gameObject.SetActive(false);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000AE80 File Offset: 0x00009080
	private void Update()
	{
		if (this._isActive && this.canOpenMenu && PauseMenu.staticCanOpenMenu && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
		{
			if (this.isPauseMenuOpen)
			{
				this.ClosePauseMenu();
				return;
			}
			this.OpenPauseMenu();
		}
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000AEC0 File Offset: 0x000090C0
	public void OpenPauseMenu()
	{
		this._canvasPauseMenu.SetActive(true);
		this.isPauseMenuOpen = true;
		Time.timeScale = 0f;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		this.UpdateBugsAmount();
		this._isActive = true;
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000AF13 File Offset: 0x00009113
	public void ClosePauseMenu()
	{
		this._canvasPauseMenu.SetActive(false);
		Time.timeScale = 1f;
		this.isPauseMenuOpen = false;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000AF4E File Offset: 0x0000914E
	public void OpenOptionMenu()
	{
		this._optionMenu.OpenOptionFromPause();
		this._isActive = false;
		this._canvasPauseMenu.SetActive(false);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000AF6E File Offset: 0x0000916E
	public void GoToMainMenu()
	{
		this.ClosePauseMenu();
		GameManager.instance._sceneHandler.LoadScene(0);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000AF86 File Offset: 0x00009186
	public void GoToLevelSelect()
	{
		this.ClosePauseMenu();
		GameManager.instance._sceneHandler.LoadScene(2);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000AFA0 File Offset: 0x000091A0
	public void RestartLevel()
	{
		this.ClosePauseMenu();
		GameManager.instance._sceneHandler.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000AFCF File Offset: 0x000091CF
	public void OpenDiscordLink()
	{
		Application.OpenURL("https://discord.gg/SGYtq5tRwn");
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000AFDB File Offset: 0x000091DB
	public void CloseTheGame()
	{
		Application.Quit();
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000AFE4 File Offset: 0x000091E4
	private void UpdateBugsAmount()
	{
		if (SceneManager.GetActiveScene().buildIndex <= 2)
		{
			return;
		}
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		int num = 0;
		if (this._playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundFirst)
		{
			num++;
		}
		if (this._playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundSecond)
		{
			num++;
		}
		if (this._playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundThird)
		{
			num++;
		}
		this.textBugs.text = num.ToString() + "/3";
	}

	// Token: 0x04000287 RID: 647
	[SerializeField]
	private bool _isActive = true;

	// Token: 0x04000288 RID: 648
	[SerializeField]
	private GameObject _canvasPauseMenu;

	// Token: 0x04000289 RID: 649
	[SerializeField]
	private OptionMenu _optionMenu;

	// Token: 0x0400028A RID: 650
	[SerializeField]
	private Button _buttonReturnToLobby;

	// Token: 0x0400028B RID: 651
	[SerializeField]
	private TextMeshProUGUI textBugs;

	// Token: 0x0400028C RID: 652
	private bool isPauseMenuOpen;

	// Token: 0x0400028D RID: 653
	private bool canOpenMenu = true;

	// Token: 0x0400028E RID: 654
	public static bool staticCanOpenMenu = true;

	// Token: 0x0400028F RID: 655
	private PlayerData _playerData;
}
