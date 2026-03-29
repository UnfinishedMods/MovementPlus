using System;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class CollisionBox : MonoBehaviour
{
	// Token: 0x06000082 RID: 130 RVA: 0x00004FE6 File Offset: 0x000031E6
	private void Start()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
	}
}
