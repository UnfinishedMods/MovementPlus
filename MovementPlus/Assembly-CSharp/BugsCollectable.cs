using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000013 RID: 19
public class BugsCollectable : MonoBehaviour
{
	// Token: 0x06000066 RID: 102 RVA: 0x0000447C File Offset: 0x0000267C
	private void Start()
	{
		base.gameObject.SetActive(true);
		switch (this._bugId)
		{
		case 0:
			if (SaveData.LoadPlayerDataFromJSON().levels[GameManager.instance.GetLevelNumber()].bugFoundFirst)
			{
				this._visual.SetActive(false);
				this._visualInvisible.SetActive(true);
				this._wasTaken = true;
				return;
			}
			break;
		case 1:
			if (SaveData.LoadPlayerDataFromJSON().levels[GameManager.instance.GetLevelNumber()].bugFoundSecond)
			{
				this._visual.SetActive(false);
				this._visualInvisible.SetActive(true);
				this._wasTaken = true;
				return;
			}
			break;
		case 2:
			if (SaveData.LoadPlayerDataFromJSON().levels[GameManager.instance.GetLevelNumber()].bugFoundThird)
			{
				this._visual.SetActive(false);
				this._visualInvisible.SetActive(true);
				this._wasTaken = true;
				return;
			}
			break;
		default:
			base.gameObject.SetActive(true);
			break;
		}
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00004578 File Offset: 0x00002778
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag != "Player")
		{
			return;
		}
		SpeedrunningStats.bugsCounter++;
		SpeedrunningStats.bugsArray[GameManager.instance.GetLevelNumber() - 1, this._bugId] = true;
		if (this._wasTaken)
		{
			this._visualInvisible.SetActive(false);
			this._audioSource.PlayOneShot(this._soundTake);
			this._particule.Play(true);
			this._collider.enabled = false;
			UIManager.instance.ShowBugsAmount();
			GameManager.instance.gameObject.GetComponent<AchievementManager>().UnlockBuggyAffair();
			return;
		}
		this._wasTaken = true;
		this._particule.Play(true);
		this._audioSource.PlayOneShot(this._soundTake);
		this._collider.enabled = false;
		this._visual.SetActive(false);
		this._visualInvisible.SetActive(false);
		base.StartCoroutine(this.CoroutineUnlockAchievement());
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00004672 File Offset: 0x00002872
	private IEnumerator CoroutineUnlockAchievement()
	{
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		switch (this._bugId)
		{
		case 0:
			playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundFirst = true;
			break;
		case 1:
			playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundSecond = true;
			break;
		case 2:
			playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundThird = true;
			break;
		}
		SaveData.SavePlayerDataToJSON(playerData);
		yield return null;
		UIManager.instance.ShowBugsAmount();
		yield return null;
		GameManager.instance.gameObject.GetComponent<AchievementManager>().UnlockBuggyAffair();
		yield break;
	}

	// Token: 0x0400009A RID: 154
	[Header("To assign")]
	[SerializeField]
	private int _bugId;

	// Token: 0x0400009B RID: 155
	[Header("Prefab")]
	[SerializeField]
	private ParticleSystem _particule;

	// Token: 0x0400009C RID: 156
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x0400009D RID: 157
	[SerializeField]
	private AudioClip _soundTake;

	// Token: 0x0400009E RID: 158
	[SerializeField]
	private Collider _collider;

	// Token: 0x0400009F RID: 159
	[SerializeField]
	private GameObject _visual;

	// Token: 0x040000A0 RID: 160
	[SerializeField]
	private GameObject _visualInvisible;

	// Token: 0x040000A1 RID: 161
	private bool _wasTaken;
}
