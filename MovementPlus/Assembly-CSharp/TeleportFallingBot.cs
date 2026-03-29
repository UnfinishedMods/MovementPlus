using System;
using UnityEngine;

// Token: 0x02000064 RID: 100
public class TeleportFallingBot : MonoBehaviour
{
	// Token: 0x06000211 RID: 529 RVA: 0x0000C214 File Offset: 0x0000A414
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.transform.position += new Vector3(0f, 15f, 0f);
			other.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
		}
	}
}
