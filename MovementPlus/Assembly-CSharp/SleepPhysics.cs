using System;
using UnityEngine;

// Token: 0x0200005B RID: 91
public class SleepPhysics : MonoBehaviour
{
	// Token: 0x060001EB RID: 491 RVA: 0x0000BA9F File Offset: 0x00009C9F
	private void Start()
	{
		base.GetComponent<Rigidbody>().Sleep();
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000BAAC File Offset: 0x00009CAC
	private void Awake()
	{
		base.GetComponent<Rigidbody>().Sleep();
		foreach (object obj in base.transform)
		{
			((Rigidbody)obj).Sleep();
		}
	}
}
