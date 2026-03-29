using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x0200001B RID: 27
public class CreditsRoll : MonoBehaviour
{
	// Token: 0x06000090 RID: 144 RVA: 0x000051E9 File Offset: 0x000033E9
	private void Start()
	{
		SpeedrunningStats.isRunning = 3;
		base.StartCoroutine(this.FadeOutCoroutine());
	}

	// Token: 0x06000091 RID: 145 RVA: 0x000051FE File Offset: 0x000033FE
	private void Update()
	{
		if (this.continueActive && Input.anyKeyDown)
		{
			base.StartCoroutine(this.FadeToMainMenu());
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000521C File Offset: 0x0000341C
	private IEnumerator FadeOutCoroutine()
	{
		float alpha = 1f;
		float fadeSpeed = 0.3f;
		while (alpha > 0f)
		{
			alpha -= fadeSpeed * Time.deltaTime;
			this._imageBlackFade.color = new Color(0f, 0f, 0f, alpha);
			yield return null;
		}
		yield return new WaitForSeconds(2f);
		this._animCreditsText.SetTrigger("start");
		yield break;
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0000522B File Offset: 0x0000342B
	public void ToggleContinueActive()
	{
		this.continueActive = true;
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00005234 File Offset: 0x00003434
	private IEnumerator FadeToMainMenu()
	{
		float alpha = 0f;
		float fadeSpeed = 0.3f;
		while (alpha < 1f)
		{
			alpha += fadeSpeed * Time.deltaTime;
			this._fadeEnding.color = new Color(0f, 0f, 0f, alpha);
			yield return null;
		}
		SceneManager.LoadScene(0);
		yield break;
	}

	// Token: 0x040000E4 RID: 228
	[SerializeField]
	private Animator _animCreditsText;

	// Token: 0x040000E5 RID: 229
	[SerializeField]
	private Image _imageBlackFade;

	// Token: 0x040000E6 RID: 230
	[SerializeField]
	private Image _fadeEnding;

	// Token: 0x040000E7 RID: 231
	private bool continueActive;
}
