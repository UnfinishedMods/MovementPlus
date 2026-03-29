using System;
using System.Collections;
using TMPro;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class Grass : MonoBehaviour
{
	// Token: 0x0600010B RID: 267 RVA: 0x0000687F File Offset: 0x00004A7F
	private void Start()
	{
		this._canvas.gameObject.SetActive(false);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00006892 File Offset: 0x00004A92
	public void TouchGrass()
	{
		base.StartCoroutine(this.CoroutineTouchGrass());
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000068A1 File Offset: 0x00004AA1
	private IEnumerator CoroutineTouchGrass()
	{
		GameManager.instance.gameObject.GetComponent<AchievementManager>().UnlockTouchGrass();
		this._text.text = "Touching grass in... 3";
		this._audioSource.PlayOneShot(this._beepingSound);
		this._canvas.gameObject.SetActive(true);
		yield return new WaitForSeconds(1f);
		this._text.text = "Touching grass in... 2";
		this._audioSource.PlayOneShot(this._beepingSound);
		yield return new WaitForSeconds(1f);
		this._text.text = "Touching grass in... 1";
		this._audioSource.PlayOneShot(this._beepingSound);
		yield return new WaitForSeconds(1f);
		this._text.text = "Touching grass in... 0";
		this._audioSource.PlayOneShot(this._beepingSound);
		yield return new WaitForSeconds(1f);
		this._text.text = "Touching grass!";
		this._audioSource.PlayOneShot(this._beepingSound);
		yield return new WaitForSeconds(3f);
		Application.Quit();
		yield break;
	}

	// Token: 0x0400019C RID: 412
	[SerializeField]
	private Canvas _canvas;

	// Token: 0x0400019D RID: 413
	[SerializeField]
	private TextMeshProUGUI _text;

	// Token: 0x0400019E RID: 414
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x0400019F RID: 415
	[SerializeField]
	private AudioClip _beepingSound;
}
