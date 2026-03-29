using System;
using UnityEngine;

// Token: 0x02000005 RID: 5
public class BotGarbage : MonoBehaviour
{
	// Token: 0x0600001E RID: 30 RVA: 0x00002F72 File Offset: 0x00001172
	private void Start()
	{
		this._animator = base.GetComponent<Animator>();
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002F80 File Offset: 0x00001180
	public void StartGarbage()
	{
		this._dialogueTrigger.OpenDialog();
		this._animator.SetTrigger("Open");
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002F9D File Offset: 0x0000119D
	public void CloseGarbage()
	{
		this._animator.SetTrigger("Close");
	}

	// Token: 0x04000044 RID: 68
	[SerializeField]
	private DialogueTrigger _dialogueTrigger;

	// Token: 0x04000045 RID: 69
	private Animator _animator;
}
