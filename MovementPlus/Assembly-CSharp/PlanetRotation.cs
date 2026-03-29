using System;
using UnityEngine;

// Token: 0x0200004D RID: 77
public class PlanetRotation : MonoBehaviour
{
	// Token: 0x060001C0 RID: 448 RVA: 0x0000B11C File Offset: 0x0000931C
	private void Start()
	{
		base.transform.RotateAround(this._sun.transform.position, Vector3.up, this._revolutionSpeed * Time.deltaTime);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000B14C File Offset: 0x0000934C
	private void Update()
	{
		base.transform.Rotate(0f, this._rotationSpeed * Time.deltaTime, 0f, Space.Self);
		base.transform.RotateAround(this._sun.transform.position, Vector3.up, this._revolutionSpeed * Time.deltaTime);
	}

	// Token: 0x04000293 RID: 659
	[SerializeField]
	private GameObject _sun;

	// Token: 0x04000294 RID: 660
	[SerializeField]
	private float _rotationSpeed = 10f;

	// Token: 0x04000295 RID: 661
	[SerializeField]
	private float _revolutionSpeed = 10f;
}
