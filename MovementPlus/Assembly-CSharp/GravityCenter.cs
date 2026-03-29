using System;
using UnityEngine;

// Token: 0x02000031 RID: 49
public class GravityCenter : MonoBehaviour
{
	// Token: 0x0600010F RID: 271 RVA: 0x000068B8 File Offset: 0x00004AB8
	private void Start()
	{
		this._character = GameManager.instance._firstPersonController;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x000068CA File Offset: 0x00004ACA
	private void Update()
	{
	}

	// Token: 0x06000111 RID: 273 RVA: 0x000068CC File Offset: 0x00004ACC
	private void OnTriggerStay(Collider other)
	{
		Rigidbody component = other.GetComponent<Rigidbody>();
		Vector3 vector = Vector3.Normalize(base.transform.position - other.transform.position);
		component.AddForce(vector * this.strength, ForceMode.Acceleration);
		if (other.GetComponent<FirstPersonController>() != null)
		{
			this._character.IsGravityAffected();
			this._speed = Mathf.Clamp(Vector3.Distance(other.transform.position, base.transform.position), this.minRange, this.maxRange);
			this._speed = (this._speed - this.maxRange) / (this.minRange - this.maxRange);
			Debug.Log(this._speed);
			other.transform.rotation = Quaternion.Slerp(other.transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(other.transform.forward, -vector), -vector), this._speed * this._rotationSpeed);
		}
	}

	// Token: 0x040001A0 RID: 416
	[SerializeField]
	private float strength = 15f;

	// Token: 0x040001A1 RID: 417
	[SerializeField]
	private float maxRange = 10f;

	// Token: 0x040001A2 RID: 418
	[SerializeField]
	private float minRange = 2f;

	// Token: 0x040001A3 RID: 419
	private float _rotationSpeed = 0.1f;

	// Token: 0x040001A4 RID: 420
	private FirstPersonController _character;

	// Token: 0x040001A5 RID: 421
	private float _speed;
}
