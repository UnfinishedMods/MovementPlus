using System;
using UnityEngine;

// Token: 0x02000063 RID: 99
public class TeleporterUP : MonoBehaviour
{
	// Token: 0x0600020D RID: 525 RVA: 0x0000C160 File Offset: 0x0000A360
	private void Start()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000C16E File Offset: 0x0000A36E
	private void Update()
	{
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000C170 File Offset: 0x0000A370
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.transform.position = other.transform.position + new Vector3(0f, this.teleportDistance, 0f);
			GameManager.instance._playerCamera.transform.position = GameManager.instance._playerCamera.transform.position + new Vector3(0f, this.teleportDistance, 0f);
		}
	}

	// Token: 0x040002F6 RID: 758
	[SerializeField]
	private float teleportDistance = 100f;
}
