using System;
using UnityEngine;

// Token: 0x0200004B RID: 75
public class PhysicsSound : MonoBehaviour
{
	// Token: 0x060001B8 RID: 440 RVA: 0x0000B0AC File Offset: 0x000092AC
	private void Start()
	{
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000B0AE File Offset: 0x000092AE
	private void OnCollisionEnter(Collision other)
	{
		this._audioSource.PlayOneShot(this._hitSound[Random.Range(0, this._hitSound.Length)]);
		this._audioSource.pitch = Random.Range(0.9f, 1.1f);
	}

	// Token: 0x04000290 RID: 656
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x04000291 RID: 657
	[SerializeField]
	private AudioClip[] _hitSound;
}
