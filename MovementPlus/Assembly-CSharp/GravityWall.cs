using System;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class GravityWall : MonoBehaviour
{
	// Token: 0x06000113 RID: 275 RVA: 0x00006A0E File Offset: 0x00004C0E
	private void Start()
	{
		this._character = GameManager.instance._firstPersonController;
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00006A2C File Offset: 0x00004C2C
	private void Update()
	{
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00006A30 File Offset: 0x00004C30
	private void OnTriggerStay(Collider other)
	{
		other.GetComponent<Rigidbody>().AddForce(-base.transform.up * this.strength, ForceMode.Acceleration);
		if (other.GetComponent<FirstPersonController>() != null)
		{
			this._character.IsGravityAffected();
			other.transform.rotation = Quaternion.Slerp(other.transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(other.transform.forward, base.transform.up), base.transform.up), this._rotationSpeed);
		}
	}

	// Token: 0x040001A6 RID: 422
	[SerializeField]
	private float strength = 20f;

	// Token: 0x040001A7 RID: 423
	private float _rotationSpeed = 0.04f;

	// Token: 0x040001A8 RID: 424
	private FirstPersonController _character;
}
