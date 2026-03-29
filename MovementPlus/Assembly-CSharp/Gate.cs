using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class Gate : MonoBehaviour
{
	// Token: 0x06000101 RID: 257 RVA: 0x0000669C File Offset: 0x0000489C
	private void Start()
	{
		this._anim = base.GetComponent<Animator>();
		this._audioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000066B6 File Offset: 0x000048B6
	public void OpenGate()
	{
		base.StartCoroutine(this.CoroutineOpenGate());
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000066C5 File Offset: 0x000048C5
	private IEnumerator CoroutineOpenGate()
	{
		this._audioSource.PlayOneShot(this._soundDoorStarting);
		this._anim.SetTrigger("Open");
		yield return new WaitForSeconds(1f);
		this._audioSource.PlayOneShot(this._soundDoorEnding);
		yield break;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000066D4 File Offset: 0x000048D4
	public void CloseGate()
	{
		this._anim.SetTrigger("Close");
	}

	// Token: 0x04000190 RID: 400
	[SerializeField]
	private AudioClip _soundDoorStarting;

	// Token: 0x04000191 RID: 401
	[SerializeField]
	private AudioClip _soundDoorEnding;

	// Token: 0x04000192 RID: 402
	private AudioSource _audioSource;

	// Token: 0x04000193 RID: 403
	private Animator _anim;
}
