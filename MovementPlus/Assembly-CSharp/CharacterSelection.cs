using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class CharacterSelection : MonoBehaviour
{
	// Token: 0x0600006D RID: 109 RVA: 0x000046B0 File Offset: 0x000028B0
	private void Start()
	{
		this._audioSource = base.GetComponent<AudioSource>();
		this.allCollider = this.botsMaster.GetComponentsInChildren<Collider>();
		this.allRb = this.botsMaster.GetComponentsInChildren<Rigidbody>();
		this.allAnimator = this.botsMaster.GetComponentsInChildren<Animator>();
		this._rbPlayerBot = this._playerBot.GetComponentsInChildren<Rigidbody>();
		this._pauseMenu = UIManager.instance.GetComponent<PauseMenu>();
		this._canvasCharacterSelect.SetActive(false);
		this._pleaseStandByScreen.SetActive(false);
		this._textStandBy.SetActive(true);
		this._textStandByLoading.SetActive(false);
		Collider[] array = this.allCollider;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
		foreach (Rigidbody rigidbody in this.allRb)
		{
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
		}
		Animator[] array3 = this.allAnimator;
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i].enabled = true;
		}
		foreach (Rigidbody rigidbody2 in this._fallingPlatform)
		{
			rigidbody2.isKinematic = true;
			rigidbody2.useGravity = false;
		}
		foreach (Rigidbody rigidbody3 in this._rbPlayerBot)
		{
			rigidbody3.isKinematic = true;
			rigidbody3.useGravity = false;
		}
		this._confirmationMenu.SetActive(false);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00004804 File Offset: 0x00002A04
	private void Update()
	{
		if (this.isActive && !this.isEndAnimationStarted)
		{
			if (this.timeDelayCounter <= this.timeDelay)
			{
				this.timeDelayCounter += Time.deltaTime;
			}
			if (this._pauseMenu.GetIsPauseMenuOpen())
			{
				return;
			}
			if (Input.GetButtonDown("Horizontal") && !this.isConfirmationOpen && this.timeDelayCounter > this.timeDelay)
			{
				if (Input.GetAxisRaw("Horizontal") > 0f)
				{
					this.GoRight();
					this._audioSource.PlayOneShot(this._uiClickSound);
					this.timeDelayCounter = 0f;
				}
				if (Input.GetAxisRaw("Horizontal") < 0f)
				{
					this.GoLeft();
					this._audioSource.PlayOneShot(this._uiClickSound);
					this.timeDelayCounter = 0f;
				}
			}
			if (Input.GetButtonDown("Vertical") && !this.isConfirmationOpen && this.timeDelayCounter > this.timeDelay)
			{
				if (Input.GetAxisRaw("Vertical") > 0f)
				{
					this.GoUp();
					this._audioSource.PlayOneShot(this._uiClickSound);
					this.timeDelayCounter = 0f;
				}
				if (Input.GetAxisRaw("Vertical") < 0f)
				{
					this.GoDown();
					this._audioSource.PlayOneShot(this._uiClickSound);
					this.timeDelayCounter = 0f;
				}
			}
			if (Input.GetButtonDown("Submit"))
			{
				this.SubmitMenu();
				this._audioSource.PlayOneShot(this._uiConfirmSound);
			}
			if (Input.GetButtonDown("Cancel"))
			{
				this.CloseSelectCharacter();
				this._audioSource.PlayOneShot(this._uiCancelClickSound);
			}
		}
	}

	// Token: 0x0600006F RID: 111 RVA: 0x000049AB File Offset: 0x00002BAB
	public void SubmitMenu()
	{
		if (!this.isEndAnimationStarted)
		{
			if (this.isConfirmationOpen)
			{
				base.StartCoroutine(this.CrashAnimationNew());
				return;
			}
			this.OpenSelectCharacter();
		}
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000049D4 File Offset: 0x00002BD4
	public void StartCharacterSelection()
	{
		Debug.Log("Playing character selection sequence");
		this.isActive = true;
		this._canvasCharacterSelect.SetActive(true);
		this.cam = GameManager.instance._playerCamera.gameObject;
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.gameObject.SetActive(false);
		this.cam.transform.position = this._bots[this.botStartingPos].transform.position + this._cameraRelativePostion;
		this.cam.transform.LookAt(this._bots[this.botStartingPos].transform.position + this._cameraRelativeFocus);
		this._light.transform.position = this._bots[this.botStartingPos].transform.position + this._lightRelativePosition;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		this.currentPosId = this.botStartingPos;
		UIManager.instance.FadeOut(6f);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00004B08 File Offset: 0x00002D08
	public void GoLeft()
	{
		if (this.currentPosId >= 1)
		{
			this.currentPosId--;
			this._light.transform.position = this._bots[this.currentPosId].transform.position + this._lightRelativePosition;
			if (this.prevCamAnimation != null)
			{
				base.StopCoroutine(this.prevCamAnimation);
			}
			this.prevCamAnimation = base.StartCoroutine(this.Animation(this._bots[this.currentPosId].transform.position + this._cameraRelativePostion));
		}
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00004BAC File Offset: 0x00002DAC
	public void GoRight()
	{
		if (this.currentPosId + 1 < this._bots.Length)
		{
			this.currentPosId++;
			this._light.transform.position = this._bots[this.currentPosId].transform.position + this._lightRelativePosition;
			if (this.prevCamAnimation != null)
			{
				base.StopCoroutine(this.prevCamAnimation);
			}
			this.prevCamAnimation = base.StartCoroutine(this.Animation(this._bots[this.currentPosId].transform.position + this._cameraRelativePostion));
		}
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00004C58 File Offset: 0x00002E58
	public void GoUp()
	{
		if (this.currentPosId >= this._nbCollum)
		{
			this.currentPosId -= this._nbCollum;
			this._light.transform.position = this._bots[this.currentPosId].transform.position + this._lightRelativePosition;
			if (this.prevCamAnimation != null)
			{
				base.StopCoroutine(this.prevCamAnimation);
			}
			this.prevCamAnimation = base.StartCoroutine(this.Animation(this._bots[this.currentPosId].transform.position + this._cameraRelativePostion));
		}
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00004D04 File Offset: 0x00002F04
	public void GoDown()
	{
		if (this.currentPosId <= this._nbCollum * (this._nbRow - 1) - 1)
		{
			this.currentPosId += this._nbCollum;
			this._light.transform.position = this._bots[this.currentPosId].transform.position + this._lightRelativePosition;
			if (this.prevCamAnimation != null)
			{
				base.StopCoroutine(this.prevCamAnimation);
			}
			this.prevCamAnimation = base.StartCoroutine(this.Animation(this._bots[this.currentPosId].transform.position + this._cameraRelativePostion));
		}
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00004DBA File Offset: 0x00002FBA
	private IEnumerator Animation(Vector3 newPostion)
	{
		Vector3 velocity = Vector3.zero;
		Quaternion quaternion = Quaternion.LookRotation(this._bots[this.currentPosId].transform.position + this._cameraRelativeFocus - this.cam.transform.position);
		this._bots[this.currentPosId].GetComponent<Animator>().SetTrigger(this._animationName[Random.Range(0, this._animationName.Length)]);
		for (;;)
		{
			this.cam.transform.position = Vector3.SmoothDamp(this.cam.transform.position, newPostion, ref velocity, 0.5f);
			quaternion = Quaternion.LookRotation(this._bots[this.currentPosId].transform.position + this._cameraRelativeFocus - this.cam.transform.position);
			this.cam.transform.rotation = Quaternion.Slerp(this.cam.transform.rotation, quaternion, 0.05f);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00004DD0 File Offset: 0x00002FD0
	public void OpenSelectCharacter()
	{
		this.isConfirmationOpen = true;
		this._confirmationMenu.SetActive(true);
		this._pauseMenu.SetCanOpenMenu(false);
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00004DFD File Offset: 0x00002FFD
	public void CloseSelectCharacter()
	{
		this.isConfirmationOpen = false;
		this._confirmationMenu.SetActive(false);
		this._pauseMenu.SetCanOpenMenu(true);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00004E2A File Offset: 0x0000302A
	private IEnumerator CrashAnimationNew()
	{
		this.isEndAnimationStarted = true;
		if (this.prevCamAnimation != null)
		{
			base.StopCoroutine(this.prevCamAnimation);
		}
		this.prevCamAnimation = base.StartCoroutine(this.CamCrashAnimation(this._cameraBackLookAt.gameObject, 2f));
		this._light.SetActive(false);
		this._confirmationMenu.SetActive(false);
		this._canvasControl.SetActive(false);
		this._audioSource.PlayOneShot(this._metalCreaking);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this._pauseMenu.SetCanOpenMenu(true);
		yield return new WaitForSeconds(0.5f);
		foreach (Rigidbody rigidbody in this._fallingPlatform)
		{
			rigidbody.isKinematic = false;
			rigidbody.useGravity = true;
		}
		yield return new WaitForSeconds(0.8f);
		Collider[] array2 = this.allCollider;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].enabled = true;
		}
		foreach (Rigidbody rigidbody2 in this.allRb)
		{
			rigidbody2.isKinematic = false;
			rigidbody2.useGravity = true;
			rigidbody2.AddForce(new Vector3((float)Random.Range(-5, 5), 0f, (float)Random.Range(-5, 5)), ForceMode.VelocityChange);
		}
		Animator[] array3 = this.allAnimator;
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i].enabled = false;
		}
		ParticleSystem[] particlesEffects = this._particlesEffects;
		for (int i = 0; i < particlesEffects.Length; i++)
		{
			particlesEffects[i].Play(true);
		}
		this._audioSource.PlayOneShot(this._debrisSound);
		yield return new WaitForSeconds(0.5f);
		this._audioSource.PlayOneShot(this._metalPipeSound);
		yield return new WaitForSeconds(2f);
		base.StopCoroutine(this.prevCamAnimation);
		yield return new WaitForSeconds(2f);
		this._canvasCharacterSelect.SetActive(true);
		this._canvasControl.SetActive(false);
		this._canvasCorner.SetActive(false);
		this._pleaseStandByScreen.SetActive(true);
		this._textStandBy.SetActive(true);
		this._staticNoise.Play();
		yield return new WaitForSeconds(2.5f);
		this._textStandBy.SetActive(false);
		this._textStandByLoading.SetActive(true);
		yield return new WaitForSeconds(2.5f);
		this._staticNoise.Stop();
		this._audioSource.PlayOneShot(this._roughClick);
		UIManager.instance.FadeInInstant();
		GameManager.instance.gameObject.GetComponent<AudioManager>().FadeOutSounds();
		yield return new WaitForSeconds(2f);
		foreach (Rigidbody rigidbody3 in this.allRb)
		{
			rigidbody3.isKinematic = true;
			rigidbody3.useGravity = false;
		}
		foreach (Rigidbody rigidbody4 in this._fallingPlatform)
		{
			rigidbody4.isKinematic = true;
			rigidbody4.useGravity = false;
		}
		base.StopCoroutine(this.prevCamAnimation);
		this.CloseMenu();
		yield return null;
		yield break;
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00004E39 File Offset: 0x00003039
	private IEnumerator CamCrashAnimation(GameObject lookAtPos, float speed = 2f)
	{
		Vector3 velocity = Vector3.zero;
		Quaternion quaternion = Quaternion.LookRotation(lookAtPos.transform.position - this.cam.transform.position);
		for (;;)
		{
			this.cam.transform.position = Vector3.SmoothDamp(this.cam.transform.position, this._cameraBackPosition.position, ref velocity, 70f * Time.deltaTime);
			quaternion = Quaternion.LookRotation(lookAtPos.transform.position - this.cam.transform.position);
			this.cam.transform.rotation = Quaternion.Slerp(this.cam.transform.rotation, quaternion, speed * Time.deltaTime);
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00004E56 File Offset: 0x00003056
	private IEnumerator ZoomCamToPosition(Transform pos, float zoomSpeed)
	{
		while (Vector3.Distance(pos.position, this.cam.transform.position) > 1f)
		{
			Quaternion quaternion = Quaternion.LookRotation(pos.position - this.cam.transform.position);
			this.cam.transform.rotation = Quaternion.Slerp(this.cam.transform.rotation, quaternion, 5f * Time.deltaTime);
			this.cam.transform.position += Vector3.Normalize(pos.transform.position - this.cam.transform.position) * zoomSpeed * Time.deltaTime;
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00004E74 File Offset: 0x00003074
	private void CloseMenu()
	{
		this.isActive = false;
		base.StopAllCoroutines();
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		GameManager.instance._firstPersonController.gameObject.SetActive(true);
		this._canvasCharacterSelect.SetActive(false);
		this._introAnimation.StartSecondPartAniamtion();
	}

	// Token: 0x040000A6 RID: 166
	[SerializeField]
	private IntroAnimation _introAnimation;

	// Token: 0x040000A7 RID: 167
	[SerializeField]
	private GameObject _canvasCharacterSelect;

	// Token: 0x040000A8 RID: 168
	[SerializeField]
	private GameObject _pleaseStandByScreen;

	// Token: 0x040000A9 RID: 169
	[SerializeField]
	private GameObject _textStandBy;

	// Token: 0x040000AA RID: 170
	[SerializeField]
	private GameObject _textStandByLoading;

	// Token: 0x040000AB RID: 171
	[SerializeField]
	private GameObject _confirmationMenu;

	// Token: 0x040000AC RID: 172
	[SerializeField]
	private GameObject _canvasControl;

	// Token: 0x040000AD RID: 173
	[SerializeField]
	private GameObject _canvasCorner;

	// Token: 0x040000AE RID: 174
	[SerializeField]
	private Transform _cameraBackPosition;

	// Token: 0x040000AF RID: 175
	[SerializeField]
	private Transform _cameraBackLookAt;

	// Token: 0x040000B0 RID: 176
	[SerializeField]
	private GameObject botsMaster;

	// Token: 0x040000B1 RID: 177
	[SerializeField]
	private GameObject _light;

	// Token: 0x040000B2 RID: 178
	[SerializeField]
	private GameObject _playerBot;

	// Token: 0x040000B3 RID: 179
	[SerializeField]
	private GameObject _playerBotMain;

	// Token: 0x040000B4 RID: 180
	[SerializeField]
	private DialogueTrigger _dialogueInstructor;

	// Token: 0x040000B5 RID: 181
	[SerializeField]
	private Rigidbody[] _fallingPlatform;

	// Token: 0x040000B6 RID: 182
	[SerializeField]
	private ParticleSystem[] _particlesEffects;

	// Token: 0x040000B7 RID: 183
	[SerializeField]
	private GameObject[] _bots;

	// Token: 0x040000B8 RID: 184
	[SerializeField]
	private GameObject _chosenBot;

	// Token: 0x040000B9 RID: 185
	[SerializeField]
	private Animator _grabAnimator;

	// Token: 0x040000BA RID: 186
	[Header("Audio")]
	[SerializeField]
	private AudioSource _staticNoise;

	// Token: 0x040000BB RID: 187
	[SerializeField]
	private AudioClip _debrisSound;

	// Token: 0x040000BC RID: 188
	[SerializeField]
	private AudioClip _metalPipeSound;

	// Token: 0x040000BD RID: 189
	[SerializeField]
	private AudioClip _uiClickSound;

	// Token: 0x040000BE RID: 190
	[SerializeField]
	private AudioClip _uiConfirmSound;

	// Token: 0x040000BF RID: 191
	[SerializeField]
	private AudioClip _metalCreaking;

	// Token: 0x040000C0 RID: 192
	[SerializeField]
	private AudioClip _uiCancelClickSound;

	// Token: 0x040000C1 RID: 193
	[SerializeField]
	private AudioClip _roughClick;

	// Token: 0x040000C2 RID: 194
	private AudioSource _audioSource;

	// Token: 0x040000C3 RID: 195
	private Vector3 _cameraRelativePostion = new Vector3(0f, 3f, -3f);

	// Token: 0x040000C4 RID: 196
	private Vector3 _cameraRelativeFocus = new Vector3(0f, 1.5f, 0f);

	// Token: 0x040000C5 RID: 197
	private Vector3 _lightRelativePosition = new Vector3(0f, 4f, 0f);

	// Token: 0x040000C6 RID: 198
	private string[] _animationName = new string[] { "Wave" };

	// Token: 0x040000C7 RID: 199
	private int _nbRow = 3;

	// Token: 0x040000C8 RID: 200
	private int _nbCollum = 4;

	// Token: 0x040000C9 RID: 201
	private int currentPosId;

	// Token: 0x040000CA RID: 202
	private Vector3 currentPos = Vector3.zero;

	// Token: 0x040000CB RID: 203
	private Coroutine prevCamAnimation;

	// Token: 0x040000CC RID: 204
	private GameObject cam;

	// Token: 0x040000CD RID: 205
	private bool isActive;

	// Token: 0x040000CE RID: 206
	private bool isConfirmationOpen;

	// Token: 0x040000CF RID: 207
	private bool isEndAnimationStarted;

	// Token: 0x040000D0 RID: 208
	private Collider[] allCollider;

	// Token: 0x040000D1 RID: 209
	private Rigidbody[] allRb;

	// Token: 0x040000D2 RID: 210
	private Animator[] allAnimator;

	// Token: 0x040000D3 RID: 211
	private Rigidbody[] _rbPlayerBot;

	// Token: 0x040000D4 RID: 212
	private float timeDelayCounter;

	// Token: 0x040000D5 RID: 213
	private readonly float timeDelay = 0.5f;

	// Token: 0x040000D6 RID: 214
	private readonly int botStartingPos = 9;

	// Token: 0x040000D7 RID: 215
	private PauseMenu _pauseMenu;
}
