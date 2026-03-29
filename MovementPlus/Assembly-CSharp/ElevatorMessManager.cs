using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class ElevatorMessManager : MonoBehaviour
{
	// Token: 0x060000BA RID: 186 RVA: 0x000056AD File Offset: 0x000038AD
	private void Start()
	{
	}

	// Token: 0x060000BB RID: 187 RVA: 0x000056AF File Offset: 0x000038AF
	public void SendElevatorUp()
	{
		base.StartCoroutine(this.CoroutineElevatorGoUp());
	}

	// Token: 0x060000BC RID: 188 RVA: 0x000056BE File Offset: 0x000038BE
	private IEnumerator CoroutineElevatorGoUp()
	{
		this._elevatorUp.CloseFirstDoor();
		this._doorCollider.SetActive(true);
		yield return new WaitForSeconds(3f);
		this.animElevatorUpShaft.SetTrigger("GoUp");
		yield return new WaitForSeconds(5f);
		this._doorCollider.SetActive(false);
		this._elevatorUp.OpenFirstDoor();
		yield break;
	}

	// Token: 0x04000109 RID: 265
	[SerializeField]
	private Animator animElevatorUpShaft;

	// Token: 0x0400010A RID: 266
	[SerializeField]
	private Elevator _elevatorUp;

	// Token: 0x0400010B RID: 267
	[SerializeField]
	private GameObject _doorCollider;
}
