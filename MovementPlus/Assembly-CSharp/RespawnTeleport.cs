using System;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class RespawnTeleport : MonoBehaviour
{
	// Token: 0x060001D0 RID: 464 RVA: 0x0000B44F File Offset: 0x0000964F
	private void Start()
	{
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000B451 File Offset: 0x00009651
	private void Update()
	{
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000B454 File Offset: 0x00009654
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.transform.position = this.teleportLocation.transform.position;
			GameManager.instance._playerCamera.transform.position = GameManager.instance._playerCamera.transform.position + this.teleportLocation.transform.position - other.transform.position;
		}
	}

	// Token: 0x040002A5 RID: 677
	[SerializeField]
	private GameObject teleportLocation;
}
