using System;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class WalkingSounds : MonoBehaviour
{
	// Token: 0x0600001A RID: 26 RVA: 0x00002EE6 File Offset: 0x000010E6
	private void Start()
	{
		this._positionPrevious = base.transform.position;
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002EF9 File Offset: 0x000010F9
	private void Update()
	{
		if (Vector3.Distance(base.transform.position, this._positionPrevious) > this._distancePas)
		{
			this._positionPrevious = base.transform.position;
			this.SonDePas();
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002F30 File Offset: 0x00001130
	private void SonDePas()
	{
		int num = Random.Range(0, this._sonsMarche.Length);
		this._sourceSons.PlayOneShot(this._sonsMarche[num]);
	}

	// Token: 0x04000040 RID: 64
	[SerializeField]
	private AudioSource _sourceSons;

	// Token: 0x04000041 RID: 65
	[SerializeField]
	private AudioClip[] _sonsMarche;

	// Token: 0x04000042 RID: 66
	[SerializeField]
	private float _distancePas = 2.5f;

	// Token: 0x04000043 RID: 67
	private Vector3 _positionPrevious;
}
