using System;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class SpriteLookAt : MonoBehaviour
{
	// Token: 0x060001F7 RID: 503 RVA: 0x0000BDFE File Offset: 0x00009FFE
	private void Start()
	{
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000BE00 File Offset: 0x0000A000
	private void Update()
	{
		base.transform.rotation = Quaternion.LookRotation(this._targetLookAt.position - base.transform.position, Vector3.up);
	}

	// Token: 0x040002ED RID: 749
	[SerializeField]
	private Transform _targetLookAt;
}
