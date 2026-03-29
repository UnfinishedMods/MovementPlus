using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000034 RID: 52
public class Interactable : MonoBehaviour
{
	// Token: 0x0600011C RID: 284 RVA: 0x00006B4A File Offset: 0x00004D4A
	private void Start()
	{
		this._button.SetActive(false);
		this._light.enabled = false;
		this._pauseMenu = UIManager.instance.gameObject.GetComponent<PauseMenu>();
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00006B7C File Offset: 0x00004D7C
	private void Update()
	{
		if (this._isPlayerInside && this._isButtonActive)
		{
			if (this._pauseMenu.GetIsPauseMenuOpen())
			{
				return;
			}
			this._button.transform.LookAt(GameManager.instance._playerCamera.position);
			if (Input.GetKeyDown(KeyCode.F))
			{
				this._onInteract.Invoke();
				Debug.Log("Interacting!");
				if (this._once)
				{
					this._isButtonActive = false;
				}
			}
		}
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00006BF3 File Offset: 0x00004DF3
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._isButtonActive)
		{
			this._button.SetActive(true);
			this._light.enabled = true;
			this._isPlayerInside = true;
		}
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00006C2E File Offset: 0x00004E2E
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" && this._isButtonActive)
		{
			this._button.SetActive(false);
			this._light.enabled = false;
			this._isPlayerInside = false;
		}
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00006C69 File Offset: 0x00004E69
	public void ActivateInteraction()
	{
		this._isButtonActive = true;
		this._button.SetActive(true);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00006C7E File Offset: 0x00004E7E
	public void DeactivateInteraction()
	{
		this._isButtonActive = false;
		this._button.SetActive(false);
	}

	// Token: 0x040001AD RID: 429
	[SerializeField]
	private UnityEvent _onInteract;

	// Token: 0x040001AE RID: 430
	[SerializeField]
	private bool _once;

	// Token: 0x040001AF RID: 431
	[SerializeField]
	private GameObject _button;

	// Token: 0x040001B0 RID: 432
	[SerializeField]
	private Light _light;

	// Token: 0x040001B1 RID: 433
	private bool _isButtonActive = true;

	// Token: 0x040001B2 RID: 434
	private bool _isPlayerInside;

	// Token: 0x040001B3 RID: 435
	private PauseMenu _pauseMenu;
}
