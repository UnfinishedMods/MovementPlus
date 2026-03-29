using System;
using UnityEngine;

// Token: 0x0200000A RID: 10
public class DialogueTrigger : MonoBehaviour
{
	// Token: 0x06000035 RID: 53 RVA: 0x00003564 File Offset: 0x00001764
	private void Start()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
		this._collider = base.GetComponent<Collider>();
		this._pauseMenu = UIManager.instance.gameObject.GetComponent<PauseMenu>();
		if (this._isTrigger)
		{
			this._dialogIndicator.SetActive(true);
			return;
		}
		this._dialogIndicator.SetActive(false);
	}

	// Token: 0x06000036 RID: 54 RVA: 0x000035C0 File Offset: 0x000017C0
	private void Update()
	{
		if (!this._isPlayerLooking || this._isDialogOpen || !this._isTrigger)
		{
			this._dialogIndicator.SetActive(false);
			return;
		}
		if (this._pauseMenu.GetIsPauseMenuOpen())
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			this.OpenDialog();
		}
		this._isPlayerLooking = false;
		this._dialogIndicator.SetActive(true);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00003622 File Offset: 0x00001822
	public void DialogueOpen(bool _state)
	{
		this._isDialogOpen = _state;
		this._collider.enabled = !_state;
		this._dialogIndicator.SetActive(!_state);
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0000364C File Offset: 0x0000184C
	public void OpenDialog()
	{
		Debug.Log("Open dialog");
		this.DialogueOpen(true);
		DialogueManager.instance.OpenDialogue(this._dialogueText.GetDialogue(), this._positionLookAt, this._dialogueText._dialogueEvents, this._dialogueText._endDialogueEvent, this);
	}

	// Token: 0x0400006F RID: 111
	[SerializeField]
	private bool _isTrigger = true;

	// Token: 0x04000070 RID: 112
	[SerializeField]
	private DialogueText _dialogueText;

	// Token: 0x04000071 RID: 113
	[SerializeField]
	private GameObject _dialogIndicator;

	// Token: 0x04000072 RID: 114
	[SerializeField]
	private Transform _positionLookAt;

	// Token: 0x04000073 RID: 115
	[HideInInspector]
	public bool _isPlayerLooking;

	// Token: 0x04000074 RID: 116
	private PauseMenu _pauseMenu;

	// Token: 0x04000075 RID: 117
	private bool _isDialogOpen;

	// Token: 0x04000076 RID: 118
	private Collider _collider;
}
