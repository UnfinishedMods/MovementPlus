using System;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class AutoDestroy : MonoBehaviour
{
	// Token: 0x06000060 RID: 96 RVA: 0x0000430D File Offset: 0x0000250D
	private void Start()
	{
		base.Invoke("DeleteObject", this._lifeTime);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00004320 File Offset: 0x00002520
	private void DeleteObject()
	{
		Object.Destroy(base.gameObject);
	}

	// Token: 0x04000096 RID: 150
	[SerializeField]
	private float _lifeTime;
}
