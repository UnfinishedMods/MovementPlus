using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200006F RID: 111
public class WaterLevel : MonoBehaviour
{
	// Token: 0x06000254 RID: 596 RVA: 0x0000CDBD File Offset: 0x0000AFBD
	private void Start()
	{
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000CDBF File Offset: 0x0000AFBF
	public void RiseWaterLevel()
	{
		base.StartCoroutine(this.CoroutineRiseLevel());
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000CDCE File Offset: 0x0000AFCE
	private IEnumerator CoroutineRiseLevel()
	{
		this.waterSection.SetTrigger("RiseWater");
		AudioSource[] array = this._audioWaterFall;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Play();
		}
		ParticleSystem[] array2 = this._particuleWaterRise;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Play();
		}
		yield return new WaitForSeconds(8f);
		array = this._audioWaterFall;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Stop();
		}
		array2 = this._particuleWaterRise;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Stop();
		}
		yield break;
	}

	// Token: 0x04000346 RID: 838
	[SerializeField]
	private Animator waterSection;

	// Token: 0x04000347 RID: 839
	[SerializeField]
	private ParticleSystem[] _particuleWaterRise;

	// Token: 0x04000348 RID: 840
	[SerializeField]
	private AudioSource[] _audioWaterFall;
}
