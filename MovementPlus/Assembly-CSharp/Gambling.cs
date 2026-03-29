using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200002B RID: 43
public class Gambling : MonoBehaviour
{
	// Token: 0x060000DB RID: 219 RVA: 0x00005DE4 File Offset: 0x00003FE4
	private void Start()
	{
		this._textMoneyAmount.text = this._money.ToString() + "$";
		this._audioSource = base.GetComponent<AudioSource>();
		this._textMoneyInfo.text = "";
		this._firstImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
		this._secondImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
		this._thirdImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00005E8D File Offset: 0x0000408D
	private void Update()
	{
		if (Input.GetButtonDown("Cancel") && this._isGamblingMenuOpen)
		{
			this.CloseGamblingUI();
		}
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00005EAC File Offset: 0x000040AC
	public void AddMoney(int amount)
	{
		this._money += amount * this._moneyMultiplier;
		this._textMoneyAmount.text = this._money.ToString() + "$";
		this._audioSource.pitch = Random.Range(0.8f, 1.2f);
		this._audioSource.PlayOneShot(this._coinDropSound);
		if (this._previousCoroutine != null)
		{
			base.StopCoroutine(this._previousCoroutine);
		}
		if (this._money >= 5000 && !this._achiCasinoAchived)
		{
			GameManager.instance.GetComponent<AchievementManager>().UnlockCasino();
			this._achiCasinoAchived = true;
		}
		this._previousCoroutine = base.StartCoroutine(this.CoroutineMoneyGained("+" + (amount * this._moneyMultiplier).ToString()));
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00005F84 File Offset: 0x00004184
	public bool TryToRemoveMoney(int amount)
	{
		if (amount <= this._money)
		{
			this._money -= amount;
			this._textMoneyAmount.text = this._money.ToString() + "$";
			if (this._previousCoroutine != null)
			{
				base.StopCoroutine(this._previousCoroutine);
			}
			this._previousCoroutine = base.StartCoroutine(this.CoroutineMoneyGained("<color=red>-" + amount.ToString() + "</color>"));
			return true;
		}
		if (this._previousCoroutine != null)
		{
			base.StopCoroutine(this._previousCoroutine);
		}
		this._previousCoroutine = base.StartCoroutine(this.CoroutineMoneyGained("Not enough!"));
		return false;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00006034 File Offset: 0x00004234
	public void RemoveMoney(int amount)
	{
		this._money += amount;
		if (this._money < 0)
		{
			this._money = 0;
		}
		this._textMoneyAmount.text = this._money.ToString() + "$";
		if (this._previousCoroutine != null)
		{
			base.StopCoroutine(this._previousCoroutine);
		}
		this._previousCoroutine = base.StartCoroutine(this.CoroutineMoneyGained("<color=red>" + amount.ToString() + "</color>"));
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000060BB File Offset: 0x000042BB
	private IEnumerator CoroutineMoneyGained(string textToShow)
	{
		this._textMoneyInfo.alpha = 1f;
		this._textMoneyInfo.gameObject.transform.localScale = Vector3.one;
		this._textMoneyInfo.text = textToShow;
		while (this._textMoneyInfo.alpha > 0.01f)
		{
			this._textMoneyInfo.alpha = Mathf.Clamp01(this._textMoneyInfo.alpha - Time.deltaTime / 2f);
			this._textMoneyInfo.gameObject.transform.localScale -= Vector3.one * Time.deltaTime / 2f;
			yield return null;
		}
		this._textMoneyInfo.alpha = 0f;
		yield break;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x000060D1 File Offset: 0x000042D1
	public void BuyFirstDoor()
	{
		if (this.TryToRemoveMoney(30))
		{
			this._firstGate.OpenGate();
			this._textFirstButton.text = "-";
			this._firstGateButton.SetActive(false);
		}
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00006104 File Offset: 0x00004304
	public void BuySecondDoor()
	{
		if (this.TryToRemoveMoney(100))
		{
			this._secondGate.OpenGate();
			this._textSecondButton.text = "-";
			this._secondGateButton.SetActive(false);
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00006137 File Offset: 0x00004337
	public void BuyFinalDoor()
	{
		if (this.TryToRemoveMoney(2500))
		{
			this._finalGate.OpenGate();
			this._textFinalButton.text = "-";
			this._finalGateButton.SetActive(false);
		}
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x0000616D File Offset: 0x0000436D
	public void BuyVaultDoor()
	{
		if (this.TryToRemoveMoney(2000))
		{
			this._vaultGate.SetBool("Open", true);
			this._textvaultButton.text = "-";
			this._vaultGateButton.SetActive(false);
		}
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x000061AC File Offset: 0x000043AC
	public void OpenGamblingUI()
	{
		this._isGamblingMenuOpen = true;
		this._gamblingPanel.SetActive(true);
		this._gamblingButton.SetActive(false);
		this._payButton.interactable = true;
		this._firstTextSlot.text = "-";
		this._secondTextSlot.text = "-";
		this._thirdTextSlot.text = "-";
		this._firstImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
		this._secondImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
		this._thirdImageSlot.sprite = this._imageGambling[Random.Range(0, this._imageGambling.Length)];
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000062A0 File Offset: 0x000044A0
	public void RollGambling()
	{
		if (this.TryToRemoveMoney(10))
		{
			this._gamblingButton.SetActive(false);
			base.StartCoroutine(this.GamblingAnimation());
		}
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x000062C5 File Offset: 0x000044C5
	private IEnumerator GamblingAnimation()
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
			this._audioSourceGambling.PlayOneShot(this._soundRolling);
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
		int num5 = this._gamblingCashPrize[num2] + this._gamblingCashPrize[num3] + this._gamblingCashPrize[num4];
		if (num5 < 0)
		{
			this.RemoveMoney(num5);
			this._audioSourceGambling.PlayOneShot(this._soundLose);
		}
		else
		{
			this.AddMoney(num5);
			this._audioSourceGambling.PlayOneShot(this._soundWin);
		}
		this._gamblingButton.SetActive(true);
		yield break;
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x000062D4 File Offset: 0x000044D4
	public void CloseGamblingUI()
	{
		this._isGamblingMenuOpen = false;
		this._gamblingPanel.SetActive(false);
		this._gamblingButton.SetActive(true);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x0000632C File Offset: 0x0000452C
	public void BuySeasonPass()
	{
		if (this.TryToRemoveMoney(200))
		{
			this._moneyMultiplier = 2;
			this._seasonPassButton.SetActive(false);
			this._textSeasonPass.text = "-";
		}
	}

	// Token: 0x060000EA RID: 234 RVA: 0x0000635E File Offset: 0x0000455E
	public void BuyRoulette()
	{
		if (this.TryToRemoveMoney(20))
		{
			base.StartCoroutine(this.CoroutineSpinRoulette());
		}
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00006377 File Offset: 0x00004577
	private IEnumerator CoroutineSpinRoulette()
	{
		this._buttonRoulette.SetActive(false);
		float timeCounter = 0.01f;
		float timeRolling = Random.Range(2f, 3f);
		float angleAdded = 0f;
		while (timeCounter < timeRolling)
		{
			this._roulette.transform.eulerAngles += new Vector3(0f, 0f, Time.deltaTime * 400f * 1f / timeCounter);
			angleAdded += Time.deltaTime * 400f * 2f / timeCounter;
			timeCounter += Time.deltaTime;
			if (angleAdded > 30f)
			{
				this._audioSourceRoulette.PlayOneShot(this._soundRoulette);
				angleAdded = 0f;
			}
			yield return null;
		}
		int num = (int)this._roulette.transform.eulerAngles.z / 30 + 1;
		if (this._roulettePrizes[num - 1] > 0)
		{
			this.AddMoney(this._roulettePrizes[num - 1]);
		}
		else
		{
			this.RemoveMoney(this._roulettePrizes[num - 1]);
		}
		this._buttonRoulette.SetActive(true);
		yield break;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00006386 File Offset: 0x00004586
	public void BuyLootBox()
	{
		if (this.TryToRemoveMoney(50))
		{
			base.StartCoroutine(this.CoroutineLootBox());
		}
	}

	// Token: 0x060000ED RID: 237 RVA: 0x0000639F File Offset: 0x0000459F
	private IEnumerator CoroutineLootBox()
	{
		this._buttonLootBox.SetActive(false);
		this._animLootBox.SetTrigger("open");
		int index = Random.Range(0, this._listLootObject.Length);
		for (int j = 0; j < this._listLootObject.Length; j++)
		{
			this._listLootObject[j].SetActive(false);
		}
		int previousId = 0;
		int num;
		for (int i = 0; i < 12; i = num + 1)
		{
			int random = Random.Range(0, this._listLootObject.Length);
			if (previousId == random)
			{
				num = random;
				random = num - 1;
				if (random < 0)
				{
					random = this._listLootObject.Length - 1;
				}
			}
			previousId = random;
			this._listLootObject[random].SetActive(true);
			yield return new WaitForSeconds(0.2f);
			this._listLootObject[random].SetActive(false);
			this._audioSourceLootBox.PlayOneShot(this._soundRolling);
			num = i;
		}
		this._listLootObject[index].SetActive(true);
		if (this._listPrizeAmount[index] > 0)
		{
			this.AddMoney(this._listPrizeAmount[index]);
			this._audioSourceLootBox.PlayOneShot(this._soundWin);
			this._particuleLoot.Play();
		}
		else
		{
			this.RemoveMoney(this._listPrizeAmount[index]);
			this._audioSourceLootBox.PlayOneShot(this._soundLose);
		}
		this._buttonLootBox.SetActive(true);
		yield return null;
		yield break;
	}

	// Token: 0x0400013C RID: 316
	[SerializeField]
	private TextMeshProUGUI _textMoneyAmount;

	// Token: 0x0400013D RID: 317
	[SerializeField]
	private TextMeshProUGUI _textMoneyInfo;

	// Token: 0x0400013E RID: 318
	[SerializeField]
	private AudioClip _coinDropSound;

	// Token: 0x0400013F RID: 319
	[Header("First door")]
	[SerializeField]
	private Gate _firstGate;

	// Token: 0x04000140 RID: 320
	[SerializeField]
	private GameObject _firstGateButton;

	// Token: 0x04000141 RID: 321
	[SerializeField]
	private TextMeshPro _textFirstButton;

	// Token: 0x04000142 RID: 322
	[Header("Second door")]
	[SerializeField]
	private Gate _secondGate;

	// Token: 0x04000143 RID: 323
	[SerializeField]
	private GameObject _secondGateButton;

	// Token: 0x04000144 RID: 324
	[SerializeField]
	private TextMeshPro _textSecondButton;

	// Token: 0x04000145 RID: 325
	[Header("Final door")]
	[SerializeField]
	private Gate _finalGate;

	// Token: 0x04000146 RID: 326
	[SerializeField]
	private GameObject _finalGateButton;

	// Token: 0x04000147 RID: 327
	[SerializeField]
	private TextMeshPro _textFinalButton;

	// Token: 0x04000148 RID: 328
	[Header("Vault door")]
	[SerializeField]
	private Animator _vaultGate;

	// Token: 0x04000149 RID: 329
	[SerializeField]
	private GameObject _vaultGateButton;

	// Token: 0x0400014A RID: 330
	[SerializeField]
	private TextMeshPro _textvaultButton;

	// Token: 0x0400014B RID: 331
	[Header("Season pass")]
	[SerializeField]
	private GameObject _seasonPassButton;

	// Token: 0x0400014C RID: 332
	[SerializeField]
	private TextMeshPro _textSeasonPass;

	// Token: 0x0400014D RID: 333
	[Header("Gambling machine")]
	[SerializeField]
	private GameObject _gamblingPanel;

	// Token: 0x0400014E RID: 334
	[SerializeField]
	private GameObject _gamblingButton;

	// Token: 0x0400014F RID: 335
	[SerializeField]
	private Button _payButton;

	// Token: 0x04000150 RID: 336
	[SerializeField]
	private Image _firstImageSlot;

	// Token: 0x04000151 RID: 337
	[SerializeField]
	private Image _secondImageSlot;

	// Token: 0x04000152 RID: 338
	[SerializeField]
	private Image _thirdImageSlot;

	// Token: 0x04000153 RID: 339
	[SerializeField]
	private TextMeshProUGUI _firstTextSlot;

	// Token: 0x04000154 RID: 340
	[SerializeField]
	private TextMeshProUGUI _secondTextSlot;

	// Token: 0x04000155 RID: 341
	[SerializeField]
	private TextMeshProUGUI _thirdTextSlot;

	// Token: 0x04000156 RID: 342
	[SerializeField]
	private int[] _gamblingCashPrize;

	// Token: 0x04000157 RID: 343
	[SerializeField]
	private Sprite[] _imageGambling;

	// Token: 0x04000158 RID: 344
	[SerializeField]
	private AudioSource _audioSourceGambling;

	// Token: 0x04000159 RID: 345
	[SerializeField]
	private AudioClip _soundWin;

	// Token: 0x0400015A RID: 346
	[SerializeField]
	private AudioClip _soundLose;

	// Token: 0x0400015B RID: 347
	[SerializeField]
	private AudioClip _soundRolling;

	// Token: 0x0400015C RID: 348
	[Header("Roulette")]
	[SerializeField]
	private GameObject _roulette;

	// Token: 0x0400015D RID: 349
	[SerializeField]
	private GameObject _buttonRoulette;

	// Token: 0x0400015E RID: 350
	[SerializeField]
	private int[] _roulettePrizes;

	// Token: 0x0400015F RID: 351
	[SerializeField]
	private AudioClip _soundRoulette;

	// Token: 0x04000160 RID: 352
	[SerializeField]
	private AudioSource _audioSourceRoulette;

	// Token: 0x04000161 RID: 353
	[Header("LootBox")]
	[SerializeField]
	private Animator _animLootBox;

	// Token: 0x04000162 RID: 354
	[SerializeField]
	private GameObject _buttonLootBox;

	// Token: 0x04000163 RID: 355
	[SerializeField]
	private ParticleSystem _particuleLoot;

	// Token: 0x04000164 RID: 356
	[SerializeField]
	private GameObject[] _listLootObject;

	// Token: 0x04000165 RID: 357
	[SerializeField]
	private int[] _listPrizeAmount;

	// Token: 0x04000166 RID: 358
	[SerializeField]
	private AudioSource _audioSourceLootBox;

	// Token: 0x04000167 RID: 359
	private int _money;

	// Token: 0x04000168 RID: 360
	private int _moneyMultiplier = 1;

	// Token: 0x04000169 RID: 361
	private Coroutine _previousCoroutine;

	// Token: 0x0400016A RID: 362
	private AudioSource _audioSource;

	// Token: 0x0400016B RID: 363
	private bool _isGamblingMenuOpen;

	// Token: 0x0400016C RID: 364
	private bool _achiCasinoAchived;
}
