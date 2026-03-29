using System;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class TeleporterSeamless : MonoBehaviour
{
	// Token: 0x0600020A RID: 522 RVA: 0x0000C081 File Offset: 0x0000A281
	private void Start()
	{
		this.distanceTeleport = this.posArrival.transform.position - base.transform.position;
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			GameManager.instance._firstPersonController.enabled = false;
			GameManager.instance._firstPersonController.transform.position += this.distanceTeleport;
			GameManager.instance._playerCamera.transform.position += this.distanceTeleport;
			GameManager.instance._firstPersonController.enabled = true;
			TeleporterSeamless.nbOfTeleport++;
		}
	}

	// Token: 0x040002F3 RID: 755
	[SerializeField]
	private GameObject posArrival;

	// Token: 0x040002F4 RID: 756
	private Vector3 distanceTeleport = Vector3.zero;

	// Token: 0x040002F5 RID: 757
	public static int nbOfTeleport;
}
