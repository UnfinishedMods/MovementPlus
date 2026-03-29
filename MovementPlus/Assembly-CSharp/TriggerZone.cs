using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000067 RID: 103
public class TriggerZone : MonoBehaviour
{
	// Token: 0x0600021B RID: 539 RVA: 0x0000C42A File Offset: 0x0000A62A
	private void Start()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000C438 File Offset: 0x0000A638
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this._enterEvent.Invoke();
			if (!this._repeatable)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x04000307 RID: 775
	[SerializeField]
	private bool _repeatable;

	// Token: 0x04000308 RID: 776
	public UnityEvent _enterEvent;
}
