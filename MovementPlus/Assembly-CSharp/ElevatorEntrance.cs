using System;
using UnityEngine;

// Token: 0x02000022 RID: 34
public class ElevatorEntrance : MonoBehaviour
{
	// Token: 0x060000B4 RID: 180 RVA: 0x0000560E File Offset: 0x0000380E
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			this._elevator.OpenFirstDoor();
		}
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00005632 File Offset: 0x00003832
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			this._elevator.CloseFirstDoor();
		}
	}

	// Token: 0x04000105 RID: 261
	[SerializeField]
	private Elevator _elevator;
}
