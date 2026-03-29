using System;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x0200006E RID: 110
public class WaterAudio : MonoBehaviour
{
	// Token: 0x06000250 RID: 592 RVA: 0x0000CCBC File Offset: 0x0000AEBC
	private void Start()
	{
		this._snapshots[0] = this._mixer.FindSnapshot("Water");
		this._snapshots[1] = this._mixer.FindSnapshot("Main");
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this.weigths[0] = 1f;
			this.weigths[1] = 0f;
			this._mixer.TransitionToSnapshots(this._snapshots, this.weigths, 1f);
		}
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0000CD48 File Offset: 0x0000AF48
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			this.weigths[0] = 0f;
			this.weigths[1] = 1f;
			this._mixer.TransitionToSnapshots(this._snapshots, this.weigths, 1f);
		}
	}

	// Token: 0x04000343 RID: 835
	[SerializeField]
	private AudioMixer _mixer;

	// Token: 0x04000344 RID: 836
	private AudioMixerSnapshot[] _snapshots = new AudioMixerSnapshot[2];

	// Token: 0x04000345 RID: 837
	private float[] weigths = new float[2];
}
