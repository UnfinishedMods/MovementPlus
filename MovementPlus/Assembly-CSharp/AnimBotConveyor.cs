using System;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class AnimBotConveyor : MonoBehaviour
{
	// Token: 0x06000053 RID: 83 RVA: 0x0000408D File Offset: 0x0000228D
	private void Start()
	{
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00004090 File Offset: 0x00002290
	private void Update()
	{
		foreach (GameObject gameObject in this._arrayCharacter)
		{
			if (Vector3.Distance(gameObject.transform.position, this._posEnd.transform.position) < this._endRadius)
			{
				gameObject.transform.position = this._posStart.transform.position;
			}
			gameObject.transform.Translate(Vector3.Normalize(this._posEnd.transform.position - gameObject.transform.position) * this._speed * Time.deltaTime, Space.World);
		}
	}

	// Token: 0x0400008D RID: 141
	[SerializeField]
	private GameObject[] _arrayCharacter;

	// Token: 0x0400008E RID: 142
	[SerializeField]
	private GameObject _posStart;

	// Token: 0x0400008F RID: 143
	[SerializeField]
	private GameObject _posEnd;

	// Token: 0x04000090 RID: 144
	[SerializeField]
	private float _speed = 5f;

	// Token: 0x04000091 RID: 145
	[SerializeField]
	private float _endRadius = 1f;
}
