using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class LevelSelect : MonoBehaviour
{
	// Token: 0x0600013C RID: 316 RVA: 0x00007233 File Offset: 0x00005433
	private void Start()
	{
		this._canvasLevelSelect.SetActive(false);
		this._audioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x0600013D RID: 317 RVA: 0x0000724D File Offset: 0x0000544D
	private void Update()
	{
		if (this._isUiOpen && Input.GetButton("Cancel"))
		{
			this.CloseUI();
		}
	}

	// Token: 0x0600013E RID: 318 RVA: 0x0000726C File Offset: 0x0000546C
	public void OpenUI()
	{
		this._isUiOpen = true;
		if (this._pauseMenu.GetIsPauseMenuOpen())
		{
			this._pauseMenu.ClosePauseMenu();
		}
		this._pauseMenu.SetCanOpenMenu(false);
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		this._interactbleButton.GetComponent<LevelSelectInteract>().SetButtonActive(false);
		this._audioSource.PlayOneShot(this._uiOpenSound);
		base.StartCoroutine(this.FadeIn(this._canvasLevelSelect.GetComponent<CanvasGroup>()));
	}

	// Token: 0x0600013F RID: 319 RVA: 0x0000730C File Offset: 0x0000550C
	public void CloseUI()
	{
		this._isUiOpen = false;
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this._audioSource.PlayOneShot(this._uiCloseSound);
		this._interactbleButton.GetComponent<LevelSelectInteract>().SetButtonActive(true);
		base.StartCoroutine(this.FadeOut(this._canvasLevelSelect.GetComponent<CanvasGroup>()));
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00007388 File Offset: 0x00005588
	public void GoToLevel(int idLevel)
	{
		Debug.Log("Goto level");
		this.CloseUI();
		this._doorCollider.SetActive(true);
		this._interactbleButton.GetComponent<LevelSelectInteract>().SetButtonActive(false);
		this._interactbleButton.SetActive(false);
		this._elevator.TransportToLevelID(idLevel);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x000073DA File Offset: 0x000055DA
	private IEnumerator FadeIn(CanvasGroup _canvasGroup)
	{
		this._canvasLevelSelect.SetActive(true);
		for (float alpha = 0f; alpha < 1f; alpha += 0.1f * this._fadeSpeed * Time.deltaTime)
		{
			if (alpha > 1f)
			{
				alpha = 1f;
			}
			_canvasGroup.alpha = alpha;
			yield return null;
		}
		_canvasGroup.alpha = 1f;
		yield return null;
		yield break;
	}

	// Token: 0x06000142 RID: 322 RVA: 0x000073F0 File Offset: 0x000055F0
	private IEnumerator FadeOut(CanvasGroup _canvasGroup)
	{
		for (float alpha = 1f; alpha > 0f; alpha -= 0.1f * this._fadeSpeed * Time.deltaTime)
		{
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			_canvasGroup.alpha = alpha;
			yield return null;
		}
		_canvasGroup.alpha = 0f;
		this._canvasLevelSelect.SetActive(false);
		this._pauseMenu.SetCanOpenMenu(true);
		yield return null;
		yield break;
	}

	// Token: 0x040001EC RID: 492
	[Header("Assign")]
	[SerializeField]
	private PauseMenu _pauseMenu;

	// Token: 0x040001ED RID: 493
	[SerializeField]
	private GameObject _canvasLevelSelect;

	// Token: 0x040001EE RID: 494
	[Header("Prefab")]
	[SerializeField]
	private GameObject _interactbleButton;

	// Token: 0x040001EF RID: 495
	[SerializeField]
	private Elevator _elevator;

	// Token: 0x040001F0 RID: 496
	[SerializeField]
	private GameObject _doorCollider;

	// Token: 0x040001F1 RID: 497
	[SerializeField]
	private AudioClip _uiOpenSound;

	// Token: 0x040001F2 RID: 498
	[SerializeField]
	private AudioClip _uiCloseSound;

	// Token: 0x040001F3 RID: 499
	private AudioSource _audioSource;

	// Token: 0x040001F4 RID: 500
	private bool _isUiOpen;

	// Token: 0x040001F5 RID: 501
	private float _fadeSpeed = 20f;
}
