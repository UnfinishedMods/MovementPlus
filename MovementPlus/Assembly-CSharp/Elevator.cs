using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class Elevator : MonoBehaviour
{
	// Token: 0x060000A6 RID: 166 RVA: 0x000054B4 File Offset: 0x000036B4
	private void Start()
	{
		this._firstPersonCharacter = GameManager.instance._firstPersonController.gameObject;
		this._firstPersonCamera = GameManager.instance._playerCamera.gameObject;
		this._audioSource = base.GetComponent<AudioSource>();
		this._soundBeep.Play();
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00005502 File Offset: 0x00003702
	public void OpenFirstDoor()
	{
		this._animator.SetBool("OpenBool", true);
		this._soundOpening.Play();
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00005520 File Offset: 0x00003720
	public void CloseFirstDoor()
	{
		this._animator.SetBool("OpenBool", false);
		this._soundClosing.Play();
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0000553E File Offset: 0x0000373E
	public void OpenSecondDoor()
	{
		this._animator.SetTrigger("OpenSecond");
		this._soundOpening.Play();
	}

	// Token: 0x060000AA RID: 170 RVA: 0x0000555B File Offset: 0x0000375B
	public void CloseSecondDoor()
	{
		this._animator.SetTrigger("CloseSecond");
		this._soundClosing.Play();
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00005578 File Offset: 0x00003778
	public void TransportToNextLevel()
	{
		int num = 2;
		base.StartCoroutine(this.AnimationToNextScene(num));
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00005595 File Offset: 0x00003795
	public void TransportToLevelID(int _sceneID)
	{
		base.StartCoroutine(this.AnimationToSceneID(_sceneID));
	}

	// Token: 0x060000AD RID: 173 RVA: 0x000055A5 File Offset: 0x000037A5
	private IEnumerator AnimationToSceneID(int _sceneID)
	{
		this._animator.SetBool("OpenBool", false);
		this._soundClosing.Play();
		yield return new WaitForSeconds(2f);
		this._music.Play();
		this._soundMoving.Play();
		GameManager.instance.GoToLevel(_sceneID);
		yield break;
	}

	// Token: 0x060000AE RID: 174 RVA: 0x000055BB File Offset: 0x000037BB
	private IEnumerator AnimationToNextScene(int _sceneID)
	{
		this._animator.SetBool("OpenBool", false);
		this._soundClosing.Play();
		yield return new WaitForSeconds(2f);
		this._music.Play();
		this._soundMoving.Play();
		GameManager.instance.FinishLevel();
		yield break;
	}

	// Token: 0x040000F8 RID: 248
	[SerializeField]
	private Animator _animator;

	// Token: 0x040000F9 RID: 249
	[SerializeField]
	private GameObject _elevatorAsset;

	// Token: 0x040000FA RID: 250
	[SerializeField]
	private AudioSource _soundOpening;

	// Token: 0x040000FB RID: 251
	[SerializeField]
	private AudioSource _soundClosing;

	// Token: 0x040000FC RID: 252
	[SerializeField]
	private AudioSource _soundMoving;

	// Token: 0x040000FD RID: 253
	[SerializeField]
	private AudioSource _music;

	// Token: 0x040000FE RID: 254
	[SerializeField]
	private AudioSource _soundBeep;

	// Token: 0x040000FF RID: 255
	private GameObject _firstPersonCharacter;

	// Token: 0x04000100 RID: 256
	private GameObject _firstPersonCamera;

	// Token: 0x04000101 RID: 257
	private GameObject _firstPersonCameraPivot;

	// Token: 0x04000102 RID: 258
	private AudioSource _audioSource;
}
