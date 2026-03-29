using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class Fan : MonoBehaviour
{
	// Token: 0x060000C8 RID: 200 RVA: 0x00005928 File Offset: 0x00003B28
	private void Start()
	{
		this.rightDirection = this._fanBlade.right;
		this.upDirection = this._fanBlade.up;
		this.fowardDirection = this._fanBlade.forward;
		if (this.startOn)
		{
			this.TurnOn();
			return;
		}
		this.TurnOff();
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00005980 File Offset: 0x00003B80
	private void Update()
	{
		if (this.isOn)
		{
			switch (this._spinningDirection)
			{
			case Fan.Direction.X:
				this._fanBlade.Rotate(Vector3.right * this._speed * Time.deltaTime, Space.Self);
				return;
			case Fan.Direction.Y:
				this._fanBlade.Rotate(Vector3.up * this._speed * Time.deltaTime, Space.Self);
				return;
			case Fan.Direction.Z:
				this._fanBlade.Rotate(Vector3.forward * this._speed * Time.deltaTime, Space.Self);
				return;
			default:
				this._fanBlade.Rotate(Vector3.right * this._speed * Time.deltaTime, Space.Self);
				break;
			}
		}
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00005A4E File Offset: 0x00003C4E
	public void TurnOff()
	{
		this.isOn = false;
		this._fanBoost.isOn = false;
		this._particles.Stop();
		this._audioSource.Stop();
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00005A79 File Offset: 0x00003C79
	public void TurnOn()
	{
		this.isOn = true;
		this._fanBoost.isOn = true;
		this._particles.Play();
		this._audioSource.Play();
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00005AA4 File Offset: 0x00003CA4
	public void ToggleOnOff()
	{
		if (!this.isOn)
		{
			this.TurnOn();
			return;
		}
		this.TurnOff();
	}

	// Token: 0x04000124 RID: 292
	[SerializeField]
	private float _speed = 600f;

	// Token: 0x04000125 RID: 293
	[SerializeField]
	private Fan.Direction _spinningDirection;

	// Token: 0x04000126 RID: 294
	[SerializeField]
	private Transform _fanBlade;

	// Token: 0x04000127 RID: 295
	[SerializeField]
	private FanBoost _fanBoost;

	// Token: 0x04000128 RID: 296
	[SerializeField]
	private ParticleSystem _particles;

	// Token: 0x04000129 RID: 297
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x0400012A RID: 298
	private Vector3 rightDirection;

	// Token: 0x0400012B RID: 299
	private Vector3 upDirection;

	// Token: 0x0400012C RID: 300
	private Vector3 fowardDirection;

	// Token: 0x0400012D RID: 301
	private bool isOn = true;

	// Token: 0x0400012E RID: 302
	[SerializeField]
	private bool startOn = true;

	// Token: 0x02000089 RID: 137
	private enum Direction
	{
		// Token: 0x040003A9 RID: 937
		X,
		// Token: 0x040003AA RID: 938
		Y,
		// Token: 0x040003AB RID: 939
		Z
	}
}
