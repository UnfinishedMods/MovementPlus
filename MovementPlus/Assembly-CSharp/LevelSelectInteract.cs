using System;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class LevelSelectInteract : MonoBehaviour
{
	// Token: 0x06000144 RID: 324 RVA: 0x00007419 File Offset: 0x00005619
	private void Start()
	{
		this._uiManager = UIManager.instance;
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00007428 File Offset: 0x00005628
	private void Update()
	{
		this._button.transform.LookAt(GameManager.instance._playerCamera.position);
		if (this._isPlayerInElevator && this.canPlayerOpenMenu && Input.GetKeyDown(KeyCode.F))
		{
			this._levelSelect.OpenUI();
		}
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00007478 File Offset: 0x00005678
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			this._isPlayerInElevator = true;
			this._button.SetActive(true);
			this._uiManager.ShowInteractPrompt();
		}
	}

	// Token: 0x06000147 RID: 327 RVA: 0x000074AF File Offset: 0x000056AF
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			this._isPlayerInElevator = false;
			this._button.SetActive(false);
			this._uiManager.HideInteractPrompt();
		}
	}

	// Token: 0x06000148 RID: 328 RVA: 0x000074E6 File Offset: 0x000056E6
	public void SetButtonActive(bool state)
	{
		this.canPlayerOpenMenu = state;
		this._button.SetActive(state);
	}

	// Token: 0x040001F6 RID: 502
	[SerializeField]
	private LevelSelect _levelSelect;

	// Token: 0x040001F7 RID: 503
	[SerializeField]
	private GameObject _button;

	// Token: 0x040001F8 RID: 504
	private bool _isPlayerInElevator;

	// Token: 0x040001F9 RID: 505
	private bool canPlayerOpenMenu = true;

	// Token: 0x040001FA RID: 506
	private UIManager _uiManager;
}
