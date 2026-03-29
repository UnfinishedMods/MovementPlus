using System;
using TMPro;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class LobbyStore : MonoBehaviour
{
	// Token: 0x06000156 RID: 342 RVA: 0x00007E2C File Offset: 0x0000602C
	private void Start()
	{
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		this._audioSource = base.GetComponent<AudioSource>();
		this._canvasStore.SetActive(false);
		this.CalculateBugsFound();
		if (this._bugsFound >= this._costDoubleJump)
		{
			this._buttonBuyDoubleJump.SetActive(false);
			this._buttonEquipDoubleJump.SetActive(true);
			if (this._playerData.doubleJumpEquiped)
			{
				this._textEquipDoubleJump.text = "Unequip";
			}
			else
			{
				this._textEquipDoubleJump.text = "Equip";
			}
		}
		else
		{
			this._buttonBuyDoubleJump.SetActive(true);
			this._buttonEquipDoubleJump.SetActive(false);
		}
		if (this._bugsFound >= this._costClownShoes)
		{
			this._buttonBuyClownShoes.SetActive(false);
			this._buttonEquipClownShoes.SetActive(true);
			if (this._playerData.clownShoesEquiped)
			{
				this._textEquipClownShoes.text = "Unequip";
			}
			else
			{
				this._textEquipClownShoes.text = "Equip";
			}
		}
		else
		{
			this._buttonBuyClownShoes.SetActive(true);
			this._buttonEquipClownShoes.SetActive(false);
		}
		if (this._bugsFound >= this._costVisualEffects)
		{
			this._buttonBuyVisualEffect.SetActive(false);
			this._buttonEquipVisualEffect.SetActive(true);
			if (this._playerData.visualEffectEquiped)
			{
				this._textEquipVisualEffect.text = "Unequip";
			}
			else
			{
				this._textEquipVisualEffect.text = "Equip";
			}
		}
		else
		{
			this._buttonBuyVisualEffect.SetActive(true);
			this._buttonEquipVisualEffect.SetActive(false);
		}
		if (this._bugsFound < this._costGrapplingHook)
		{
			this._buttonBuyGraplingHook.SetActive(true);
			this._buttonEquipGraplingHook.SetActive(false);
			return;
		}
		this._buttonBuyGraplingHook.SetActive(false);
		this._buttonEquipGraplingHook.SetActive(true);
		if (this._playerData.graplingHoonkEquiped)
		{
			this._textEquipGraplingHook.text = "Unequip";
			return;
		}
		this._textEquipGraplingHook.text = "Equip";
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000801C File Offset: 0x0000621C
	private void Update()
	{
		if (this._isUiOpen && Input.GetButton("Cancel"))
		{
			this.CloseStoreUI();
		}
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00008038 File Offset: 0x00006238
	public void OpenStoreUI()
	{
		this._canvasStore.SetActive(true);
		this._isUiOpen = true;
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		if (this._pauseMenu.GetIsPauseMenuOpen())
		{
			this._pauseMenu.ClosePauseMenu();
		}
		this._pauseMenu.SetCanOpenMenu(false);
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		this._interactbleButton.SetActive(false);
		this._audioSource.PlayOneShot(this._uiOpenSound);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x000080C8 File Offset: 0x000062C8
	public void CloseStoreUI()
	{
		this._canvasStore.SetActive(false);
		this._isUiOpen = false;
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this._audioSource.PlayOneShot(this._uiCloseSound);
		this._interactbleButton.SetActive(true);
		this._pauseMenu.SetCanOpenMenu(true);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00008140 File Offset: 0x00006340
	public void CalculateBugsFound()
	{
		this._bugsFound = 0;
		for (int i = 1; i < 16; i++)
		{
			this._bugsFound += (this._playerData.levels[i].bugFoundFirst ? 1 : 0);
			this._bugsFound += (this._playerData.levels[i].bugFoundSecond ? 1 : 0);
			this._bugsFound += (this._playerData.levels[i].bugFoundThird ? 1 : 0);
		}
		this._textBugsFound.text = this._bugsFound.ToString();
	}

	// Token: 0x0600015B RID: 347 RVA: 0x000081E8 File Offset: 0x000063E8
	public void CalculateWallet()
	{
		this._bugsFound = 0;
		this._bugsTotal = 0;
		this._bugsSpent = 0;
		this._bugsAvailable = 0;
		for (int i = 1; i < 11; i++)
		{
			this._bugsFound += (this._playerData.levels[i].bugFoundFirst ? 1 : 0);
			this._bugsFound += (this._playerData.levels[i].bugFoundSecond ? 1 : 0);
			this._bugsFound += (this._playerData.levels[i].bugFoundThird ? 1 : 0);
			this._bugsTotal += 3;
		}
		this._bugsSpent += (this._playerData.doubleJumpBought ? this._costDoubleJump : 0);
		this._bugsSpent += (this._playerData.clownShoesBought ? this._costClownShoes : 0);
		this._bugsAvailable = this._bugsFound - this._bugsSpent;
		this._textBugsFound.text = this._bugsAvailable.ToString();
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00008310 File Offset: 0x00006510
	public void BuyDoubleJump()
	{
		if (this._bugsFound < this._costDoubleJump)
		{
			return;
		}
		if (!this._playerData.doubleJumpBought)
		{
			this._playerData = SaveData.LoadPlayerDataFromJSON();
			this._playerData.doubleJumpBought = true;
			this._playerData.doubleJumpEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._buttonBuyDoubleJump.SetActive(false);
			this._buttonEquipDoubleJump.SetActive(true);
			this._textEquipDoubleJump.text = "Unequip";
		}
		else
		{
			this._buttonBuyDoubleJump.SetActive(false);
			this._buttonEquipDoubleJump.SetActive(true);
		}
		this.EquipingStuff();
	}

	// Token: 0x0600015D RID: 349 RVA: 0x000083B0 File Offset: 0x000065B0
	public void ToggleDoubleJump()
	{
		if (this._playerData.doubleJumpEquiped)
		{
			this._playerData.doubleJumpEquiped = false;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipDoubleJump.text = "Equip";
		}
		else
		{
			this._playerData.doubleJumpEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipDoubleJump.text = "Unequip";
		}
		this.EquipingStuff();
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00008420 File Offset: 0x00006620
	public void BuyClownShoes()
	{
		if (this._bugsFound < this._costClownShoes)
		{
			return;
		}
		if (!this._playerData.clownShoesBought)
		{
			this._playerData = SaveData.LoadPlayerDataFromJSON();
			this._playerData.clownShoesBought = true;
			this._playerData.clownShoesEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._buttonBuyClownShoes.SetActive(false);
			this._buttonEquipClownShoes.SetActive(true);
			this._textEquipClownShoes.text = "Unequip";
		}
		else
		{
			this._buttonBuyClownShoes.SetActive(false);
			this._buttonEquipClownShoes.SetActive(true);
		}
		this.EquipingStuff();
	}

	// Token: 0x0600015F RID: 351 RVA: 0x000084C0 File Offset: 0x000066C0
	public void ToggleClownShoes()
	{
		if (this._playerData.clownShoesEquiped)
		{
			this._playerData.clownShoesEquiped = false;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipClownShoes.text = "Equip";
		}
		else
		{
			this._playerData.clownShoesEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipClownShoes.text = "Unequip";
		}
		this.EquipingStuff();
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00008530 File Offset: 0x00006730
	public void BuyVisualStuff()
	{
		if (this._bugsFound < this._costVisualEffects)
		{
			return;
		}
		if (!this._playerData.visualEffectBought)
		{
			this._playerData = SaveData.LoadPlayerDataFromJSON();
			this._playerData.visualEffectBought = true;
			this._playerData.visualEffectEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._buttonBuyVisualEffect.SetActive(false);
			this._buttonEquipVisualEffect.SetActive(true);
			this._textEquipVisualEffect.text = "Unequip";
		}
		else
		{
			this._buttonBuyVisualEffect.SetActive(false);
			this._buttonEquipVisualEffect.SetActive(true);
		}
		this.EquipingStuff();
	}

	// Token: 0x06000161 RID: 353 RVA: 0x000085D0 File Offset: 0x000067D0
	public void ToggleVisualStuff()
	{
		if (this._playerData.visualEffectEquiped)
		{
			this._playerData.visualEffectEquiped = false;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipVisualEffect.text = "Equip";
		}
		else
		{
			this._playerData.visualEffectEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipVisualEffect.text = "Unequip";
		}
		this.EquipingStuff();
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00008640 File Offset: 0x00006840
	public void BuyGrapplingHook()
	{
		if (this._bugsFound < this._costGrapplingHook)
		{
			return;
		}
		if (!this._playerData.graplingHookBought)
		{
			this._playerData = SaveData.LoadPlayerDataFromJSON();
			this._playerData.graplingHookBought = true;
			this._playerData.graplingHoonkEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._buttonBuyGraplingHook.SetActive(false);
			this._buttonEquipGraplingHook.SetActive(true);
			this._textEquipGraplingHook.text = "Unequip";
		}
		else
		{
			this._buttonBuyGraplingHook.SetActive(false);
			this._buttonEquipGraplingHook.SetActive(true);
		}
		this.EquipingStuff();
	}

	// Token: 0x06000163 RID: 355 RVA: 0x000086E0 File Offset: 0x000068E0
	public void ToggleGrapplingHook()
	{
		if (this._playerData.graplingHoonkEquiped)
		{
			this._playerData.graplingHoonkEquiped = false;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipGraplingHook.text = "Equip";
		}
		else
		{
			this._playerData.graplingHoonkEquiped = true;
			SaveData.SavePlayerDataToJSON(this._playerData);
			this._textEquipGraplingHook.text = "Unequip";
		}
		this.EquipingStuff();
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00008750 File Offset: 0x00006950
	public void EquipingStuff()
	{
		this._audioSource.PlayOneShot(this._uiEquip);
		this._firstPersonController.ReloadSettings();
		GameManager.instance.GetComponent<ProfileVisualEffect>().UpdateVisualProfile();
	}

	// Token: 0x04000216 RID: 534
	[Header("To assign")]
	[SerializeField]
	private GameObject _interactbleButton;

	// Token: 0x04000217 RID: 535
	[SerializeField]
	private PauseMenu _pauseMenu;

	// Token: 0x04000218 RID: 536
	[SerializeField]
	private FirstPersonController _firstPersonController;

	// Token: 0x04000219 RID: 537
	[Header("Buttons to assign")]
	[SerializeField]
	private GameObject _canvasStore;

	// Token: 0x0400021A RID: 538
	[SerializeField]
	private TextMeshProUGUI _textBugsFound;

	// Token: 0x0400021B RID: 539
	[Header("Items")]
	[SerializeField]
	private GameObject _buttonBuyDoubleJump;

	// Token: 0x0400021C RID: 540
	[SerializeField]
	private GameObject _buttonEquipDoubleJump;

	// Token: 0x0400021D RID: 541
	[SerializeField]
	private TextMeshProUGUI _textEquipDoubleJump;

	// Token: 0x0400021E RID: 542
	[SerializeField]
	private GameObject _buttonBuyClownShoes;

	// Token: 0x0400021F RID: 543
	[SerializeField]
	private GameObject _buttonEquipClownShoes;

	// Token: 0x04000220 RID: 544
	[SerializeField]
	private TextMeshProUGUI _textEquipClownShoes;

	// Token: 0x04000221 RID: 545
	[SerializeField]
	private GameObject _buttonBuyVisualEffect;

	// Token: 0x04000222 RID: 546
	[SerializeField]
	private GameObject _buttonEquipVisualEffect;

	// Token: 0x04000223 RID: 547
	[SerializeField]
	private TextMeshProUGUI _textEquipVisualEffect;

	// Token: 0x04000224 RID: 548
	[SerializeField]
	private GameObject _buttonBuyGraplingHook;

	// Token: 0x04000225 RID: 549
	[SerializeField]
	private GameObject _buttonEquipGraplingHook;

	// Token: 0x04000226 RID: 550
	[SerializeField]
	private TextMeshProUGUI _textEquipGraplingHook;

	// Token: 0x04000227 RID: 551
	[Header("Sounds")]
	[SerializeField]
	private AudioClip _uiCloseSound;

	// Token: 0x04000228 RID: 552
	[SerializeField]
	private AudioClip _uiOpenSound;

	// Token: 0x04000229 RID: 553
	[SerializeField]
	private AudioClip _uiEquip;

	// Token: 0x0400022A RID: 554
	private PlayerData _playerData;

	// Token: 0x0400022B RID: 555
	private bool _isUiOpen;

	// Token: 0x0400022C RID: 556
	private AudioSource _audioSource;

	// Token: 0x0400022D RID: 557
	private int _bugsFound;

	// Token: 0x0400022E RID: 558
	private int _bugsSpent;

	// Token: 0x0400022F RID: 559
	private int _bugsTotal;

	// Token: 0x04000230 RID: 560
	private int _bugsAvailable;

	// Token: 0x04000231 RID: 561
	private int _costClownShoes = 10;

	// Token: 0x04000232 RID: 562
	private int _costDoubleJump = 25;

	// Token: 0x04000233 RID: 563
	private int _costVisualEffects = 30;

	// Token: 0x04000234 RID: 564
	private int _costGrapplingHook = 45;
}
