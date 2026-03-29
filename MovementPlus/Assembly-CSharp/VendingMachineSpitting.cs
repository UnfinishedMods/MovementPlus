using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200006C RID: 108
public class VendingMachineSpitting : MonoBehaviour
{
	// Token: 0x06000246 RID: 582 RVA: 0x0000C998 File Offset: 0x0000AB98
	public void SpitCans()
	{
		if (this.canSpitted % 8 == 0)
		{
			base.StartCoroutine(this.UltraCoroutineSpitting());
		}
		else if (this.canSpitted % 12 == 0)
		{
			base.StartCoroutine(this.UltraMegaCoroutineSpitting());
		}
		else
		{
			base.StartCoroutine(this.CoroutineSpitting());
		}
		this.canSpitted++;
	}

	// Token: 0x06000247 RID: 583 RVA: 0x0000C9F3 File Offset: 0x0000ABF3
	private IEnumerator CoroutineSpitting()
	{
		this._interactButton.SetActive(false);
		int numCan = Random.Range(1, 3);
		int num;
		for (int i = 0; i < numCan; i = num + 1)
		{
			Object.Instantiate<GameObject>(this._canPrefab, this._canSpawnPos).GetComponent<Rigidbody>().AddForce(this._canSpawnPos.forward * 5f, ForceMode.Impulse);
			this._audioSource.PlayOneShot(this._clipSoundMetal);
			yield return new WaitForSeconds(0.5f);
			num = i;
		}
		this._interactButton.SetActive(true);
		yield break;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000CA02 File Offset: 0x0000AC02
	private IEnumerator UltraCoroutineSpitting()
	{
		this._interactButton.SetActive(false);
		int num;
		for (int i = 0; i < 50; i = num + 1)
		{
			Object.Instantiate<GameObject>(this._canPrefab, this._canSpawnPos).GetComponent<Rigidbody>().AddForce(this._canSpawnPos.forward * 5f, ForceMode.Impulse);
			this._audioSource.PlayOneShot(this._clipSoundMetal);
			yield return null;
			num = i;
		}
		this._interactButton.SetActive(true);
		yield break;
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000CA11 File Offset: 0x0000AC11
	private IEnumerator UltraMegaCoroutineSpitting()
	{
		this._interactButton.SetActive(false);
		int num;
		for (int i = 0; i < 200; i = num + 1)
		{
			Object.Instantiate<GameObject>(this._canPrefab, this._canSpawnPos).GetComponent<Rigidbody>().AddForce(this._canSpawnPos.forward * 5f, ForceMode.Impulse);
			this._audioSource.PlayOneShot(this._clipSoundMetal);
			yield return null;
			num = i;
		}
		this._interactButton.SetActive(true);
		yield break;
	}

	// Token: 0x04000334 RID: 820
	[SerializeField]
	private GameObject _canPrefab;

	// Token: 0x04000335 RID: 821
	[SerializeField]
	private Transform _canSpawnPos;

	// Token: 0x04000336 RID: 822
	[SerializeField]
	private GameObject _interactButton;

	// Token: 0x04000337 RID: 823
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x04000338 RID: 824
	[SerializeField]
	private AudioClip _clipSoundMetal;

	// Token: 0x04000339 RID: 825
	private int canSpitted = 1;
}
