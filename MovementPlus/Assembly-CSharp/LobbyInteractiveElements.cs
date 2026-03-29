using System;
using UnityEngine;

// Token: 0x0200003D RID: 61
public class LobbyInteractiveElements : MonoBehaviour
{
	// Token: 0x06000154 RID: 340 RVA: 0x00007DA0 File Offset: 0x00005FA0
	private void Start()
	{
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		if (playerData.levels[5].levelCompleted)
		{
			this._firstGate.OpenGate();
			this._triggerMessageFristGate.gameObject.SetActive(false);
		}
		if (playerData.levels[10].levelCompleted)
		{
			this._secondGate.OpenGate();
			this._triggerMessageSecondGate.gameObject.SetActive(false);
		}
		if (playerData.levels[1].levelCompleted)
		{
			this._triggerZoneSecretaryDialog.SetActive(false);
		}
	}

	// Token: 0x04000211 RID: 529
	[SerializeField]
	private Gate _firstGate;

	// Token: 0x04000212 RID: 530
	[SerializeField]
	private TriggerMessage _triggerMessageFristGate;

	// Token: 0x04000213 RID: 531
	[SerializeField]
	private Gate _secondGate;

	// Token: 0x04000214 RID: 532
	[SerializeField]
	private TriggerMessage _triggerMessageSecondGate;

	// Token: 0x04000215 RID: 533
	[SerializeField]
	private GameObject _triggerZoneSecretaryDialog;
}
