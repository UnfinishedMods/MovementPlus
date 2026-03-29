using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class MovingPlatform : MonoBehaviour
{
	// Token: 0x06000189 RID: 393 RVA: 0x0000A6CE File Offset: 0x000088CE
	private void Start()
	{
		this._initialPos = base.transform.transform.position;
		this._startPos = this._startObject.position;
		this._endPos = this._endObject.position;
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000A708 File Offset: 0x00008908
	private void Update()
	{
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000A70A File Offset: 0x0000890A
	private void FixedUpdate()
	{
	}

	// Token: 0x0600018C RID: 396 RVA: 0x0000A70C File Offset: 0x0000890C
	public void StartMoving()
	{
		base.StartCoroutine(this.CoroutineMove());
	}

	// Token: 0x0600018D RID: 397 RVA: 0x0000A71B File Offset: 0x0000891B
	private IEnumerator CoroutineMove()
	{
		base.transform.Translate(base.transform.position - this._endPos * Time.deltaTime, Space.World);
		yield return null;
		yield break;
	}

	// Token: 0x04000271 RID: 625
	[SerializeField]
	private Transform _startObject;

	// Token: 0x04000272 RID: 626
	[SerializeField]
	private Transform _endObject;

	// Token: 0x04000273 RID: 627
	private Vector3 _initialPos;

	// Token: 0x04000274 RID: 628
	private Vector3 _startPos;

	// Token: 0x04000275 RID: 629
	private Vector3 _endPos;
}
