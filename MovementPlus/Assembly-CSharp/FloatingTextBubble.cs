using System;
using TMPro;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class FloatingTextBubble : MonoBehaviour
{
	// Token: 0x060000D1 RID: 209 RVA: 0x00005B8E File Offset: 0x00003D8E
	private void Start()
	{
		this._uiDialogue.SetActive(false);
		this._camera = GameManager.instance._playerCamera;
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00005BB8 File Offset: 0x00003DB8
	private void Update()
	{
		this._uiDialogue.transform.rotation = Quaternion.LookRotation(this._uiDialogue.transform.position - this._camera.position, Vector3.up);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00005BF4 File Offset: 0x00003DF4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this._uiDialogue.SetActive(true);
		}
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00005C14 File Offset: 0x00003E14
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			this._uiDialogue.SetActive(false);
		}
	}

	// Token: 0x04000133 RID: 307
	[SerializeField]
	private GameObject _uiDialogue;

	// Token: 0x04000134 RID: 308
	[SerializeField]
	private TextMeshProUGUI _uiText;

	// Token: 0x04000135 RID: 309
	[SerializeField]
	private string _text;

	// Token: 0x04000136 RID: 310
	private Transform _camera;
}
