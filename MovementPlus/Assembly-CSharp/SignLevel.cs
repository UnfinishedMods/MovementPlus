using System;
using TMPro;
using UnityEngine;

// Token: 0x0200005A RID: 90
public class SignLevel : MonoBehaviour
{
	// Token: 0x060001E9 RID: 489 RVA: 0x0000BA10 File Offset: 0x00009C10
	private void Start()
	{
		this._textLevelName.text = GameManager.instance.GetLevelName();
		if (GameManager.instance.GetLevelNumber() <= 9)
		{
			this._textLevelNumber.text = "0" + GameManager.instance.GetLevelNumber().ToString();
		}
		else
		{
			this._textLevelNumber.text = GameManager.instance.GetLevelNumber().ToString();
		}
		this._rendSprite.sprite = this._warningStickfigure;
	}

	// Token: 0x040002CC RID: 716
	[SerializeField]
	private Sprite _warningStickfigure;

	// Token: 0x040002CD RID: 717
	[SerializeField]
	private SpriteRenderer _rendSprite;

	// Token: 0x040002CE RID: 718
	[SerializeField]
	private TextMeshPro _textLevelNumber;

	// Token: 0x040002CF RID: 719
	[SerializeField]
	private TextMeshPro _textLevelName;
}
