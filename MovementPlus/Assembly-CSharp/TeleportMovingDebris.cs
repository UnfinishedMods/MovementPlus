using System;
using TMPro;
using UnityEngine;

// Token: 0x02000065 RID: 101
public class TeleportMovingDebris : MonoBehaviour
{
	// Token: 0x06000213 RID: 531 RVA: 0x0000C275 File Offset: 0x0000A475
	private void Start()
	{
		this._debrisRemoved.SetActive(true);
		this._debrisReplaced.SetActive(false);
		this.nbTeleport = 5;
		this.isDebrisMoved = false;
		this.isDebrisAdded = false;
		TeleporterSeamless.nbOfTeleport = 0;
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000C2AC File Offset: 0x0000A4AC
	private void Update()
	{
		if (TeleporterSeamless.nbOfTeleport >= this.nbTeleport && !this.isDebrisMoved)
		{
			this.isDebrisMoved = true;
			this._debrisRemoved.SetActive(false);
		}
		if (TeleporterSeamless.nbOfTeleport >= this.nbTeleport - 2 && !this.isDebrisAdded)
		{
			this.isDebrisAdded = true;
			this._debrisReplaced.SetActive(true);
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000C30C File Offset: 0x0000A50C
	public void WrongPath(bool isLeftPath)
	{
		if (isLeftPath)
		{
			this._textMeshLeft.text = "Sorry, you chose the wrong path";
			this._textMeshLeftCopy.text = "Sorry, you chose the wrong path";
			this._textMeshRight.text = "Wrong again!";
			this._textMeshRightCopy.text = "Wrong again!";
			this._triggerRight.SetActive(false);
			this._teleportRight.SetActive(true);
			return;
		}
		this._textMeshRight.text = "Sorry, you chose the wrong path";
		this._textMeshRightCopy.text = "Sorry, you chose the wrong path";
		this._textMeshLeft.text = "Wrong again!";
		this._textMeshLeftCopy.text = "Wrong again!";
		this._triggerLeft.SetActive(false);
		this._teleportLeft.SetActive(true);
	}

	// Token: 0x040002F7 RID: 759
	[SerializeField]
	private GameObject _debrisRemoved;

	// Token: 0x040002F8 RID: 760
	[SerializeField]
	private GameObject _debrisReplaced;

	// Token: 0x040002F9 RID: 761
	[SerializeField]
	private TextMeshPro _textMeshLeft;

	// Token: 0x040002FA RID: 762
	[SerializeField]
	private TextMeshPro _textMeshRight;

	// Token: 0x040002FB RID: 763
	[SerializeField]
	private TextMeshPro _textMeshLeftCopy;

	// Token: 0x040002FC RID: 764
	[SerializeField]
	private TextMeshPro _textMeshRightCopy;

	// Token: 0x040002FD RID: 765
	[SerializeField]
	private GameObject _triggerLeft;

	// Token: 0x040002FE RID: 766
	[SerializeField]
	private GameObject _triggerRight;

	// Token: 0x040002FF RID: 767
	[SerializeField]
	private GameObject _teleportLeft;

	// Token: 0x04000300 RID: 768
	[SerializeField]
	private GameObject _teleportRight;

	// Token: 0x04000301 RID: 769
	private int nbTeleport = 5;

	// Token: 0x04000302 RID: 770
	private bool isDebrisMoved;

	// Token: 0x04000303 RID: 771
	private bool isDebrisAdded;
}
