using System;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class AnimationSound : MonoBehaviour
{
	// Token: 0x06000050 RID: 80 RVA: 0x0000406E File Offset: 0x0000226E
	private void Start()
	{
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00004070 File Offset: 0x00002270
	public void PlaySound(int clipID)
	{
		this._audioSource.PlayOneShot(this._clips[clipID]);
	}

	// Token: 0x0400008B RID: 139
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x0400008C RID: 140
	[SerializeField]
	private AudioClip[] _clips;
}
