using System;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class PlatformStick : MonoBehaviour
{
	// Token: 0x060001C3 RID: 451 RVA: 0x0000B1C5 File Offset: 0x000093C5
	private void Start()
	{
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000B1C7 File Offset: 0x000093C7
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.transform.SetParent(base.transform);
		}
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000B1EC File Offset: 0x000093EC
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			other.transform.SetParent(null);
		}
	}
}
