using System;
using TMPro;
using UnityEngine;

// Token: 0x02000049 RID: 73
public class Password : MonoBehaviour
{
	// Token: 0x060001A5 RID: 421 RVA: 0x0000AD87 File Offset: 0x00008F87
	private void Start()
	{
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000AD89 File Offset: 0x00008F89
	public void CheckPassword()
	{
		if (string.Equals(this._textField.text, this.password))
		{
			this._scene.LoadScene(1);
		}
	}

	// Token: 0x04000284 RID: 644
	[SerializeField]
	private SceneHandler _scene;

	// Token: 0x04000285 RID: 645
	[SerializeField]
	private TMP_InputField _textField;

	// Token: 0x04000286 RID: 646
	private string password = "welcomeworld";
}
