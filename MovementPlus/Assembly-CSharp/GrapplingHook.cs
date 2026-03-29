using System;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class GrapplingHook : MonoBehaviour
{
	// Token: 0x06000106 RID: 262 RVA: 0x000066EE File Offset: 0x000048EE
	private void Start()
	{
		this._rb = base.GetComponent<Rigidbody>();
		this._line.enabled = false;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00006708 File Offset: 0x00004908
	private void Update()
	{
		if (!this.isGrapplingHookActive)
		{
			return;
		}
		if (Input.GetMouseButtonDown(1))
		{
			if (!this.isGrapplingHooked)
			{
				Debug.Log("Lauching grappling hook");
				RaycastHit raycastHit;
				if (Physics.Raycast(base.transform.position, this._camera.transform.forward, out raycastHit, 50f, this.layermask, QueryTriggerInteraction.Ignore))
				{
					Debug.Log("Attached at:" + raycastHit.point.ToString());
					this._hookPosition = raycastHit.point;
					this._line.enabled = true;
					this.isGrapplingHooked = true;
				}
			}
			else
			{
				Debug.Log("Releasing grappling hook");
				this._line.enabled = false;
				this.isGrapplingHooked = false;
			}
		}
		if (this.isGrapplingHooked)
		{
			this._line.SetPosition(0, base.transform.position);
			this._line.SetPosition(1, this._hookPosition);
		}
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00006804 File Offset: 0x00004A04
	private void FixedUpdate()
	{
		if (this.isGrapplingHooked)
		{
			Vector3 vector = Vector3.Normalize(this._hookPosition - base.transform.position);
			this._rb.AddForce(vector * this._graplingSpeed, ForceMode.Acceleration);
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x0000684D File Offset: 0x00004A4D
	public void ToggleGrapplingHook(bool state)
	{
		this.isGrapplingHookActive = state;
	}

	// Token: 0x04000194 RID: 404
	[SerializeField]
	private GameObject _camera;

	// Token: 0x04000195 RID: 405
	[SerializeField]
	private LineRenderer _line;

	// Token: 0x04000196 RID: 406
	private Rigidbody _rb;

	// Token: 0x04000197 RID: 407
	private Vector3 _hookPosition = Vector3.zero;

	// Token: 0x04000198 RID: 408
	private float _graplingSpeed = 30f;

	// Token: 0x04000199 RID: 409
	private bool isGrapplingHooked;

	// Token: 0x0400019A RID: 410
	private bool isGrapplingHookActive;

	// Token: 0x0400019B RID: 411
	private int layermask = 641;
}
