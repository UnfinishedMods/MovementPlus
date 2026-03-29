using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class IndustrialCrusher : MonoBehaviour
{
	// Token: 0x06000117 RID: 279 RVA: 0x00006AE7 File Offset: 0x00004CE7
	private void Start()
	{
		base.StartCoroutine(this.CoroutineSpawnObject());
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00006AF6 File Offset: 0x00004CF6
	private void Update()
	{
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00006AF8 File Offset: 0x00004CF8
	private IEnumerator CoroutineSpawnObject()
	{
		for (;;)
		{
			this._test = Object.Instantiate<GameObject>(this._arrayJunkObject[Random.Range(0, this._arrayJunkObject.Length)], this._spawnPoint);
			yield return new WaitForSeconds((float)Random.Range(1, 3));
		}
		yield break;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00006B07 File Offset: 0x00004D07
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag != "Player")
		{
			Object.Instantiate<GameObject>(this._particuleEffect, other.transform.position, Quaternion.identity);
			Object.Destroy(other.gameObject);
		}
	}

	// Token: 0x040001A9 RID: 425
	[SerializeField]
	private GameObject[] _arrayJunkObject;

	// Token: 0x040001AA RID: 426
	[SerializeField]
	private GameObject _particuleEffect;

	// Token: 0x040001AB RID: 427
	[SerializeField]
	private Transform _spawnPoint;

	// Token: 0x040001AC RID: 428
	private GameObject _test;
}
