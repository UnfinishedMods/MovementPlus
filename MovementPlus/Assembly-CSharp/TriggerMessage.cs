using System;
using TMPro;
using UnityEngine;

// Token: 0x02000066 RID: 102
public class TriggerMessage : MonoBehaviour
{
	// Token: 0x06000217 RID: 535 RVA: 0x0000C3DC File Offset: 0x0000A5DC
	private void Start()
	{
		this._text.text = this._textToShow;
		this._canvasTextUnlock.SetActive(false);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000C3FB File Offset: 0x0000A5FB
	private void OnTriggerEnter(Collider other)
	{
		this._canvasTextUnlock.SetActive(true);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000C409 File Offset: 0x0000A609
	private void OnTriggerExit(Collider other)
	{
		this._canvasTextUnlock.SetActive(false);
	}

	// Token: 0x04000304 RID: 772
	[SerializeField]
	private GameObject _canvasTextUnlock;

	// Token: 0x04000305 RID: 773
	[SerializeField]
	private TextMeshProUGUI _text;

	// Token: 0x04000306 RID: 774
	[SerializeField]
	private string _textToShow = "Unlocks after 5 tests completed";
}
