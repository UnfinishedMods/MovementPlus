using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue", order = 1)]
public class Dialogue : ScriptableObject
{
	// Token: 0x0400004E RID: 78
	public string _npcName;

	// Token: 0x0400004F RID: 79
	[TextArea(4, 10)]
	public string[] _messages;
}
