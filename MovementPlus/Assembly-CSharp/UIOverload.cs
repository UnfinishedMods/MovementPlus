using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200006A RID: 106
public class UIOverload : MonoBehaviour
{
	// Token: 0x06000235 RID: 565 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
	private void Start()
	{
		this._objectives.GetComponent<CanvasGroup>().alpha = 0f;
		this._minimap.GetComponent<CanvasGroup>().alpha = 0f;
		this._healthStats.GetComponent<CanvasGroup>().alpha = 0f;
		this._equip.GetComponent<CanvasGroup>().alpha = 0f;
		this._brokenGlass.GetComponent<CanvasGroup>().alpha = 0f;
		this._audioSource = base.GetComponent<AudioSource>();
		this._randomStuff.SetActive(false);
		this._lightRed.enabled = true;
		this._lightGreen.enabled = false;
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000C84A File Offset: 0x0000AA4A
	private IEnumerator CoroutineTuto()
	{
		this.ShowObjectives();
		this._audioSource.PlayOneShot(this._soundUi);
		yield return new WaitForSeconds(3f);
		this.ShowMinimap();
		this._audioSource.PlayOneShot(this._soundUi);
		yield return new WaitForSeconds(3f);
		this.ShowHealthStats();
		this._audioSource.PlayOneShot(this._soundUi);
		yield return new WaitForSeconds(3f);
		this.ShowEquip();
		this._audioSource.PlayOneShot(this._soundUi);
		yield return new WaitForSeconds(3f);
		this._randomStuff.SetActive(true);
		float waitTime = 1f;
		int num;
		for (int i = 0; i < 15; i = num + 1)
		{
			Object.Instantiate<GameObject>(this._randomStuff, base.transform.position, Quaternion.Euler(0f, 0f, (float)Random.Range(-45, 45)), this._emptySpawn.transform).GetComponent<RectTransform>().anchoredPosition = new Vector2((float)Random.Range(-400, 400), (float)Random.Range(-200, 200));
			this._audioSource.PlayOneShot(this._soundUi);
			yield return new WaitForSeconds(waitTime);
			waitTime /= 1.2f;
			num = i;
		}
		yield return new WaitForSeconds(0.5f);
		this._brokenGlass.GetComponent<CanvasGroup>().alpha = 1f;
		this._audioSource.PlayOneShot(this._soundBreakingGlass);
		yield return new WaitForSeconds(2f);
		this._finalMessage.SetActive(true);
		this._audioSource.PlayOneShot(this._soundCompleted);
		yield return new WaitForSeconds(3f);
		base.StartCoroutine(this.FadeOut(this._canvas.GetComponent<CanvasGroup>()));
		this._lightRed.enabled = false;
		this._rendLightRed.material = this._matLightNormal;
		this._lightGreen.enabled = true;
		this._rendLightGreen.material = this._matLightGreen;
		this._door.OpenGate();
		yield return null;
		yield break;
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0000C859 File Offset: 0x0000AA59
	public void OpenUIOverload()
	{
		base.StartCoroutine(this.CoroutineTuto());
	}

	// Token: 0x06000238 RID: 568 RVA: 0x0000C868 File Offset: 0x0000AA68
	public void ShowObjectives()
	{
		base.StartCoroutine(this.FadeIn(this._objectives.GetComponent<CanvasGroup>()));
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0000C882 File Offset: 0x0000AA82
	public void ShowMinimap()
	{
		base.StartCoroutine(this.FadeIn(this._minimap.GetComponent<CanvasGroup>()));
	}

	// Token: 0x0600023A RID: 570 RVA: 0x0000C89C File Offset: 0x0000AA9C
	public void ShowHealthStats()
	{
		base.StartCoroutine(this.FadeIn(this._healthStats.GetComponent<CanvasGroup>()));
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0000C8B6 File Offset: 0x0000AAB6
	public void ShowEquip()
	{
		base.StartCoroutine(this.FadeIn(this._equip.GetComponent<CanvasGroup>()));
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
	private IEnumerator FadeIn(CanvasGroup _canvasGroup)
	{
		for (float alpha = 0f; alpha < 1f; alpha += 0.1f * this._speed * Time.deltaTime)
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

	// Token: 0x0600023D RID: 573 RVA: 0x0000C8E6 File Offset: 0x0000AAE6
	private IEnumerator FadeOut(CanvasGroup _canvasGroup)
	{
		for (float alpha = 1f; alpha > 0f; alpha -= 0.1f * this._speed * Time.deltaTime)
		{
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			_canvasGroup.alpha = alpha;
			yield return null;
		}
		_canvasGroup.alpha = 0f;
		yield return null;
		yield break;
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000C8FC File Offset: 0x0000AAFC
	public void ShowEndingMessage()
	{
		base.StartCoroutine(this.CoroutineEnding());
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0000C90B File Offset: 0x0000AB0B
	private IEnumerator CoroutineEnding()
	{
		this._congratsMessage.SetActive(true);
		this._audioSource.PlayOneShot(this._soundCompleted);
		yield return new WaitForSeconds(3f);
		this._congratsMessage.SetActive(false);
		yield break;
	}

	// Token: 0x04000318 RID: 792
	[Header("UI")]
	[SerializeField]
	private GameObject _canvas;

	// Token: 0x04000319 RID: 793
	[SerializeField]
	private GameObject _objectives;

	// Token: 0x0400031A RID: 794
	[SerializeField]
	private GameObject _minimap;

	// Token: 0x0400031B RID: 795
	[SerializeField]
	private GameObject _healthStats;

	// Token: 0x0400031C RID: 796
	[SerializeField]
	private GameObject _equip;

	// Token: 0x0400031D RID: 797
	[SerializeField]
	private GameObject _brokenGlass;

	// Token: 0x0400031E RID: 798
	[SerializeField]
	private GameObject _randomStuff;

	// Token: 0x0400031F RID: 799
	[SerializeField]
	private GameObject _emptySpawn;

	// Token: 0x04000320 RID: 800
	[SerializeField]
	private GameObject _finalMessage;

	// Token: 0x04000321 RID: 801
	[SerializeField]
	private GameObject _congratsMessage;

	// Token: 0x04000322 RID: 802
	[Header("Audio")]
	[SerializeField]
	private AudioClip _soundUi;

	// Token: 0x04000323 RID: 803
	[SerializeField]
	private AudioClip _soundBreakingGlass;

	// Token: 0x04000324 RID: 804
	[SerializeField]
	private AudioClip _soundCompleted;

	// Token: 0x04000325 RID: 805
	[Header("Door")]
	[SerializeField]
	private Gate _door;

	// Token: 0x04000326 RID: 806
	[SerializeField]
	private Light _lightRed;

	// Token: 0x04000327 RID: 807
	[SerializeField]
	private Light _lightGreen;

	// Token: 0x04000328 RID: 808
	[SerializeField]
	private Renderer _rendLightGreen;

	// Token: 0x04000329 RID: 809
	[SerializeField]
	private Renderer _rendLightRed;

	// Token: 0x0400032A RID: 810
	[SerializeField]
	private Material _matLightGreen;

	// Token: 0x0400032B RID: 811
	[SerializeField]
	private Material _matLightNormal;

	// Token: 0x0400032C RID: 812
	private float _speed = 10f;

	// Token: 0x0400032D RID: 813
	private AudioSource _audioSource;
}
