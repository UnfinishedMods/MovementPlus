using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000047 RID: 71
public class OptionMenu : MonoBehaviour
{
	// Token: 0x0600018F RID: 399 RVA: 0x0000A732 File Offset: 0x00008932
	private void Start()
	{
		this._canvasOptionMenu.SetActive(false);
		this._confirmationResetPrompt.SetActive(false);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000A74C File Offset: 0x0000894C
	private void Update()
	{
		if (this._isPauseMenuActive && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
		{
			this.CloseMenu();
		}
	}

	// Token: 0x06000191 RID: 401 RVA: 0x0000A76E File Offset: 0x0000896E
	public void OpenOptionFromPause()
	{
		this.OpenMenu();
		this._reOpenPauseMenu = true;
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000A77D File Offset: 0x0000897D
	public void OpenOptionFromMainMenu()
	{
		this.OpenMenu();
		this._reOpenPauseMenu = false;
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000A78C File Offset: 0x0000898C
	public void CloseMenu()
	{
		this._canvasOptionMenu.SetActive(false);
		this._confirmationResetPrompt.SetActive(false);
		this._isPauseMenuActive = false;
		if (this._reOpenPauseMenu)
		{
			this._pauseMenu.OpenPauseMenu();
			this._reOpenPauseMenu = false;
		}
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000A7C8 File Offset: 0x000089C8
	private void OpenMenu()
	{
		OptionData optionData = SaveData.LoadOptionsFromJSON();
		this._mouseSensitivitySlider.value = optionData.mouseSensitivity;
		this._volumeSlider.value = optionData.mainVolume;
		this._fullscreenToggle.isOn = optionData.fullScreen;
		this._canvasOptionMenu.SetActive(true);
		this._isPauseMenuActive = true;
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000A824 File Offset: 0x00008A24
	public void SaveOptionsSetting()
	{
		OptionData optionData = SaveData.LoadOptionsFromJSON();
		optionData.mouseSensitivity = this._mouseSensitivitySlider.value;
		optionData.mainVolume = this._volumeSlider.value;
		optionData.fullScreen = this._fullscreenToggle.isOn;
		SaveData.SaveOptionsToJSON(optionData);
		if (GameManager.instance._firstPersonController != null)
		{
			GameManager.instance._firstPersonController.ReloadSettings();
		}
		GameManager.instance.gameObject.GetComponent<AudioManager>().ResetVolume();
		if (optionData.fullScreen)
		{
			Screen.SetResolution(Screen.mainWindowDisplayInfo.width, Screen.mainWindowDisplayInfo.height, true);
		}
		this.CloseMenu();
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000A8CC File Offset: 0x00008ACC
	public void ResetOptions()
	{
		OptionData optionData = SaveData.LoadOptionsFromJSON();
		optionData.mouseSensitivity = 1f;
		optionData.mainVolume = 1f;
		optionData.fullScreen = true;
		SaveData.SaveOptionsToJSON(optionData);
		GameManager.instance._firstPersonController.ReloadSettings();
		GameManager.instance.gameObject.GetComponent<AudioManager>().ResetVolume();
		if (optionData.fullScreen)
		{
			Screen.SetResolution(Screen.mainWindowDisplayInfo.width, Screen.mainWindowDisplayInfo.height, true);
		}
		this.OpenMenu();
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000A94B File Offset: 0x00008B4B
	public void OpenResetSavePrompt()
	{
		this._confirmationResetPrompt.SetActive(true);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000A959 File Offset: 0x00008B59
	public void CloseResetSavePrompt()
	{
		this._confirmationResetPrompt.SetActive(false);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000A967 File Offset: 0x00008B67
	public void ResetSave()
	{
		this.CloseMenu();
		SaveData.ResetPlayerData();
		GameManager.instance._sceneHandler.LoadScene(0);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x0000A984 File Offset: 0x00008B84
	public void CheatGame()
	{
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		for (int i = 0; i < playerData.levels.Length; i++)
		{
			playerData.levels[i].levelCompleted = true;
			playerData.levels[i].bugFoundFirst = true;
			playerData.levels[i].bugFoundSecond = true;
			playerData.levels[i].bugFoundThird = true;
		}
		SaveData.SavePlayerDataToJSON(playerData);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000A9E8 File Offset: 0x00008BE8
	public void SetGraphicsOption()
	{
		if (SaveData.LoadOptionsFromJSON().fullScreen)
		{
			Screen.SetResolution(Screen.mainWindowDisplayInfo.width, Screen.mainWindowDisplayInfo.height, true);
			return;
		}
		Screen.SetResolution(Screen.mainWindowDisplayInfo.width, Screen.mainWindowDisplayInfo.height, false);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x0000AA38 File Offset: 0x00008C38
	public void SaveOptionsSettingWithoutQuit()
	{
		OptionData optionData = SaveData.LoadOptionsFromJSON();
		optionData.mouseSensitivity = this._mouseSensitivitySlider.value;
		optionData.mainVolume = this._volumeSlider.value;
		optionData.fullScreen = this._fullscreenToggle.isOn;
		SaveData.SaveOptionsToJSON(optionData);
		if (GameManager.instance._firstPersonController != null)
		{
			GameManager.instance._firstPersonController.ReloadSettings();
		}
		GameManager.instance.gameObject.GetComponent<AudioManager>().ResetVolume();
		if (optionData.fullScreen)
		{
			Screen.SetResolution(Screen.mainWindowDisplayInfo.width, Screen.mainWindowDisplayInfo.height, true);
			return;
		}
		Screen.SetResolution(Screen.mainWindowDisplayInfo.width, Screen.mainWindowDisplayInfo.height, false);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000AAF4 File Offset: 0x00008CF4
	public void OpenSurveyLink()
	{
		Application.OpenURL("https://forms.gle/pguBeWmsncSiDGvC6");
	}

	// Token: 0x04000276 RID: 630
	[SerializeField]
	private GameObject _canvasOptionMenu;

	// Token: 0x04000277 RID: 631
	[SerializeField]
	private PauseMenu _pauseMenu;

	// Token: 0x04000278 RID: 632
	[SerializeField]
	private Slider _mouseSensitivitySlider;

	// Token: 0x04000279 RID: 633
	[SerializeField]
	private Slider _volumeSlider;

	// Token: 0x0400027A RID: 634
	[SerializeField]
	private Toggle _fullscreenToggle;

	// Token: 0x0400027B RID: 635
	[SerializeField]
	private GameObject _confirmationResetPrompt;

	// Token: 0x0400027C RID: 636
	private bool _isPauseMenuActive;

	// Token: 0x0400027D RID: 637
	private bool _reOpenPauseMenu;
}
