using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000016 RID: 22
public class ClappingBot : MonoBehaviour
{
	// Token: 0x0600007D RID: 125 RVA: 0x00004F7D File Offset: 0x0000317D
	private void Start()
	{
		this._anim.Play(0, -1, Random.value);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00004F91 File Offset: 0x00003191
	private IEnumerator StartAnimation()
	{
		float num = Random.Range(0f, 1f);
		yield return new WaitForSeconds(num);
		this._anim.SetTrigger("start");
		yield break;
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00004FA0 File Offset: 0x000031A0
	public void PlayClapSound()
	{
		if (this.isPlaySound)
		{
			this._audioSource.pitch = Random.Range(0.9f, 1.1f);
			this._audioSource.PlayOneShot(this._audioDestination);
		}
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00004FD5 File Offset: 0x000031D5
	public void ToggleIsPlaySound(bool newState)
	{
		this.isPlaySound = newState;
	}

	// Token: 0x040000D8 RID: 216
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x040000D9 RID: 217
	[SerializeField]
	private AudioClip _audioDestination;

	// Token: 0x040000DA RID: 218
	[SerializeField]
	private Animator _anim;

	// Token: 0x040000DB RID: 219
	public bool isPlaySound;
}
