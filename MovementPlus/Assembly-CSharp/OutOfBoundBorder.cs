using System;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class OutOfBoundBorder : MonoBehaviour
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600019F RID: 415 RVA: 0x0000AB08 File Offset: 0x00008D08
	// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000AB10 File Offset: 0x00008D10
	public bool DialogueOpen
	{
		get
		{
			return this._dialogueOpen;
		}
		set
		{
			this._dialogueOpen = value;
		}
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000AB19 File Offset: 0x00008D19
	private void Start()
	{
		this._player = GameManager.instance._firstPersonController;
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000AB2C File Offset: 0x00008D2C
	public void SpawnBorderBot()
	{
		if (this._dialogueOpen)
		{
			return;
		}
		this._dialogueOpen = true;
		RaycastHit raycastHit;
		if (Physics.Raycast(this._player.transform.position + this._player.transform.forward * 2f, Vector3.down, out raycastHit, 50f))
		{
			this._borderBot.transform.position = raycastHit.point;
			this._dialogueInteractable.transform.position = raycastHit.point + Vector3.up;
			this._particule.transform.position = raycastHit.point;
		}
		else
		{
			this._borderBot.transform.position = this._player.transform.position + this._player.transform.forward * 2f - Vector3.up;
			this._dialogueInteractable.transform.position = this._player.transform.position + this._player.transform.forward * 2f;
			this._particule.transform.position = this._player.transform.position + this._player.transform.forward * 2f;
		}
		this._particule.Play();
		this._borderBot.transform.LookAt(new Vector3(this._player.transform.position.x, this._borderBot.transform.position.y, this._player.transform.position.z), Vector3.up);
		this._dialogueBot.OpenDialog();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000AD18 File Offset: 0x00008F18
	public void DespawnBorderBot()
	{
		this._dialogueOpen = false;
		this._particule.Play();
		this._borderBot.transform.position = new Vector3(0f, -100f, 0f);
		this._dialogueInteractable.transform.position = new Vector3(0f, -100f, 0f);
	}

	// Token: 0x0400027E RID: 638
	[SerializeField]
	private GameObject _borderBot;

	// Token: 0x0400027F RID: 639
	[SerializeField]
	private GameObject _dialogueInteractable;

	// Token: 0x04000280 RID: 640
	[SerializeField]
	private DialogueTrigger _dialogueBot;

	// Token: 0x04000281 RID: 641
	[SerializeField]
	private ParticleSystem _particule;

	// Token: 0x04000282 RID: 642
	private FirstPersonController _player;

	// Token: 0x04000283 RID: 643
	private bool _dialogueOpen;
}
