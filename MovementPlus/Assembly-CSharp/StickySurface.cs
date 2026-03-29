using System;
using UnityEngine;

// Token: 0x02000061 RID: 97
public class StickySurface : MonoBehaviour
{
	// Token: 0x06000205 RID: 517 RVA: 0x0000C01F File Offset: 0x0000A21F
	private void Start()
	{
		this.emptyObject = new GameObject("Empty");
		this.emptyObject.transform.parent = base.gameObject.transform;
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000C04C File Offset: 0x0000A24C
	private void Update()
	{
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000C04E File Offset: 0x0000A24E
	private void OnTriggerEnter(Collider other)
	{
		other.transform.parent = this.emptyObject.transform;
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000C066 File Offset: 0x0000A266
	private void OnTriggerExit(Collider other)
	{
		other.gameObject.transform.SetParent(null);
	}

	// Token: 0x040002F2 RID: 754
	private GameObject emptyObject;
}
