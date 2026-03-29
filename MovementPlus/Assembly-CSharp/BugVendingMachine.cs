using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class BugVendingMachine : MonoBehaviour
{
	// Token: 0x0600006A RID: 106 RVA: 0x00004689 File Offset: 0x00002889
	public void OpenVendingMachine()
	{
		base.StartCoroutine(this.CoroutineOpening());
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00004698 File Offset: 0x00002898
	private IEnumerator CoroutineOpening()
	{
		this._interactButton.SetActive(false);
		this._animator.SetTrigger("Open");
		this._audioSource.PlayOneShot(this._clipDoor);
		yield break;
	}

	// Token: 0x040000A2 RID: 162
	[SerializeField]
	private Animator _animator;

	// Token: 0x040000A3 RID: 163
	[SerializeField]
	private GameObject _interactButton;

	// Token: 0x040000A4 RID: 164
	[SerializeField]
	private AudioClip _clipDoor;

	// Token: 0x040000A5 RID: 165
	[SerializeField]
	private AudioSource _audioSource;
}
