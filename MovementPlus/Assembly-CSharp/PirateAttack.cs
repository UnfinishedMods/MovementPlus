using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200004C RID: 76
public class PirateAttack : MonoBehaviour
{
	// Token: 0x060001BB RID: 443 RVA: 0x0000B0F2 File Offset: 0x000092F2
	private void Start()
	{
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000B0F4 File Offset: 0x000092F4
	private void Update()
	{
	}

	// Token: 0x060001BD RID: 445 RVA: 0x0000B0F6 File Offset: 0x000092F6
	public void CrashPirate()
	{
		base.StartCoroutine(this.CoroutineCrash());
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0000B105 File Offset: 0x00009305
	private IEnumerator CoroutineCrash()
	{
		float second = 0f;
		while (second < 1f)
		{
			this._camera.transform.Rotate(new Vector3((float)Random.Range(-2, 2), (float)Random.Range(-2, 2), (float)Random.Range(-2, 2)));
			second += Time.deltaTime;
			yield return null;
		}
		yield return null;
		yield break;
	}

	// Token: 0x04000292 RID: 658
	[SerializeField]
	private GameObject _camera;
}
