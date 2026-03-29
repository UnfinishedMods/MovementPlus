using System;
using UnityEngine;

// Token: 0x02000019 RID: 25
public class CrazySpinningBot : MonoBehaviour
{
	// Token: 0x06000087 RID: 135 RVA: 0x00005092 File Offset: 0x00003292
	private void Start()
	{
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00005094 File Offset: 0x00003294
	private void Update()
	{
		foreach (GameObject gameObject in this._membersToRotate)
		{
			this.RotateGameObject(gameObject);
		}
	}

	// Token: 0x06000089 RID: 137 RVA: 0x000050C4 File Offset: 0x000032C4
	private void FixedUpdate()
	{
		Vector3 vector = new Vector3(Random.Range(-this._moveRange, this._moveRange), Random.Range(-this._moveRange, this._moveRange), Random.Range(-this._moveRange, this._moveRange));
		this._rb.AddForce(vector.normalized, ForceMode.VelocityChange);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00005124 File Offset: 0x00003324
	private void RotateGameObject(GameObject _object)
	{
		Vector3 vector = new Vector3(Random.Range(1f, 10f), Random.Range(1f, 10f), Random.Range(1f, 10f));
		_object.transform.Rotate(vector * this._speedRotation * Time.deltaTime * Random.Range(1f, 10f), Space.Self);
	}

	// Token: 0x040000DE RID: 222
	[SerializeField]
	private GameObject[] _membersToRotate;

	// Token: 0x040000DF RID: 223
	[SerializeField]
	private Rigidbody _rb;

	// Token: 0x040000E0 RID: 224
	private float _speedRotation = 5f;

	// Token: 0x040000E1 RID: 225
	private float _moveRange = 1f;
}
