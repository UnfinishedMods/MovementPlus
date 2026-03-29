using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class Footprint : MonoBehaviour
{
	// Token: 0x060000D6 RID: 214 RVA: 0x00005C3C File Offset: 0x00003E3C
	private void Start()
	{
		this._player = GameManager.instance._firstPersonController.gameObject;
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00005C5F File Offset: 0x00003E5F
	private void Update()
	{
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00005C64 File Offset: 0x00003E64
	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject == this._player && Vector3.Distance(this._previousLocation, this._player.transform.position) > 1f)
		{
			Vector3 vector = new Vector3(other.gameObject.transform.position.x, this._heightFootPrint.position.y, other.gameObject.transform.position.z);
			GameObject gameObject = Object.Instantiate<GameObject>(this._footprint, vector, Quaternion.Euler(new Vector3(0f, this._player.transform.rotation.eulerAngles.y + Random.Range(-10f, 10f), 0f)));
			if (this._leftFoot)
			{
				gameObject.transform.localScale = new Vector3(-gameObject.transform.localScale.x, gameObject.transform.localScale.y, gameObject.transform.localScale.z);
				this._leftFoot = false;
			}
			else
			{
				this._leftFoot = true;
			}
			this._previousLocation = this._player.transform.position;
			base.StartCoroutine(this.CoroutineFootPrint(gameObject));
		}
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00005DB8 File Offset: 0x00003FB8
	private IEnumerator CoroutineFootPrint(GameObject footprint)
	{
		yield return new WaitForSeconds(30f);
		Object.Destroy(footprint);
		yield break;
	}

	// Token: 0x04000137 RID: 311
	[SerializeField]
	private GameObject _footprint;

	// Token: 0x04000138 RID: 312
	[SerializeField]
	private Transform _heightFootPrint;

	// Token: 0x04000139 RID: 313
	private GameObject _player;

	// Token: 0x0400013A RID: 314
	private Vector3 _previousLocation = Vector3.zero;

	// Token: 0x0400013B RID: 315
	private bool _leftFoot = true;
}
