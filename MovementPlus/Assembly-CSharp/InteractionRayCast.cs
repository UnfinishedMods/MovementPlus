using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class InteractionRayCast : MonoBehaviour
{
	// Token: 0x06000126 RID: 294 RVA: 0x00006DCF File Offset: 0x00004FCF
	private void Start()
	{
		this._uiManager = UIManager.instance;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00006DDC File Offset: 0x00004FDC
	private void Update()
	{
		this._activateInteractPrompt = false;
		this.m_HitDetect = Physics.Raycast(this._camera.transform.position, this._camera.transform.forward, out this.m_Hit, this._maxDistance, this.layerMask);
		if (this.m_HitDetect && this.m_Hit.collider.isTrigger)
		{
			Interaction interaction;
			if (this.m_Hit.transform.gameObject.TryGetComponent<Interaction>(out interaction))
			{
				interaction._isPlayerLooking = true;
				this._activateInteractPrompt = true;
			}
			DialogueTrigger dialogueTrigger;
			if (this.m_Hit.transform.gameObject.TryGetComponent<DialogueTrigger>(out dialogueTrigger))
			{
				dialogueTrigger._isPlayerLooking = true;
				this._activateInteractPrompt = true;
			}
		}
		if (this._activateInteractPrompt)
		{
			this._uiManager.ShowInteractPrompt();
			return;
		}
		this._uiManager.HideInteractPrompt();
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00006EB4 File Offset: 0x000050B4
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		if (this._drawGizmo)
		{
			if (this.m_HitDetect)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawRay(this._camera.transform.position, this._camera.transform.forward * this.m_Hit.distance);
				return;
			}
			Gizmos.color = Color.red;
			Gizmos.DrawRay(this._camera.transform.position, this._camera.transform.forward * this._maxDistance);
		}
	}

	// Token: 0x040001BF RID: 447
	[SerializeField]
	private GameObject _camera;

	// Token: 0x040001C0 RID: 448
	[SerializeField]
	private bool _drawGizmo;

	// Token: 0x040001C1 RID: 449
	[SerializeField]
	private float _maxDistance = 1f;

	// Token: 0x040001C2 RID: 450
	private bool m_HitDetect;

	// Token: 0x040001C3 RID: 451
	private int layerMask = 64;

	// Token: 0x040001C4 RID: 452
	private RaycastHit m_Hit;

	// Token: 0x040001C5 RID: 453
	private UIManager _uiManager;

	// Token: 0x040001C6 RID: 454
	private bool _activateInteractPrompt;
}
