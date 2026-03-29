using System;
using UnityEngine;

// Token: 0x02000012 RID: 18
public class BouncingPad : MonoBehaviour
{
	// Token: 0x06000063 RID: 99 RVA: 0x00004335 File Offset: 0x00002535
	private void Start()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
		this._audioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00004350 File Offset: 0x00002550
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.collider.gameObject.tag == "Player")
		{
			collision.collider.gameObject.GetComponent<FirstPersonController>().SwitchToAirDrag();
			collision.collider.gameObject.GetComponent<Rigidbody>().AddForce(base.transform.up * this.bounceForce, ForceMode.VelocityChange);
			Debug.Log("bounce");
			this._audioSource.pitch = Random.Range(0.9f, 1.1f);
			this._audioSource.PlayOneShot(this._soundsBounce[Random.Range(0, this._soundsBounce.Length)]);
			return;
		}
		collision.collider.gameObject.GetComponent<Rigidbody>().AddForce(base.transform.up * this.bounceForce, ForceMode.VelocityChange);
		this._audioSource.pitch = Random.Range(0.9f, 1.1f);
		this._audioSource.PlayOneShot(this._soundsBounce[Random.Range(0, this._soundsBounce.Length)]);
	}

	// Token: 0x04000097 RID: 151
	[SerializeField]
	private float bounceForce = 20f;

	// Token: 0x04000098 RID: 152
	[SerializeField]
	private AudioClip[] _soundsBounce;

	// Token: 0x04000099 RID: 153
	private AudioSource _audioSource;
}
