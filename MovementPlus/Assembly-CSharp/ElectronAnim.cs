using System;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class ElectronAnim : MonoBehaviour
{
	// Token: 0x060000A3 RID: 163 RVA: 0x00005380 File Offset: 0x00003580
	private void Start()
	{
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00005384 File Offset: 0x00003584
	private void Update()
	{
		base.transform.Rotate(0f, 0f, this._rotationSpeed * Time.deltaTime);
		foreach (GameObject gameObject in this._electrons)
		{
			gameObject.transform.position += new Vector3(0f, 0f, -this._speed * Time.deltaTime);
			if (gameObject.transform.position.z < this.endPoint.transform.position.z)
			{
				gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, this.startPoint.position.z + Random.Range(-this._spread, this._spread));
				gameObject.GetComponent<TrailRenderer>().Clear();
			}
		}
	}

	// Token: 0x040000F2 RID: 242
	[SerializeField]
	private GameObject[] _electrons;

	// Token: 0x040000F3 RID: 243
	[SerializeField]
	private Transform startPoint;

	// Token: 0x040000F4 RID: 244
	[SerializeField]
	private Transform endPoint;

	// Token: 0x040000F5 RID: 245
	[SerializeField]
	private float _spread = 4f;

	// Token: 0x040000F6 RID: 246
	[SerializeField]
	private float _speed = 6f;

	// Token: 0x040000F7 RID: 247
	[SerializeField]
	private float _rotationSpeed = 5f;
}
