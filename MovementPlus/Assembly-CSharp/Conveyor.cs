using System;
using UnityEngine;

// Token: 0x02000018 RID: 24
public class Conveyor : MonoBehaviour
{
	// Token: 0x06000084 RID: 132 RVA: 0x00004FFC File Offset: 0x000031FC
	private void Start()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x06000085 RID: 133 RVA: 0x0000500C File Offset: 0x0000320C
	private void OnTriggerStay(Collider other)
	{
		if (this._onlyPlayer)
		{
			if (other.tag == "Player")
			{
				other.GetComponent<Rigidbody>().AddForce(base.transform.forward * this._force, ForceMode.Acceleration);
			}
			return;
		}
		other.GetComponent<Rigidbody>().AddForce(base.transform.forward * this._force, ForceMode.Acceleration);
	}

	// Token: 0x040000DC RID: 220
	[SerializeField]
	private float _force = 0.5f;

	// Token: 0x040000DD RID: 221
	[SerializeField]
	private bool _onlyPlayer = true;
}
