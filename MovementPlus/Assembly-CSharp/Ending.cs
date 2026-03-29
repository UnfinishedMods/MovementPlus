using System;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class Ending : MonoBehaviour
{
	// Token: 0x060000BE RID: 190 RVA: 0x000056D8 File Offset: 0x000038D8
	private void Start()
	{
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		if (this._playerData.levels[5].levelCompleted)
		{
			this._triggerMessageOne.gameObject.SetActive(false);
			this._interactionOne.gameObject.SetActive(true);
		}
		else
		{
			this._interactionOne.gameObject.SetActive(false);
		}
		if (this._playerData.levels[10].levelCompleted)
		{
			this._triggerMessageTwo.gameObject.SetActive(false);
			this._interactionTwo.gameObject.SetActive(true);
		}
		else
		{
			this._interactionTwo.gameObject.SetActive(false);
		}
		if (this._playerData.levels[15].levelCompleted)
		{
			this._triggerMessageThree.gameObject.SetActive(false);
			this._interactionThree.gameObject.SetActive(true);
			return;
		}
		this._interactionThree.gameObject.SetActive(false);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x000057CC File Offset: 0x000039CC
	public void RedEndingButton()
	{
		this._endingAnim.SetTrigger("Activate");
		ParticleSystem[] particles = this._particles;
		for (int i = 0; i < particles.Length; i++)
		{
			particles[i].Play();
		}
		GameObject[] balloons = this._balloons;
		for (int i = 0; i < balloons.Length; i++)
		{
			balloons[i].SetActive(true);
		}
		ClappingBot[] clappingBots = this._clappingBots;
		for (int i = 0; i < clappingBots.Length; i++)
		{
			clappingBots[i].ToggleIsPlaySound(true);
		}
		this._audioSource.PlayOneShot(this._partyHornSound);
		this._audioSource.PlayOneShot(this._clappingGroup);
		GameManager.instance.gameObject.GetComponent<AchievementManager>().UnlockBigRedButton();
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00005878 File Offset: 0x00003A78
	public void OpenFirstDoor()
	{
		if (this._playerData.levels[5].levelCompleted)
		{
			this._doorOne.OpenGate();
		}
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00005899 File Offset: 0x00003A99
	public void OpenSecondDoor()
	{
		if (this._playerData.levels[10].levelCompleted)
		{
			this._doorTwo.OpenGate();
		}
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x000058BB File Offset: 0x00003ABB
	public void OpenThirdDoor()
	{
		if (this._playerData.levels[10].levelCompleted)
		{
			this._doorThree.OpenGate();
		}
	}

	// Token: 0x0400010C RID: 268
	[SerializeField]
	private Animator _endingAnim;

	// Token: 0x0400010D RID: 269
	[SerializeField]
	private Gate _doorOne;

	// Token: 0x0400010E RID: 270
	[SerializeField]
	private Gate _doorTwo;

	// Token: 0x0400010F RID: 271
	[SerializeField]
	private Gate _doorThree;

	// Token: 0x04000110 RID: 272
	[SerializeField]
	private TriggerMessage _triggerMessageOne;

	// Token: 0x04000111 RID: 273
	[SerializeField]
	private TriggerMessage _triggerMessageTwo;

	// Token: 0x04000112 RID: 274
	[SerializeField]
	private TriggerMessage _triggerMessageThree;

	// Token: 0x04000113 RID: 275
	[SerializeField]
	private Interaction _interactionOne;

	// Token: 0x04000114 RID: 276
	[SerializeField]
	private Interaction _interactionTwo;

	// Token: 0x04000115 RID: 277
	[SerializeField]
	private Interaction _interactionThree;

	// Token: 0x04000116 RID: 278
	[SerializeField]
	private ParticleSystem[] _particles;

	// Token: 0x04000117 RID: 279
	[SerializeField]
	private GameObject[] _balloons;

	// Token: 0x04000118 RID: 280
	[SerializeField]
	private AudioClip _partyHornSound;

	// Token: 0x04000119 RID: 281
	[SerializeField]
	private AudioClip _clappingGroup;

	// Token: 0x0400011A RID: 282
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x0400011B RID: 283
	[SerializeField]
	private ClappingBot[] _clappingBots;

	// Token: 0x0400011C RID: 284
	private PlayerData _playerData;
}
