using System;
using UnityEngine;

// Token: 0x02000003 RID: 3
public class SmoothCamera : MonoBehaviour
{
	// Token: 0x06000015 RID: 21 RVA: 0x00002E15 File Offset: 0x00001015
	private void Start()
	{
		this._cameraPlayer.transform.position = this._cameraPivot.position;
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002E34 File Offset: 0x00001034
	private void LateUpdate()
	{
		if (this._isCameraMovActive)
		{
			this._cameraPlayer.transform.position = Vector3.SmoothDamp(this._cameraPlayer.transform.position, this._cameraPivot.position, ref this.velocity, this.smoothTime);
		}
		if (this._isCameraActive)
		{
			this._cameraPlayer.transform.rotation = this._cameraPivot.rotation;
		}
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002EA8 File Offset: 0x000010A8
	public void ToggleFollowCamera(bool state)
	{
		this._isCameraActive = state;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002EB1 File Offset: 0x000010B1
	public void ToggleFollowMoveCamera(bool state)
	{
		this._isCameraMovActive = state;
	}

	// Token: 0x0400003A RID: 58
	[SerializeField]
	private GameObject _cameraPlayer;

	// Token: 0x0400003B RID: 59
	[SerializeField]
	private Transform _cameraPivot;

	// Token: 0x0400003C RID: 60
	[SerializeField]
	private float smoothTime = 0.15f;

	// Token: 0x0400003D RID: 61
	private Vector3 velocity = Vector3.zero;

	// Token: 0x0400003E RID: 62
	private bool _isCameraActive = true;

	// Token: 0x0400003F RID: 63
	private bool _isCameraMovActive = true;
}
