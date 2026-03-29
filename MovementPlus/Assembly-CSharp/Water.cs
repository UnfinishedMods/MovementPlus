using System;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x0200006D RID: 109
public class Water : MonoBehaviour
{
	// Token: 0x0600024B RID: 587 RVA: 0x0000CA2F File Offset: 0x0000AC2F
	private void Start()
	{
		this._snapshots[0] = this._mixer.FindSnapshot("Water");
		this._snapshots[1] = this._mixer.FindSnapshot("Main");
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000CA64 File Offset: 0x0000AC64
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.GetComponent<FirstPersonController>().ChangeDrag(this.groundDrag, this.airDrag);
			other.GetComponent<FirstPersonController>().GetAudioSource().PlayOneShot(this._splooshSound, 0.2f);
			other.GetComponent<FirstPersonController>().IsInWater(true);
			Object.Instantiate<GameObject>(this._particuleWater, new Vector3(other.transform.position.x, this._waterLevel.position.y, other.transform.position.z), Quaternion.identity);
			return;
		}
		other.GetComponent<Rigidbody>().linearDamping = 1.2f;
		Object.Instantiate<GameObject>(this._particuleWater, new Vector3(other.transform.position.x, this._waterLevel.position.y, other.transform.position.z), Quaternion.identity);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000CB61 File Offset: 0x0000AD61
	private void OnTriggerStay(Collider other)
	{
		if (!(other.tag == "Player"))
		{
			other.GetComponent<Rigidbody>().AddForce(base.transform.up * 9.86f, ForceMode.Acceleration);
		}
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000CB98 File Offset: 0x0000AD98
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			other.GetComponent<FirstPersonController>().ResetDrag();
			other.GetComponent<FirstPersonController>().GetAudioSource().PlayOneShot(this._outOfWaterSound, 0.5f);
			other.GetComponent<FirstPersonController>().IsInWater(false);
			Object.Instantiate<GameObject>(this._particuleWater, new Vector3(other.transform.position.x, this._waterLevel.position.y, other.transform.position.z), Quaternion.identity);
			return;
		}
		other.GetComponent<Rigidbody>().linearDamping = 0f;
		Object.Instantiate<GameObject>(this._particuleWater, new Vector3(other.transform.position.x, this._waterLevel.position.y, other.transform.position.z), Quaternion.identity);
	}

	// Token: 0x0400033A RID: 826
	[SerializeField]
	private AudioMixer _mixer;

	// Token: 0x0400033B RID: 827
	[SerializeField]
	private float airDrag = 2f;

	// Token: 0x0400033C RID: 828
	[SerializeField]
	private float groundDrag = 10f;

	// Token: 0x0400033D RID: 829
	[SerializeField]
	private AudioClip _splooshSound;

	// Token: 0x0400033E RID: 830
	[SerializeField]
	private AudioClip _outOfWaterSound;

	// Token: 0x0400033F RID: 831
	[SerializeField]
	private GameObject _particuleWater;

	// Token: 0x04000340 RID: 832
	[SerializeField]
	private Transform _waterLevel;

	// Token: 0x04000341 RID: 833
	private AudioMixerSnapshot[] _snapshots = new AudioMixerSnapshot[2];

	// Token: 0x04000342 RID: 834
	private float[] weigths = new float[2];
}
