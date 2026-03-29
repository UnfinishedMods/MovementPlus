using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000021 RID: 33
public class ElevatorDoorTrigger : MonoBehaviour
{
	// Token: 0x060000B0 RID: 176 RVA: 0x000055D2 File Offset: 0x000037D2
	private void Start()
	{
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000055D4 File Offset: 0x000037D4
	private void Update()
	{
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x000055D6 File Offset: 0x000037D6
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			this._event.Invoke();
			this._doorCollider.SetActive(true);
		}
	}

	// Token: 0x04000103 RID: 259
	[SerializeField]
	private GameObject _doorCollider;

	// Token: 0x04000104 RID: 260
	[SerializeField]
	private UnityEvent _event;
}
