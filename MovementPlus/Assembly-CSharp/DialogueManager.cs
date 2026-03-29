using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000008 RID: 8
public class DialogueManager : MonoBehaviour
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000026 RID: 38 RVA: 0x000031AF File Offset: 0x000013AF
	public static DialogueManager instance
	{
		get
		{
			return DialogueManager._instance;
		}
	}

	// Token: 0x06000027 RID: 39 RVA: 0x000031B6 File Offset: 0x000013B6
	private void Awake()
	{
		if (DialogueManager._instance != null && DialogueManager._instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		DialogueManager._instance = this;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x000031E4 File Offset: 0x000013E4
	private void Start()
	{
		this._dialogueBox.SetActive(false);
		this._buttonContinue.SetActive(false);
		this._buttonClose.SetActive(false);
		this._buttonAccelerate.SetActive(false);
		this._accelerateButtonImage = this._buttonAccelerate.GetComponent<Image>();
		this._cameraPlayer = GameManager.instance._playerCamera.gameObject;
		this._canvasDialogue = base.GetComponent<Canvas>();
		this._uiManager = UIManager.instance;
		this._pauseMenu = this._uiManager.GetComponent<PauseMenu>();
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00003270 File Offset: 0x00001470
	private void Update()
	{
		if (this._isDialogueOpen)
		{
			if (Input.GetKeyDown(KeyCode.Space) && this._isLookAnimationFinish)
			{
				if (this._isWrittingFinished)
				{
					this.ContinueDialogue();
				}
				else
				{
					this.SkipDialogue();
				}
			}
			if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
			{
				this.CloseDialogue();
			}
			if (this._canFollowCamera)
			{
				this._cameraPlayer.transform.rotation = Quaternion.Slerp(this._cameraPlayer.transform.rotation, Quaternion.LookRotation(this._directionCamera), this._cameraSpeed * Time.deltaTime);
			}
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x0000330C File Offset: 0x0000150C
	public void OpenDialogue(Dialogue _dialogue, Transform _positionLookAt, UnityEvent[] eventArray, UnityEvent endEvent, DialogueTrigger dialogueTrigger)
	{
		if (_dialogue._messages.Length >= 1)
		{
			Debug.Log("Open dialogue");
			this._isDialogueOpen = true;
			this._isWrittingFinished = false;
			Cursor.lockState = CursorLockMode.Confined;
			Cursor.visible = true;
			this._canvasDialogue.sortingOrder = 100;
			this._uiManager.ToggleLockInteractPrompt(true);
			this._pauseMenu.SetCanOpenMenu(false);
			GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
			GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
			GameManager.instance._firstPersonController.GetComponent<SmoothCamera>().ToggleFollowCamera(false);
			this._currentDialogueID = 0;
			this._currentDialogue = _dialogue;
			this._endEvent = endEvent;
			this._eventsArray = eventArray;
			this._currentDialogueTrigger = dialogueTrigger;
			if (this._writingCoroutine != null)
			{
				base.StopCoroutine(this._writingCoroutine);
			}
			base.StartCoroutine(this.StartDialogue(_positionLookAt));
		}
	}

	// Token: 0x0600002B RID: 43 RVA: 0x000033EC File Offset: 0x000015EC
	private IEnumerator StartDialogue(Transform lookAtPosition)
	{
		this._pauseMenu.SetCanOpenMenu(true);
		this._isLookAnimationFinish = false;
		GameManager.instance._firstPersonController.gameObject.transform.LookAt(lookAtPosition.position, GameManager.instance._firstPersonController.gameObject.transform.up);
		this._directionCamera = (lookAtPosition.position - this._cameraPlayer.transform.position).normalized;
		while (Vector3.Angle(this._directionCamera, this._cameraPlayer.transform.forward) > 1f)
		{
			this._directionCamera = (lookAtPosition.position - this._cameraPlayer.transform.position).normalized;
			this._cameraPlayer.transform.rotation = Quaternion.Slerp(this._cameraPlayer.transform.rotation, Quaternion.LookRotation(this._directionCamera), this._cameraSpeed * Time.deltaTime);
			if (this._cameraPlayer.GetComponent<Camera>().fieldOfView > 50f)
			{
				this._cameraPlayer.GetComponent<Camera>().fieldOfView -= this._zoomSpeed * Time.deltaTime;
			}
			else
			{
				this._cameraPlayer.GetComponent<Camera>().fieldOfView = 50f;
			}
			yield return null;
		}
		while (this._cameraPlayer.GetComponent<Camera>().fieldOfView > 50f)
		{
			this._cameraPlayer.GetComponent<Camera>().fieldOfView -= this._zoomSpeed * Time.deltaTime;
			yield return null;
		}
		if (this._eventsArray.Length != 0)
		{
			this._eventsArray[0].Invoke();
		}
		this._dialogueBox.SetActive(true);
		this._canFollowCamera = true;
		this._isLookAnimationFinish = true;
		this._writingCoroutine = base.StartCoroutine(this.WriteDialogue());
		yield return null;
		yield break;
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00003404 File Offset: 0x00001604
	public void ContinueDialogue()
	{
		base.StopCoroutine(this._writingCoroutine);
		this._currentDialogueID++;
		if (this._currentDialogue._messages.Length > this._currentDialogueID)
		{
			this._writingCoroutine = base.StartCoroutine(this.WriteDialogue());
			return;
		}
		base.StartCoroutine(this.CloseDialogueCoroutine());
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00003460 File Offset: 0x00001660
	private IEnumerator WriteDialogue()
	{
		this._npcNameText.text = this._currentDialogue._npcName;
		this._audioSource.PlayOneShot(this._clipTalking);
		if (this._eventsArray.Length > this._currentDialogueID)
		{
			this._eventsArray[this._currentDialogueID].Invoke();
		}
		this._buttonContinue.SetActive(false);
		this._buttonClose.SetActive(false);
		this._buttonAccelerate.SetActive(true);
		this._isWrittingFinished = false;
		string _writtenText = "";
		int num;
		for (int i = 0; i < this._currentDialogue._messages[this._currentDialogueID].Length; i = num + 1)
		{
			_writtenText += this._currentDialogue._messages[this._currentDialogueID][i].ToString();
			_writtenText += "_";
			this._npcMessageBox.text = _writtenText;
			_writtenText = _writtenText.Remove(_writtenText.Length - 1);
			yield return new WaitForSeconds(1f / this._speed);
			num = i;
		}
		if (this._currentDialogue._messages.Length > this._currentDialogueID + 1)
		{
			this._buttonContinue.SetActive(true);
		}
		else
		{
			this._buttonClose.SetActive(true);
		}
		this._buttonAccelerate.SetActive(false);
		yield return new WaitForSeconds(0.5f);
		this._isWrittingFinished = true;
		for (;;)
		{
			this._npcMessageBox.text = this._currentDialogue._messages[this._currentDialogueID];
			yield return new WaitForSeconds(0.5f);
			this._npcMessageBox.text = this._currentDialogue._messages[this._currentDialogueID] + "_";
			yield return new WaitForSeconds(0.5f);
		}
		yield break;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x0000346F File Offset: 0x0000166F
	private IEnumerator WaitDialogue()
	{
		yield return null;
		yield break;
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00003478 File Offset: 0x00001678
	public void SkipDialogue()
	{
		Debug.Log("Skipping dialogue");
		this._buttonAccelerate.SetActive(false);
		base.StopCoroutine(this._writingCoroutine);
		this._npcMessageBox.text = this._currentDialogue._messages[this._currentDialogueID];
		this._isWrittingFinished = true;
		if (this._currentDialogue._messages.Length > this._currentDialogueID + 1)
		{
			this._buttonContinue.SetActive(true);
			return;
		}
		this._buttonClose.SetActive(true);
	}

	// Token: 0x06000030 RID: 48 RVA: 0x000034FB File Offset: 0x000016FB
	private IEnumerator CloseDialogueCoroutine()
	{
		Debug.Log("Close dialogue");
		this._dialogueBox.SetActive(false);
		this._currentDialogueID = 0;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this._canvasDialogue.sortingOrder = -100;
		this._uiManager.ToggleLockInteractPrompt(false);
		this._pauseMenu.SetCanOpenMenu(true);
		this._canFollowCamera = false;
		GameObject _player = GameManager.instance._firstPersonController.gameObject;
		this._directionCamera = _player.transform.forward;
		while (Vector3.Angle(this._directionCamera, this._cameraPlayer.transform.forward) > 1f)
		{
			this._directionCamera = _player.transform.forward;
			this._cameraPlayer.transform.rotation = Quaternion.Slerp(this._cameraPlayer.transform.rotation, Quaternion.LookRotation(this._directionCamera), this._cameraSpeed * Time.deltaTime);
			if (this._cameraPlayer.GetComponent<Camera>().fieldOfView < 60f)
			{
				this._cameraPlayer.GetComponent<Camera>().fieldOfView += this._zoomSpeed * Time.deltaTime;
			}
			else
			{
				this._cameraPlayer.GetComponent<Camera>().fieldOfView = 60f;
			}
			yield return null;
		}
		while (this._cameraPlayer.GetComponent<Camera>().fieldOfView < 60f)
		{
			this._cameraPlayer.GetComponent<Camera>().fieldOfView += this._zoomSpeed * Time.deltaTime;
			yield return null;
		}
		this._cameraPlayer.GetComponent<Camera>().fieldOfView = 60f;
		GameManager.instance._firstPersonController.GetCameraPivot().transform.rotation = this._cameraPlayer.transform.rotation;
		GameManager.instance._firstPersonController.SetXRotationPivot(0f);
		GameManager.instance._firstPersonController.GetComponent<SmoothCamera>().ToggleFollowCamera(true);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		this._currentDialogueTrigger.DialogueOpen(false);
		this._endEvent.Invoke();
		this._isDialogueOpen = false;
		yield break;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0000350A File Offset: 0x0000170A
	public void CloseDialogue()
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.CloseDialogueCoroutine());
	}

	// Token: 0x04000050 RID: 80
	[SerializeField]
	private GameObject _dialogueBox;

	// Token: 0x04000051 RID: 81
	[SerializeField]
	private TextMeshProUGUI _npcNameText;

	// Token: 0x04000052 RID: 82
	[SerializeField]
	private TextMeshProUGUI _npcMessageBox;

	// Token: 0x04000053 RID: 83
	[SerializeField]
	private GameObject _buttonContinue;

	// Token: 0x04000054 RID: 84
	[SerializeField]
	private GameObject _buttonAccelerate;

	// Token: 0x04000055 RID: 85
	[SerializeField]
	private GameObject _buttonClose;

	// Token: 0x04000056 RID: 86
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x04000057 RID: 87
	[SerializeField]
	private AudioClip _clipTalking;

	// Token: 0x04000058 RID: 88
	private int _currentDialogueID;

	// Token: 0x04000059 RID: 89
	private Dialogue _currentDialogue;

	// Token: 0x0400005A RID: 90
	private UnityEvent _endEvent;

	// Token: 0x0400005B RID: 91
	private UnityEvent[] _eventsArray;

	// Token: 0x0400005C RID: 92
	private Coroutine _writingCoroutine;

	// Token: 0x0400005D RID: 93
	private bool _isDialogueOpen;

	// Token: 0x0400005E RID: 94
	private bool _isWrittingFinished;

	// Token: 0x0400005F RID: 95
	private float _speed = 60f;

	// Token: 0x04000060 RID: 96
	private float _zoomSpeed = 15f;

	// Token: 0x04000061 RID: 97
	private float _cameraSpeed = 3f;

	// Token: 0x04000062 RID: 98
	private Vector3 _directionCamera = Vector3.zero;

	// Token: 0x04000063 RID: 99
	private GameObject _cameraPlayer;

	// Token: 0x04000064 RID: 100
	private Canvas _canvasDialogue;

	// Token: 0x04000065 RID: 101
	private UIManager _uiManager;

	// Token: 0x04000066 RID: 102
	private Image _accelerateButtonImage;

	// Token: 0x04000067 RID: 103
	private DialogueTrigger _currentDialogueTrigger;

	// Token: 0x04000068 RID: 104
	private bool _canFollowCamera;

	// Token: 0x04000069 RID: 105
	private bool _isLookAnimationFinish;

	// Token: 0x0400006A RID: 106
	private PauseMenu _pauseMenu;

	// Token: 0x0400006B RID: 107
	private static DialogueManager _instance;
}
