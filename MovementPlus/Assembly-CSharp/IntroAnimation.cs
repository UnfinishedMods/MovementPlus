using System;
using System.Collections;
using TMPro;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class IntroAnimation : MonoBehaviour
{
	// Token: 0x0600012A RID: 298 RVA: 0x00006F73 File Offset: 0x00005173
	private void Start()
	{
		this._audioSource = base.GetComponent<AudioSource>();
		this._canvasGroupCameraControls = this._canvasCameraControls.GetComponent<CanvasGroup>();
		this.StartCoroutineIntroAnimation();
		this._movingTuto.SetActive(false);
		this._canvasFastForward.SetActive(false);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00006FB0 File Offset: 0x000051B0
	public void StartCoroutineIntroAnimation()
	{
		this._currentCoroutine = base.StartCoroutine(this.CoroutineAnimation());
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00006FC4 File Offset: 0x000051C4
	private void Update()
	{
		if (Input.GetButtonDown("Jump") && this._currentCoroutine != null && this._canFastFoward)
		{
			if (!this._isFastFowarding)
			{
				this.ToggleFastForward(true);
				return;
			}
			this.ToggleFastForward(false);
		}
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00006FF9 File Offset: 0x000051F9
	private void ToggleFastForward(bool turnOn)
	{
		if (turnOn)
		{
			Time.timeScale = 4f;
			this._isFastFowarding = true;
			this._canvasFastForward.SetActive(true);
			return;
		}
		Time.timeScale = 1f;
		this._isFastFowarding = false;
		this._canvasFastForward.SetActive(false);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00007039 File Offset: 0x00005239
	private IEnumerator CoroutineAnimation()
	{
		Debug.Log("Playing text animation");
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		GameManager.instance._firstPersonController.gameObject.SetActive(false);
		base.StartCoroutine(this.CoroutineFadeSpacebar());
		this._CanvasLoading.SetActive(true);
		this._canFastFoward = true;
		yield return this.TextWrite("Welcome to the Unfinished Game Development Testing Facility™", 0.02f);
		this.SkipLine();
		this.SkipLine();
		this.TextWriteInstant("------------------------------------------------");
		yield return this.TextWait(2f);
		this.SkipLine();
		this.SkipLine();
		this.SkipLine();
		this.TextWriteInstant("[Press any key to continue]");
		while (!Input.anyKeyDown && !this._isFastFowarding)
		{
			yield return null;
		}
		this._textConsole = "";
		yield return this.TextWrite("Launching Character Selection Sequence", 0.02f);
		yield return this.TextWait(1f);
		this.SkipLine();
		this.SkipLine();
		this.TextWriteInstant("------------------------------------------------");
		this.SkipLine();
		this.SkipLine();
		yield return this.TextWrite("Loading factory assets...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading funny dialogues...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading recognizable sounds...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading microtransactions...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading some fancy graphics...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading gameplay elements...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		this.SkipLine();
		yield return this.TextWait(3f);
		this._textConsole = "Launching Character Selection Sequence";
		this.SkipLine();
		this.SkipLine();
		this.TextWriteInstant("------------------------------------------------");
		this.SkipLine();
		this.SkipLine();
		yield return this.TextWrite("Loading surprise mechanics...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading recursive loading, loading recursive loading, loading recursive loading, loading recursive loading, loading recursive loading, ...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading a rat...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading a handful of bugs (features)...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		yield return this.TextWrite("Loading quantum invariability...", 0.02f);
		yield return this.TextLoading(0.5f);
		this.TextWriteInstant("[Completed?]");
		yield return this.TextWait(0.5f);
		this.SkipLine();
		this.SkipLine();
		yield return this.TextWait(2f);
		this.TextWriteInstant("<color=green>Loading process completed!</color>");
		this._audioSource.PlayOneShot(this._completeSound);
		yield return this.TextWait(1f);
		this.SkipLine();
		this.SkipLine();
		this.TextWriteInstant("------------------------------------------------");
		this.SkipLine();
		this.SkipLine();
		yield return this.TextWrite("Launching Unfinished Game™ testing session!", 0.02f);
		yield return this.TextWait(0.5f);
		this.SkipLine();
		this.SkipLine();
		this.TextWriteInstant("[Press any key to continue to character selection]");
		while (!Input.anyKeyDown && !this._isFastFowarding)
		{
			yield return null;
		}
		UIManager.instance.FadeIn(8f);
		yield return new WaitForSeconds(4f);
		this._characterSelection.StartCharacterSelection();
		this._CanvasLoading.SetActive(false);
		this._canFastFoward = false;
		this.ToggleFastForward(false);
		yield return null;
		yield break;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00007048 File Offset: 0x00005248
	private IEnumerator CoroutineFadeSpacebar()
	{
		yield return new WaitForSeconds(2f);
		while (this._skipSpacebar.alpha > 0f)
		{
			this._skipSpacebar.alpha -= Time.deltaTime;
			yield return null;
		}
		this._skipSpacebar.alpha = 0f;
		yield break;
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00007057 File Offset: 0x00005257
	public void StartSecondPartAniamtion()
	{
		this._currentCoroutine = base.StartCoroutine(this.StartIntroAnimation());
	}

	// Token: 0x06000131 RID: 305 RVA: 0x0000706B File Offset: 0x0000526B
	private IEnumerator StartIntroAnimation()
	{
		base.StopCoroutine(this.CoroutineAnimation());
		this._CanvasLoading.SetActive(false);
		this._canFastFoward = true;
		Debug.Log("Starting IntroAnimation3D on rail");
		base.StartCoroutine(this.FadeIn());
		this._canvasBooting.SetActive(true);
		GameManager.instance.gameObject.GetComponent<AudioManager>().FadeInSounds();
		yield return new WaitForSeconds(4f);
		this._cameraAnim.gameObject.GetComponent<Animator>().enabled = true;
		this._cameraAnim.gameObject.GetComponent<Animator>().SetTrigger("Start");
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		this._smoothCamera.ToggleFollowMoveCamera(false);
		GameManager.instance._firstPersonController.gameObject.SetActive(true);
		GameObject[] array = this._botsAssembly;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GetComponent<Animator>().SetTrigger("Start");
		}
		this._motorRunning.Play();
		UIManager.instance.FadeOut(6f);
		yield return new WaitForSeconds(2f);
		this._canvasBooting.SetActive(false);
		yield return new WaitForSeconds(2f);
		this._botFalling.SetActive(true);
		yield return new WaitForSeconds(7f);
		this._motorRunning.Stop();
		this._motorRunning.PlayOneShot(this._motorStopping);
		yield return new WaitForSeconds(5f);
		this._textMeshScan.text = "Tester validation in progress...";
		this._animScanner.SetTrigger("Start");
		this._scanSound.Play();
		base.StartCoroutine(this.FadeOut());
		yield return new WaitForSeconds(3f);
		this._textMeshScan.text = "<color=green>Tester validated.</color>";
		this._scanSound.PlayOneShot(this._completeSound);
		yield return new WaitForSeconds(2f);
		this._textMeshScan.text = "Happy testing!";
		this._doorOpeningSound.Play();
		this._alarmSound.Play();
		foreach (GameObject gameObject in this._lamps)
		{
			gameObject.GetComponent<MeshRenderer>().material = this._redLightMat;
			gameObject.GetComponent<Animator>().SetTrigger("Start");
		}
		array = this._spotLights;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
		yield return new WaitForSeconds(1.5f);
		this._animTrapdoor.SetTrigger("Start");
		yield return new WaitForSeconds(1.5f);
		this._fallingWind.Play();
		base.StartCoroutine(this.SoundVolumeCurve(this._fallingWind, 3f, 0.5f));
		yield return new WaitForSeconds(1f);
		this._doorOpeningSound.Stop();
		this._alarmSound.Stop();
		this._particuleLanding.Play(true);
		this._fallingWind.Stop();
		this._landingSource.Play();
		yield return new WaitForSeconds(5.5f);
		this._currentCoroutine = null;
		this.EndIntroAnimation();
		yield return null;
		yield break;
	}

	// Token: 0x06000132 RID: 306 RVA: 0x0000707C File Offset: 0x0000527C
	private void EndIntroAnimation()
	{
		this._cameraAnim.depth = -5f;
		this._cameraAnim.gameObject.GetComponent<Animator>().enabled = false;
		GameManager.instance._firstPersonController.transform.position = this._posEndCharacter.position;
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		GameManager.instance._firstPersonController.gameObject.SetActive(true);
		this._smoothCamera.ToggleFollowMoveCamera(true);
		this._movingTuto.SetActive(true);
		this._canFastFoward = false;
		this.ToggleFastForward(false);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00007129 File Offset: 0x00005329
	private IEnumerator TextWait(float waitTime)
	{
		float num;
		for (float counter = 0f; counter < waitTime; counter = num + 1f)
		{
			this._textConsole += "_";
			this._textMesh.text = this._textConsole;
			yield return new WaitForSeconds(0.5f);
			this._textConsole = this._textConsole.Remove(this._textConsole.Length - 1);
			this._textMesh.text = this._textConsole;
			yield return new WaitForSeconds(0.5f);
			num = counter;
		}
		yield break;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0000713F File Offset: 0x0000533F
	private IEnumerator TextWrite(string addText, float waitTime)
	{
		int num;
		for (int i = 0; i < addText.Length; i = num + 1)
		{
			this._textConsole += addText[i].ToString();
			this._textConsole += "_";
			this._textMesh.text = this._textConsole;
			this._textConsole = this._textConsole.Remove(this._textConsole.Length - 1);
			this._audioSource.PlayOneShot(this._keyboardSounds[Random.Range(0, this._keyboardSounds.Length)]);
			yield return new WaitForSeconds(waitTime);
			num = i;
		}
		yield return null;
		yield break;
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0000715C File Offset: 0x0000535C
	private void TextWriteInstant(string newText)
	{
		this._textConsole += newText;
		this._textMesh.text = this._textConsole;
		this._audioSource.PlayOneShot(this._keyboardSounds[Random.Range(0, this._keyboardSounds.Length)]);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x000071AC File Offset: 0x000053AC
	private void SkipLine()
	{
		this._textConsole += "\n";
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000071C4 File Offset: 0x000053C4
	private IEnumerator TextLoading(float loadTime)
	{
		for (float counter = 0f; counter < loadTime; counter += 0.6f)
		{
			this._textConsole += "/";
			this._textMesh.text = this._textConsole;
			yield return new WaitForSeconds(0.2f);
			this._textConsole = this._textConsole.Remove(this._textConsole.Length - 1);
			this._textConsole += "-";
			this._textMesh.text = this._textConsole;
			yield return new WaitForSeconds(0.2f);
			this._textConsole = this._textConsole.Remove(this._textConsole.Length - 1);
			this._textConsole += "\\";
			this._textMesh.text = this._textConsole;
			yield return new WaitForSeconds(0.2f);
			this._textConsole = this._textConsole.Remove(this._textConsole.Length - 1);
			this._textMesh.text = this._textConsole;
		}
		yield break;
	}

	// Token: 0x06000138 RID: 312 RVA: 0x000071DA File Offset: 0x000053DA
	private IEnumerator SoundVolumeCurve(AudioSource audioSource, float transitionTime = 3f, float endVolume = 0.5f)
	{
		audioSource.volume = 0f;
		float counter = 0f;
		while (counter < transitionTime)
		{
			audioSource.volume = endVolume / transitionTime * counter;
			counter += Time.deltaTime;
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000071F7 File Offset: 0x000053F7
	private IEnumerator FadeIn()
	{
		this._canvasCameraControls.SetActive(true);
		for (float alpha = 0f; alpha < 1f; alpha += 0.1f * this._speedFadeCameraControls * Time.deltaTime)
		{
			if (alpha > 1f)
			{
				alpha = 1f;
			}
			this._canvasGroupCameraControls.alpha = alpha;
			yield return null;
		}
		this._canvasGroupCameraControls.alpha = 1f;
		yield return null;
		yield break;
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00007206 File Offset: 0x00005406
	private IEnumerator FadeOut()
	{
		for (float alpha = 1f; alpha > 0f; alpha -= 0.1f * this._speedFadeCameraControls * Time.deltaTime)
		{
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			this._canvasGroupCameraControls.alpha = alpha;
			yield return null;
		}
		this._canvasGroupCameraControls.alpha = 0f;
		this._canvasCameraControls.SetActive(false);
		yield return null;
		yield break;
	}

	// Token: 0x040001C7 RID: 455
	[SerializeField]
	private TextMeshProUGUI _textMesh;

	// Token: 0x040001C8 RID: 456
	[SerializeField]
	private CanvasGroup _skipSpacebar;

	// Token: 0x040001C9 RID: 457
	[SerializeField]
	private GameObject _CanvasLoading;

	// Token: 0x040001CA RID: 458
	[SerializeField]
	private GameObject _canvasBooting;

	// Token: 0x040001CB RID: 459
	[SerializeField]
	private GameObject _canvasFastForward;

	// Token: 0x040001CC RID: 460
	[SerializeField]
	private Transform _posEndCharacter;

	// Token: 0x040001CD RID: 461
	[SerializeField]
	private Camera _cameraAnim;

	// Token: 0x040001CE RID: 462
	[SerializeField]
	private SmoothCamera _smoothCamera;

	// Token: 0x040001CF RID: 463
	[SerializeField]
	private Animator _animTrapdoor;

	// Token: 0x040001D0 RID: 464
	[SerializeField]
	private GameObject[] _lamps;

	// Token: 0x040001D1 RID: 465
	[SerializeField]
	private GameObject[] _spotLights;

	// Token: 0x040001D2 RID: 466
	[SerializeField]
	private Material _redLightMat;

	// Token: 0x040001D3 RID: 467
	[SerializeField]
	private GameObject[] _botsAssembly;

	// Token: 0x040001D4 RID: 468
	[SerializeField]
	private TextMeshPro _textMeshScan;

	// Token: 0x040001D5 RID: 469
	[SerializeField]
	private GameObject _botFalling;

	// Token: 0x040001D6 RID: 470
	[SerializeField]
	private Animator _animScanner;

	// Token: 0x040001D7 RID: 471
	[SerializeField]
	private ParticleSystem _particuleLanding;

	// Token: 0x040001D8 RID: 472
	[SerializeField]
	private GameObject _movingTuto;

	// Token: 0x040001D9 RID: 473
	[SerializeField]
	private CharacterSelection _characterSelection;

	// Token: 0x040001DA RID: 474
	[SerializeField]
	private GameObject _canvasCameraControls;

	// Token: 0x040001DB RID: 475
	private CanvasGroup _canvasGroupCameraControls;

	// Token: 0x040001DC RID: 476
	private float _speedFadeCameraControls = 4f;

	// Token: 0x040001DD RID: 477
	[Header("Audio")]
	[SerializeField]
	private AudioClip[] _keyboardSounds;

	// Token: 0x040001DE RID: 478
	[SerializeField]
	private AudioSource _doorOpeningSound;

	// Token: 0x040001DF RID: 479
	[SerializeField]
	private AudioSource _alarmSound;

	// Token: 0x040001E0 RID: 480
	[SerializeField]
	private AudioClip _completeSound;

	// Token: 0x040001E1 RID: 481
	[SerializeField]
	private AudioSource _landingSource;

	// Token: 0x040001E2 RID: 482
	[SerializeField]
	private AudioSource _fallingWind;

	// Token: 0x040001E3 RID: 483
	[SerializeField]
	private AudioClip _bootingUpSound;

	// Token: 0x040001E4 RID: 484
	[SerializeField]
	private AudioSource _motorRunning;

	// Token: 0x040001E5 RID: 485
	[SerializeField]
	private AudioClip _motorStopping;

	// Token: 0x040001E6 RID: 486
	[SerializeField]
	private AudioSource _scanSound;

	// Token: 0x040001E7 RID: 487
	private AudioSource _audioSource;

	// Token: 0x040001E8 RID: 488
	private string _textConsole = "";

	// Token: 0x040001E9 RID: 489
	private Coroutine _currentCoroutine;

	// Token: 0x040001EA RID: 490
	private bool _isFastFowarding;

	// Token: 0x040001EB RID: 491
	private bool _canFastFoward;
}
