using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class Drawbridge : MonoBehaviour
{
	// Token: 0x0600009D RID: 157 RVA: 0x000052A5 File Offset: 0x000034A5
	private void Start()
	{
		this._bridgePivot.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 280f));
		this._isBridgeLowered = false;
		this._audioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x0600009E RID: 158 RVA: 0x000052E3 File Offset: 0x000034E3
	public void LowerBridge()
	{
		if (!this._isBridgeLowered)
		{
			this._bridgePivot.transform.Rotate(new Vector3(0f, 0f, 80f), Space.Self);
			this._isBridgeLowered = true;
		}
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00005319 File Offset: 0x00003519
	public void LiftBridge()
	{
		if (this._isBridgeLowered)
		{
			this._bridgePivot.transform.Rotate(new Vector3(0f, 0f, -80f), Space.Self);
			this._isBridgeLowered = false;
		}
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x0000534F File Offset: 0x0000354F
	public void ToggleBridge()
	{
		base.StartCoroutine(this.CoroutineBridge());
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x0000535E File Offset: 0x0000355E
	private IEnumerator CoroutineBridge()
	{
		if (this._isInProcess)
		{
			yield break;
		}
		this._isInProcess = true;
		this._audioSource.Play();
		if (this._isBridgeLowered)
		{
			while (this._bridgePivot.transform.localRotation.eulerAngles.z >= 280f || this._bridgePivot.transform.localRotation.eulerAngles.z <= 10f)
			{
				this._bridgePivot.transform.Rotate(0f, 0f, -this._speed * Time.deltaTime, Space.Self);
				yield return null;
			}
			this._bridgePivot.transform.localRotation = Quaternion.Euler(0f, 0f, 280f);
			this._audioSource.Stop();
			this._audioSource.PlayOneShot(this._soundDoorEnding);
			this._isBridgeLowered = false;
		}
		else
		{
			while (this._bridgePivot.transform.localRotation.eulerAngles.z < 360f && this._bridgePivot.transform.localRotation.eulerAngles.z >= 280f)
			{
				this._bridgePivot.transform.Rotate(0f, 0f, this._speed * Time.deltaTime, Space.Self);
				yield return null;
			}
			this._bridgePivot.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			this._isBridgeLowered = true;
			this._audioSource.Stop();
			this._audioSource.PlayOneShot(this._soundDoorEnding);
		}
		this._isInProcess = false;
		yield return null;
		yield break;
	}

	// Token: 0x040000EC RID: 236
	[SerializeField]
	private GameObject _bridgePivot;

	// Token: 0x040000ED RID: 237
	[SerializeField]
	private AudioClip _soundDoorEnding;

	// Token: 0x040000EE RID: 238
	private float _speed = 10f;

	// Token: 0x040000EF RID: 239
	private bool _isBridgeLowered;

	// Token: 0x040000F0 RID: 240
	private bool _isInProcess;

	// Token: 0x040000F1 RID: 241
	private AudioSource _audioSource;
}
