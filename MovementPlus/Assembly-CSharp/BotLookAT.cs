using System;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class BotLookAT : MonoBehaviour
{
	// Token: 0x06000022 RID: 34 RVA: 0x00002FB7 File Offset: 0x000011B7
	private void Start()
	{
		this._camera = GameManager.instance._playerCamera;
		this._startFowardDirection = this._head.forward;
		this._startUpDirection = this._head.up;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002FEC File Offset: 0x000011EC
	private void LateUpdate()
	{
		if ((this._camera.position - this._head.position).magnitude < this._distance)
		{
			this._head.rotation = Quaternion.Slerp(this._lastRotation, Quaternion.LookRotation(Vector3.Normalize(this._camera.position - this._head.position), this._startUpDirection), 0.1f);
			if (this._head.localEulerAngles.y > this._maxRotY && this._head.localEulerAngles.y <= 180f)
			{
				this._rotY = this._maxRotY;
			}
			else if (this._head.localEulerAngles.y < 360f - this._maxRotY && this._head.localEulerAngles.y > 180f)
			{
				this._rotY = 360f - this._maxRotY;
			}
			else
			{
				this._rotY = this._head.localEulerAngles.y;
			}
			this._head.localEulerAngles = new Vector3(this._head.localEulerAngles.x, this._rotY, this._head.localEulerAngles.z);
		}
		else
		{
			this._head.rotation = Quaternion.Slerp(this._lastRotation, Quaternion.LookRotation(this._startFowardDirection, this._startUpDirection), 0.05f);
		}
		this._lastRotation = this._head.rotation;
	}

	// Token: 0x04000046 RID: 70
	[SerializeField]
	private float _distance = 5f;

	// Token: 0x04000047 RID: 71
	[SerializeField]
	private Transform _head;

	// Token: 0x04000048 RID: 72
	private Transform _camera;

	// Token: 0x04000049 RID: 73
	private Vector3 _startFowardDirection;

	// Token: 0x0400004A RID: 74
	private Vector3 _startUpDirection;

	// Token: 0x0400004B RID: 75
	private float _rotY;

	// Token: 0x0400004C RID: 76
	private float _maxRotY = 60f;

	// Token: 0x0400004D RID: 77
	private Quaternion _lastRotation = Quaternion.identity;
}
