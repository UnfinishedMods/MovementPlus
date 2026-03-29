using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x02000069 RID: 105
public class UIManager : MonoBehaviour
{
	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000221 RID: 545 RVA: 0x0000C47E File Offset: 0x0000A67E
	public static UIManager instance
	{
		get
		{
			return UIManager._instance;
		}
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0000C485 File Offset: 0x0000A685
	private void Awake()
	{
		if (UIManager._instance != null && UIManager._instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		UIManager._instance = this;
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0000C4B4 File Offset: 0x0000A6B4
	private void Start()
	{
		this._fadePanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
		this._loadingScreenCanvas.SetActive(false);
		this._textTestRoom.SetActive(false);
		this._textTitle.SetActive(false);
		this._textSubTitle.SetActive(false);
		this._canvasInteractPrompt.SetActive(false);
		this.canvasGroupBugs.alpha = 0f;
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000C536 File Offset: 0x0000A736
	public void FadeInInstant()
	{
		this._fadePanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 1f);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x0000C561 File Offset: 0x0000A761
	public void FadeIn(float speed)
	{
		if (this.prevFadeCoroutine != null)
		{
			base.StopCoroutine(this.prevFadeCoroutine);
		}
		this.prevFadeCoroutine = base.StartCoroutine(this.CoroutineFadeIn(speed));
	}

	// Token: 0x06000226 RID: 550 RVA: 0x0000C58A File Offset: 0x0000A78A
	private IEnumerator CoroutineFadeIn(float speed)
	{
		for (float alpha = 0f; alpha < 1f; alpha += 0.1f * speed * Time.deltaTime)
		{
			if (alpha > 1f)
			{
				alpha = 1f;
			}
			this._fadePanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, alpha);
			yield return null;
		}
		yield return null;
		yield break;
	}

	// Token: 0x06000227 RID: 551 RVA: 0x0000C5A0 File Offset: 0x0000A7A0
	public void FadeOutInstant()
	{
		this._fadePanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0000C5CB File Offset: 0x0000A7CB
	public void FadeOut(float speed)
	{
		if (this.prevFadeCoroutine != null)
		{
			base.StopCoroutine(this.prevFadeCoroutine);
		}
		this.prevFadeCoroutine = base.StartCoroutine(this.CoroutineFadeOut(speed));
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0000C5F4 File Offset: 0x0000A7F4
	private IEnumerator CoroutineFadeOut(float speed)
	{
		for (float alpha = 1f; alpha > 0f; alpha -= 0.1f * speed * Time.deltaTime)
		{
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			this._fadePanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, alpha);
			yield return null;
		}
		yield return null;
		yield break;
	}

	// Token: 0x0600022A RID: 554 RVA: 0x0000C60A File Offset: 0x0000A80A
	public void ShowLoadingScreen(bool state)
	{
		this._loadingScreenCanvas.SetActive(state);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x0000C618 File Offset: 0x0000A818
	public void LoadingScreenSpin()
	{
		this._loadingCircle.transform.Rotate(0f, 0f, 20f * Time.deltaTime);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x0000C63F File Offset: 0x0000A83F
	public void ShowTitleText(int testLevel, string textTitle, string textSubTitle)
	{
		base.StartCoroutine(this.CoroutineShowTitleText(textTitle, testLevel, textSubTitle));
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0000C651 File Offset: 0x0000A851
	private IEnumerator CoroutineShowTitleText(string textTitle, int testLevel, string textSubTitle)
	{
		TextMeshProUGUI _testRoom = this._textTestRoom.GetComponent<TextMeshProUGUI>();
		TextMeshProUGUI _title = this._textTitle.GetComponent<TextMeshProUGUI>();
		TextMeshProUGUI _subTitle = this._textSubTitle.GetComponent<TextMeshProUGUI>();
		_testRoom.color = new Color(1f, 1f, 1f, 0f);
		_title.color = new Color(1f, 1f, 1f, 0f);
		_subTitle.color = new Color(1f, 1f, 1f, 0f);
		if (testLevel > 10)
		{
			_testRoom.text = "Test room #" + testLevel.ToString();
		}
		else
		{
			_testRoom.text = "Test room #0" + testLevel.ToString();
		}
		_title.text = textTitle;
		textSubTitle = "-\"" + textSubTitle + "\"";
		_subTitle.text = textSubTitle;
		this._textTestRoom.SetActive(true);
		this._textTitle.SetActive(true);
		this._textSubTitle.SetActive(true);
		float alpha = 0f;
		while (alpha < 1f)
		{
			alpha += this._textFadeSpeed * Time.deltaTime;
			if (alpha > 1f)
			{
				alpha = 1f;
			}
			_testRoom.color = new Color(1f, 1f, 1f, alpha);
			_title.color = new Color(1f, 1f, 1f, alpha);
			_subTitle.color = new Color(1f, 1f, 1f, alpha);
			yield return new WaitForEndOfFrame();
		}
		Debug.Log("Wait");
		yield return new WaitForSeconds(3f);
		Debug.Log("WaitEnd");
		while (alpha > 0f)
		{
			alpha -= this._textFadeSpeed * Time.deltaTime;
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			_testRoom.color = new Color(1f, 1f, 1f, alpha);
			_title.color = new Color(1f, 1f, 1f, alpha);
			_subTitle.color = new Color(1f, 1f, 1f, alpha);
			yield return new WaitForEndOfFrame();
		}
		this._textTestRoom.SetActive(false);
		this._textTitle.SetActive(false);
		this._textSubTitle.SetActive(false);
		yield return null;
		yield break;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0000C675 File Offset: 0x0000A875
	public void ShowInteractPrompt()
	{
		if (this._interactPromptToggled)
		{
			return;
		}
		this._canvasInteractPrompt.SetActive(true);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0000C68C File Offset: 0x0000A88C
	public void HideInteractPrompt()
	{
		if (this._interactPromptToggled)
		{
			return;
		}
		this._canvasInteractPrompt.SetActive(false);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x0000C6A3 File Offset: 0x0000A8A3
	public void ToggleLockInteractPrompt(bool _state)
	{
		this._interactPromptToggled = _state;
		if (_state)
		{
			this._canvasInteractPrompt.SetActive(false);
		}
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000C6BB File Offset: 0x0000A8BB
	public void ShowBugsAmount()
	{
		base.StartCoroutine(this.ShowBugAmountOverlay());
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000C6CA File Offset: 0x0000A8CA
	private IEnumerator ShowBugAmountOverlay()
	{
		this.UpdateBugsAmount();
		float alpha = 0f;
		while (alpha < 1f)
		{
			alpha += this._textFadeSpeed * Time.deltaTime;
			if (alpha > 1f)
			{
				alpha = 1f;
			}
			this.canvasGroupBugs.alpha = alpha;
			yield return new WaitForEndOfFrame();
		}
		Debug.Log("Wait");
		yield return new WaitForSeconds(3f);
		Debug.Log("WaitEnd");
		while (alpha > 0f)
		{
			alpha -= this._textFadeSpeed * Time.deltaTime;
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			this.canvasGroupBugs.alpha = alpha;
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000C6DC File Offset: 0x0000A8DC
	private void UpdateBugsAmount()
	{
		if (SceneManager.GetActiveScene().buildIndex <= 2)
		{
			return;
		}
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		int num = 0;
		if (this._playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundFirst)
		{
			num++;
		}
		if (this._playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundSecond)
		{
			num++;
		}
		if (this._playerData.levels[GameManager.instance.GetLevelNumber()].bugFoundThird)
		{
			num++;
		}
		Debug.Log(num);
		this.textBugs.text = num.ToString() + "/3";
	}

	// Token: 0x0400030A RID: 778
	[SerializeField]
	private GameObject _fadePanel;

	// Token: 0x0400030B RID: 779
	[SerializeField]
	private GameObject _loadingScreenCanvas;

	// Token: 0x0400030C RID: 780
	[SerializeField]
	private GameObject _loadingCircle;

	// Token: 0x0400030D RID: 781
	[SerializeField]
	private GameObject _textTestRoom;

	// Token: 0x0400030E RID: 782
	[SerializeField]
	private GameObject _textTitle;

	// Token: 0x0400030F RID: 783
	[SerializeField]
	private GameObject _textSubTitle;

	// Token: 0x04000310 RID: 784
	[SerializeField]
	private GameObject _canvasInteractPrompt;

	// Token: 0x04000311 RID: 785
	[SerializeField]
	private TextMeshProUGUI textBugs;

	// Token: 0x04000312 RID: 786
	[SerializeField]
	private CanvasGroup canvasGroupBugs;

	// Token: 0x04000313 RID: 787
	private Coroutine prevFadeCoroutine;

	// Token: 0x04000314 RID: 788
	private float _textFadeSpeed = 1f;

	// Token: 0x04000315 RID: 789
	private bool _interactPromptToggled;

	// Token: 0x04000316 RID: 790
	private PlayerData _playerData;

	// Token: 0x04000317 RID: 791
	private static UIManager _instance;
}
