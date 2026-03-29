using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200002C RID: 44
public class GamblingMachine : MonoBehaviour
{
	// Token: 0x060000EF RID: 239 RVA: 0x000063BD File Offset: 0x000045BD
	private void Start()
	{
		base.StartCoroutine(this.GamblingAnimation());
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x000063CC File Offset: 0x000045CC
	private IEnumerator GamblingAnimation()
	{
		for (;;)
		{
			this._firstTextSlot.text = "-";
			this._secondTextSlot.text = "-";
			this._thirdTextSlot.text = "-";
			int num;
			for (int i = 0; i < 10; i = num + 1)
			{
				this._firstImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
				this._secondImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
				this._thirdImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
				this._audioSource.PlayOneShot(this._soundRolling);
				yield return new WaitForSeconds(0.2f);
				num = i;
			}
			int num2 = Random.Range(0, this._imageGambling.Length);
			int num3 = Random.Range(0, this._imageGambling.Length);
			int num4 = Random.Range(0, this._imageGambling.Length);
			this._firstImageSlot.sprite = this._imageGambling[num2];
			this._secondImageSlot.sprite = this._imageGambling[num3];
			this._thirdImageSlot.sprite = this._imageGambling[num4];
			this._firstTextSlot.text = this._gamblingCashPrize[num2].ToString() + "$";
			this._secondTextSlot.text = this._gamblingCashPrize[num3].ToString() + "$";
			this._thirdTextSlot.text = this._gamblingCashPrize[num4].ToString() + "$";
			this._audioSource.PlayOneShot(this._soundWin);
			yield return new WaitForSeconds(Random.Range(2f, 4f));
		}
		yield break;
	}

	// Token: 0x0400016D RID: 365
	[SerializeField]
	private Image _firstImageSlot;

	// Token: 0x0400016E RID: 366
	[SerializeField]
	private Image _secondImageSlot;

	// Token: 0x0400016F RID: 367
	[SerializeField]
	private Image _thirdImageSlot;

	// Token: 0x04000170 RID: 368
	[SerializeField]
	private TextMeshProUGUI _firstTextSlot;

	// Token: 0x04000171 RID: 369
	[SerializeField]
	private TextMeshProUGUI _secondTextSlot;

	// Token: 0x04000172 RID: 370
	[SerializeField]
	private TextMeshProUGUI _thirdTextSlot;

	// Token: 0x04000173 RID: 371
	[SerializeField]
	private int[] _gamblingCashPrize;

	// Token: 0x04000174 RID: 372
	[SerializeField]
	private Sprite[] _imageGambling;

	// Token: 0x04000175 RID: 373
	[SerializeField]
	private AudioSource _audioSource;

	// Token: 0x04000176 RID: 374
	[SerializeField]
	private AudioClip _soundWin;

	// Token: 0x04000177 RID: 375
	[SerializeField]
	private AudioClip _soundRolling;
}
