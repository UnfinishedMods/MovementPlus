using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200000C RID: 12
public class AchievementManager : MonoBehaviour
{
	// Token: 0x0600003D RID: 61 RVA: 0x000037A9 File Offset: 0x000019A9
	private void Start()
	{
		this._achievementData = SaveData.LoadAchievementDataFromJSON();
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		this.UnlockSteamAchievementSafety();
		this.TryUnlockAskForRefund();
		this.UnlockCompleteGame();
	}

	// Token: 0x0600003E RID: 62 RVA: 0x000037D4 File Offset: 0x000019D4
	private void UnlockSteamAchievementSafety()
	{
		if (!this.isDemoVersion)
		{
			if (this._achievementData._firstSteps.isCompleted)
			{
				SteamScript.WinAchievement("firstSteps");
			}
			if (this._achievementData._releaseGame.isCompleted)
			{
				SteamScript.WinAchievement("finishedGame");
			}
			if (this._achievementData._touchGrass.isCompleted)
			{
				SteamScript.WinAchievement("touchGrass");
			}
			if (this._achievementData._openSesame.isCompleted)
			{
				SteamScript.WinAchievement("openSesame");
			}
			if (this._achievementData._speedrun.isCompleted)
			{
				SteamScript.WinAchievement("askForRefund");
			}
			if (this._achievementData._buggyAffair.isCompleted)
			{
				SteamScript.WinAchievement("buggyAffair");
			}
			if (this._achievementData._fasterFaster.isCompleted)
			{
				SteamScript.WinAchievement("fasterFaster");
			}
			if (this._achievementData._plumberDemise.isCompleted)
			{
				SteamScript.WinAchievement("plumberDemise");
			}
			if (this._achievementData._endlessPit.isCompleted)
			{
				SteamScript.WinAchievement("endlessPit");
			}
			if (this._achievementData._partWhereLost.isCompleted)
			{
				SteamScript.WinAchievement("partWhereLost");
			}
			if (this._achievementData._casino.isCompleted)
			{
				SteamScript.WinAchievement("casino");
			}
			if (this._achievementData._bobbleHead.isCompleted)
			{
				SteamScript.WinAchievement("bobbleHead");
			}
			if (this._achievementData._completeGame.isCompleted)
			{
				SteamScript.WinAchievement("completeGame");
			}
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00003958 File Offset: 0x00001B58
	private void ShowAchievement(Achievement _achievement)
	{
		this._textTitle.text = _achievement.title;
		this._textDescription.text = _achievement.description;
		base.StartCoroutine(this.CoroutineAchievement());
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00003989 File Offset: 0x00001B89
	private IEnumerator CoroutineAchievement()
	{
		this._animAchievement.SetTrigger("Show");
		this._audioSource.PlayOneShot(this._soundClip);
		yield return new WaitForSeconds(14f);
		yield break;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00003998 File Offset: 0x00001B98
	public void UnlockFirstStep()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._firstSteps.isCompleted)
		{
			this.ShowAchievement(this._achievementData._firstSteps);
			this._achievementData._firstSteps.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("firstSteps");
		}
	}

	// Token: 0x06000042 RID: 66 RVA: 0x000039F8 File Offset: 0x00001BF8
	public void UnlockBigRedButton()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._releaseGame.isCompleted)
		{
			this.ShowAchievement(this._achievementData._releaseGame);
			this._achievementData._releaseGame.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("finishedGame");
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00003A58 File Offset: 0x00001C58
	public void UnlockTouchGrass()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._touchGrass.isCompleted)
		{
			this.ShowAchievement(this._achievementData._touchGrass);
			this._achievementData._touchGrass.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("touchGrass");
		}
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00003AB8 File Offset: 0x00001CB8
	public void UnlockOpenSesame()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._openSesame.isCompleted)
		{
			this.ShowAchievement(this._achievementData._openSesame);
			this._achievementData._openSesame.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("openSesame");
		}
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00003B18 File Offset: 0x00001D18
	public void TryUnlockAskForRefund()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._speedrun.isCompleted)
		{
			float num = 0f;
			int num2 = 0;
			int num3 = 1;
			while ((float)num3 <= this.numberOfLevel)
			{
				if (this._playerData.levels[num3].levelCompleted)
				{
					num2++;
					num += this._playerData.levels[num3].msTimeCompleted;
				}
				num3++;
			}
			Debug.Log("Try to unlock speedrun");
			Debug.Log(num2);
			Debug.Log(num);
			if ((float)num2 >= this.numberOfLevel && num <= 1800f)
			{
				this.ShowAchievement(this._achievementData._speedrun);
				this._achievementData._speedrun.isCompleted = true;
				SaveData.SaveAchievementDataToJSON(this._achievementData);
				SteamScript.WinAchievement("askForRefund");
			}
		}
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00003BF4 File Offset: 0x00001DF4
	public void UnlockBuggyAffair()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._buggyAffair.isCompleted)
		{
			this._playerData = SaveData.LoadPlayerDataFromJSON();
			int num = 1;
			while ((float)num <= this.numberOfLevel)
			{
				if (!this._playerData.levels[num].bugFoundFirst || !this._playerData.levels[num].bugFoundSecond || !this._playerData.levels[num].bugFoundThird)
				{
					return;
				}
				num++;
			}
			this.ShowAchievement(this._achievementData._buggyAffair);
			this._achievementData._buggyAffair.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("buggyAffair");
		}
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00003CB0 File Offset: 0x00001EB0
	public void UnlockFasterFaster()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._fasterFaster.isCompleted)
		{
			this.ShowAchievement(this._achievementData._fasterFaster);
			this._achievementData._fasterFaster.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("fasterFaster");
		}
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00003D10 File Offset: 0x00001F10
	public void UnlockPlumberDemise()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._plumberDemise.isCompleted)
		{
			this.ShowAchievement(this._achievementData._plumberDemise);
			this._achievementData._plumberDemise.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("plumberDemise");
		}
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00003D70 File Offset: 0x00001F70
	public void UnlockEndlessPit()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._endlessPit.isCompleted && (SceneManager.GetActiveScene().buildIndex == 17 || SceneManager.GetActiveScene().buildIndex == 5))
		{
			this.ShowAchievement(this._achievementData._endlessPit);
			this._achievementData._endlessPit.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("endlessPit");
		}
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00003DF0 File Offset: 0x00001FF0
	public void UnlockPartWhereLost()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._partWhereLost.isCompleted)
		{
			this.ShowAchievement(this._achievementData._partWhereLost);
			this._achievementData._partWhereLost.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("partWhereLost");
		}
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00003E50 File Offset: 0x00002050
	public void UnlockCasino()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._casino.isCompleted)
		{
			this.ShowAchievement(this._achievementData._casino);
			this._achievementData._casino.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("casino");
		}
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00003EB0 File Offset: 0x000020B0
	public void UnlockBobbleHead()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._bobbleHead.isCompleted)
		{
			this.ShowAchievement(this._achievementData._bobbleHead);
			this._achievementData._bobbleHead.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("bobbleHead");
		}
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00003F10 File Offset: 0x00002110
	public void UnlockCompleteGame()
	{
		if (this.isDemoVersion)
		{
			return;
		}
		if (!this._achievementData._firstSteps.isCompleted)
		{
			return;
		}
		if (!this._achievementData._speedrun.isCompleted)
		{
			return;
		}
		if (!this._achievementData._openSesame.isCompleted)
		{
			return;
		}
		if (!this._achievementData._touchGrass.isCompleted)
		{
			return;
		}
		if (!this._achievementData._buggyAffair.isCompleted)
		{
			return;
		}
		if (!this._achievementData._fasterFaster.isCompleted)
		{
			return;
		}
		if (!this._achievementData._plumberDemise.isCompleted)
		{
			return;
		}
		if (!this._achievementData._endlessPit.isCompleted)
		{
			return;
		}
		if (!this._achievementData._partWhereLost.isCompleted)
		{
			return;
		}
		if (!this._achievementData._casino.isCompleted)
		{
			return;
		}
		if (!this._achievementData._bobbleHead.isCompleted)
		{
			return;
		}
		if (!this._achievementData._releaseGame.isCompleted)
		{
			return;
		}
		if (!this._achievementData._completeGame.isCompleted)
		{
			this.ShowAchievement(this._achievementData._completeGame);
			this._achievementData._completeGame.isCompleted = true;
			SaveData.SaveAchievementDataToJSON(this._achievementData);
			SteamScript.WinAchievement("completeGame");
		}
	}

	// Token: 0x0400007E RID: 126
	[SerializeField]
	private Animator _animAchievement;

	// Token: 0x0400007F RID: 127
	[SerializeField]
	private TextMeshProUGUI _textTitle;

	// Token: 0x04000080 RID: 128
	[SerializeField]
	private TextMeshProUGUI _textDescription;

	// Token: 0x04000081 RID: 129
	[SerializeField]
	private AudioClip _soundClip;

	// Token: 0x04000082 RID: 130
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x04000083 RID: 131
	private AchievementData _achievementData;

	// Token: 0x04000084 RID: 132
	private PlayerData _playerData;

	// Token: 0x04000085 RID: 133
	private bool isDemoVersion;

	// Token: 0x04000086 RID: 134
	private float numberOfLevel = 15f;
}
