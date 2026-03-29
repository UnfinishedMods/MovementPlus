using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000059 RID: 89
public class ShowControls : MonoBehaviour
{
	// Token: 0x060001E3 RID: 483 RVA: 0x0000B96F File Offset: 0x00009B6F
	private void Start()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
		this._canvasGroup = this._canvas.GetComponent<CanvasGroup>();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000B98E File Offset: 0x00009B8E
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this._canvas.SetActive(true);
			base.StartCoroutine(this.FadeIn());
		}
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000B9BB File Offset: 0x00009BBB
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			base.StartCoroutine(this.FadeOut());
		}
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000B9DC File Offset: 0x00009BDC
	private IEnumerator FadeIn()
	{
		for (float alpha = 0f; alpha < 1f; alpha += 0.1f * this._speed * Time.deltaTime)
		{
			if (alpha > 1f)
			{
				alpha = 1f;
			}
			this._canvasGroup.alpha = alpha;
			yield return null;
		}
		this._canvasGroup.alpha = 1f;
		yield return null;
		yield break;
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000B9EB File Offset: 0x00009BEB
	private IEnumerator FadeOut()
	{
		for (float alpha = 1f; alpha > 0f; alpha -= 0.1f * this._speed * Time.deltaTime)
		{
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			this._canvasGroup.alpha = alpha;
			yield return null;
		}
		this._canvasGroup.alpha = 0f;
		yield return null;
		yield break;
	}

	// Token: 0x040002C9 RID: 713
	[SerializeField]
	private GameObject _canvas;

	// Token: 0x040002CA RID: 714
	private CanvasGroup _canvasGroup;

	// Token: 0x040002CB RID: 715
	private float _speed = 4f;
}
