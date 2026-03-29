using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000009 RID: 9
public class DialogueText : MonoBehaviour
{
	// Token: 0x06000033 RID: 51 RVA: 0x00003553 File Offset: 0x00001753
	public Dialogue GetDialogue()
	{
		return this._dialogue;
	}

	// Token: 0x0400006C RID: 108
	[SerializeField]
	private Dialogue _dialogue;

	// Token: 0x0400006D RID: 109
	public UnityEvent[] _dialogueEvents;

	// Token: 0x0400006E RID: 110
	public UnityEvent _endDialogueEvent;
}
