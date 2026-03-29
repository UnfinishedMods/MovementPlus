using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200001D RID: 29
public class DemoLobby : MonoBehaviour
{
	// Token: 0x06000099 RID: 153 RVA: 0x00005257 File Offset: 0x00003457
	private void Start()
	{
		this.SpawnDemoCompletion();
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0000525F File Offset: 0x0000345F
	private void SpawnDemoCompletion()
	{
		if (SaveData.LoadPlayerDataFromJSON().levels[5].levelCompleted)
		{
			base.StartCoroutine(this.CoroutineDemo());
			return;
		}
		this.demoBot.SetActive(false);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000528E File Offset: 0x0000348E
	private IEnumerator CoroutineDemo()
	{
		this.demoBot.SetActive(true);
		ParticleSystem[] particles = this._particles;
		for (int i = 0; i < particles.Length; i++)
		{
			particles[i].Play();
		}
		yield return new WaitForSeconds(1f);
		this._audioSource.PlayOneShot(this._partyHornSound);
		yield break;
	}

	// Token: 0x040000E8 RID: 232
	[SerializeField]
	private GameObject demoBot;

	// Token: 0x040000E9 RID: 233
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x040000EA RID: 234
	[SerializeField]
	private AudioClip _partyHornSound;

	// Token: 0x040000EB RID: 235
	[SerializeField]
	private ParticleSystem[] _particles;
}
