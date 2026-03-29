using System;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class ElevatorIntro : MonoBehaviour
{
	// Token: 0x060000B7 RID: 183 RVA: 0x0000565E File Offset: 0x0000385E
	private void Start()
	{
		this._elevator.OpenSecondDoor();
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x0000566B File Offset: 0x0000386B
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" && !this._didPlayerExited)
		{
			this._elevator.CloseSecondDoor();
			this.elevatorCollider.SetActive(true);
			this._didPlayerExited = true;
		}
	}

	// Token: 0x04000106 RID: 262
	[SerializeField]
	private Elevator _elevator;

	// Token: 0x04000107 RID: 263
	[SerializeField]
	private GameObject elevatorCollider;

	// Token: 0x04000108 RID: 264
	private bool _didPlayerExited;
}
