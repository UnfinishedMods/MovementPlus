using System;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class FanBoost : MonoBehaviour
{
	// Token: 0x060000CE RID: 206 RVA: 0x00005ADC File Offset: 0x00003CDC
	private void Start()
	{
		if (this._hideDebug)
		{
			base.GetComponent<MeshRenderer>().enabled = false;
		}
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00005AF4 File Offset: 0x00003CF4
	private void OnTriggerStay(Collider other)
	{
		if (this.isOn)
		{
			Rigidbody component = other.GetComponent<Rigidbody>();
			float num = Vector3.Distance(other.transform.position, this._posBase.position);
			component.AddForce(base.transform.up * this._force * Random.Range(0.8f, 1.2f) * (1f / num + 0.05f), ForceMode.Acceleration);
		}
	}

	// Token: 0x0400012F RID: 303
	[SerializeField]
	private Transform _posBase;

	// Token: 0x04000130 RID: 304
	[SerializeField]
	private float _force = 100f;

	// Token: 0x04000131 RID: 305
	[SerializeField]
	private bool _hideDebug = true;

	// Token: 0x04000132 RID: 306
	[HideInInspector]
	public bool isOn = true;
}
