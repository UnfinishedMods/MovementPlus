using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200003C RID: 60
public class LobbyAchievement : MonoBehaviour
{
	// Token: 0x0600014E RID: 334 RVA: 0x0000763C File Offset: 0x0000583C
	private void Start()
	{
		this._canvasAchievement.SetActive(false);
		this.SetupAchievementDesc();
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00007650 File Offset: 0x00005850
	private void Update()
	{
		if (this._isUiOpen && Input.GetButton("Cancel"))
		{
			this.CloseStoreUI();
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0000766C File Offset: 0x0000586C
	public void SetupAchievementDesc()
	{
		this._achievementData = SaveData.LoadAchievementDataFromJSON();
		int num = 0;
		for (int i = 0; i < this._achievements.Length; i++)
		{
			this._titles[i].text = this._achievements[i].title;
			this._description[i].text = this._achievements[i].description;
		}
		if (this._achievementData._firstSteps.isCompleted)
		{
			this._imageAchievement[0].sprite = this._achievements[0].spriteComplete;
			this._imageBorder[0].color = this._colorCompleted;
			this._completedText[0].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[0].sprite = this._achievements[0].spriteUncompleted;
		}
		if (this._achievementData._speedrun.isCompleted)
		{
			this._imageAchievement[1].sprite = this._achievements[1].spriteComplete;
			this._imageBorder[1].color = this._colorCompleted;
			this._completedText[1].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[1].sprite = this._achievements[1].spriteUncompleted;
		}
		if (this._achievementData._openSesame.isCompleted)
		{
			this._imageAchievement[2].sprite = this._achievements[2].spriteComplete;
			this._imageBorder[2].color = this._colorCompleted;
			this._completedText[2].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[2].sprite = this._achievements[2].spriteUncompleted;
		}
		if (this._achievementData._touchGrass.isCompleted)
		{
			this._imageAchievement[3].sprite = this._achievements[3].spriteComplete;
			this._imageBorder[3].color = this._colorCompleted;
			this._completedText[3].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[3].sprite = this._achievements[3].spriteUncompleted;
		}
		if (this._achievementData._buggyAffair.isCompleted)
		{
			this._imageAchievement[4].sprite = this._achievements[4].spriteComplete;
			this._imageBorder[4].color = this._colorCompleted;
			this._completedText[4].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[4].sprite = this._achievements[4].spriteUncompleted;
		}
		if (this._achievementData._fasterFaster.isCompleted)
		{
			this._imageAchievement[5].sprite = this._achievements[5].spriteComplete;
			this._imageBorder[5].color = this._colorCompleted;
			this._completedText[5].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[5].sprite = this._achievements[5].spriteUncompleted;
		}
		if (this._achievementData._plumberDemise.isCompleted)
		{
			this._imageAchievement[6].sprite = this._achievements[6].spriteComplete;
			this._imageBorder[6].color = this._colorCompleted;
			this._completedText[6].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[6].sprite = this._achievements[6].spriteUncompleted;
		}
		if (this._achievementData._endlessPit.isCompleted)
		{
			this._imageAchievement[7].sprite = this._achievements[7].spriteComplete;
			this._imageBorder[7].color = this._colorCompleted;
			this._completedText[7].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[7].sprite = this._achievements[7].spriteUncompleted;
		}
		if (this._achievementData._partWhereLost.isCompleted)
		{
			this._imageAchievement[8].sprite = this._achievements[8].spriteComplete;
			this._imageBorder[8].color = this._colorCompleted;
			this._completedText[8].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[8].sprite = this._achievements[8].spriteUncompleted;
		}
		if (this._achievementData._casino.isCompleted)
		{
			this._imageAchievement[9].sprite = this._achievements[9].spriteComplete;
			this._imageBorder[9].color = this._colorCompleted;
			this._completedText[9].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[9].sprite = this._achievements[9].spriteUncompleted;
		}
		if (this._achievementData._bobbleHead.isCompleted)
		{
			this._imageAchievement[10].sprite = this._achievements[10].spriteComplete;
			this._imageBorder[10].color = this._colorCompleted;
			this._completedText[10].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[10].sprite = this._achievements[10].spriteUncompleted;
		}
		if (this._achievementData._releaseGame.isCompleted)
		{
			this._imageAchievement[11].sprite = this._achievements[11].spriteComplete;
			this._imageBorder[11].color = this._colorCompleted;
			this._completedText[11].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[11].sprite = this._achievements[11].spriteUncompleted;
		}
		if (this._achievementData._completeGame.isCompleted)
		{
			this._imageAchievement[12].sprite = this._achievements[12].spriteComplete;
			this._imageBorder[12].color = this._colorCompleted;
			this._completedText[12].SetActive(true);
			num++;
		}
		else
		{
			this._imageAchievement[12].sprite = this._achievements[12].spriteUncompleted;
		}
		this._textAchievementAmount.text = "[" + num.ToString() + "/13]";
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00007C90 File Offset: 0x00005E90
	public void OpenAchievementUI()
	{
		this._canvasAchievement.SetActive(true);
		this._isUiOpen = true;
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		if (this._pauseMenu.GetIsPauseMenuOpen())
		{
			this._pauseMenu.ClosePauseMenu();
		}
		this._pauseMenu.SetCanOpenMenu(false);
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		this._interactbleButton.SetActive(false);
		this._audioSource.PlayOneShot(this._uiOpenSound);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00007D20 File Offset: 0x00005F20
	public void CloseStoreUI()
	{
		this._canvasAchievement.SetActive(false);
		this._isUiOpen = false;
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		this._pauseMenu.SetCanOpenMenu(true);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this._audioSource.PlayOneShot(this._uiCloseSound);
		this._interactbleButton.SetActive(true);
	}

	// Token: 0x04000201 RID: 513
	[SerializeField]
	private GameObject _canvasAchievement;

	// Token: 0x04000202 RID: 514
	[SerializeField]
	private GameObject _interactbleButton;

	// Token: 0x04000203 RID: 515
	[SerializeField]
	private AudioClip _uiOpenSound;

	// Token: 0x04000204 RID: 516
	[SerializeField]
	private AudioClip _uiCloseSound;

	// Token: 0x04000205 RID: 517
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x04000206 RID: 518
	[SerializeField]
	private PauseMenu _pauseMenu;

	// Token: 0x04000207 RID: 519
	[Header("Achievement Slots")]
	[SerializeField]
	private TextMeshProUGUI _textAchievementAmount;

	// Token: 0x04000208 RID: 520
	[SerializeField]
	private Color _colorCompleted;

	// Token: 0x04000209 RID: 521
	[SerializeField]
	private AchievementObject[] _achievements;

	// Token: 0x0400020A RID: 522
	[SerializeField]
	private Image[] _imageAchievement;

	// Token: 0x0400020B RID: 523
	[SerializeField]
	private Image[] _imageBorder;

	// Token: 0x0400020C RID: 524
	[SerializeField]
	private TextMeshProUGUI[] _titles;

	// Token: 0x0400020D RID: 525
	[SerializeField]
	private TextMeshProUGUI[] _description;

	// Token: 0x0400020E RID: 526
	[SerializeField]
	private GameObject[] _completedText;

	// Token: 0x0400020F RID: 527
	private bool _isUiOpen;

	// Token: 0x04000210 RID: 528
	private AchievementData _achievementData;
}
