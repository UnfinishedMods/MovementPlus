using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200006B RID: 107
public class VendingMachine : MonoBehaviour
{
	// Token: 0x06000241 RID: 577 RVA: 0x0000C92D File Offset: 0x0000AB2D
	private void Start()
	{
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000C92F File Offset: 0x0000AB2F
	public void OpenVendingMachine()
	{
		base.StartCoroutine(this.CoroutineOpening());
	}

	// Token: 0x06000243 RID: 579 RVA: 0x0000C93E File Offset: 0x0000AB3E
	private IEnumerator CoroutineOpening()
	{
		this._interactButton.SetActive(false);
		this._animator.SetTrigger("Open");
		this._audioSource.PlayOneShot(this._clipDoor);
		yield return new WaitForSeconds(3f);
		this._interactButton.SetActive(true);
		yield break;
	}

	// Token: 0x06000244 RID: 580 RVA: 0x0000C94D File Offset: 0x0000AB4D
	public void SpawnCan()
	{
		Object.Instantiate<GameObject>(this._canPrefab, this._posCanSpawn).GetComponent<Rigidbody>().AddForce(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
	}

	// Token: 0x0400032E RID: 814
	[SerializeField]
	private GameObject _canPrefab;

	// Token: 0x0400032F RID: 815
	[SerializeField]
	private Transform _posCanSpawn;

	// Token: 0x04000330 RID: 816
	[SerializeField]
	private Animator _animator;

	// Token: 0x04000331 RID: 817
	[SerializeField]
	private GameObject _interactButton;

	// Token: 0x04000332 RID: 818
	[SerializeField]
	private AudioClip _clipDoor;

	// Token: 0x04000333 RID: 819
	[SerializeField]
	private AudioSource _audioSource;
}
