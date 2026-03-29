using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200001A RID: 26
public class Credits : MonoBehaviour
{
	// Token: 0x0600008C RID: 140 RVA: 0x000051B9 File Offset: 0x000033B9
	private void Start()
	{
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000051BB File Offset: 0x000033BB
	public void FadeToCredits()
	{
		base.StartCoroutine(this.CoroutineCredits());
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000051CA File Offset: 0x000033CA
	private IEnumerator CoroutineCredits()
	{
		float alpha = 0f;
		float fadeSpeed = 0.2f;
		while (alpha < 1f)
		{
			alpha += fadeSpeed * Time.deltaTime;
			this._imageBlackFade.color = new Color(0f, 0f, 0f, alpha);
			yield return null;
		}
		GameManager.instance._sceneHandler.LoadScene(this._levelID);
		yield return null;
		yield break;
	}

	// Token: 0x040000E2 RID: 226
	[SerializeField]
	private Image _imageBlackFade;

	// Token: 0x040000E3 RID: 227
	private int _levelID = 18;
}
