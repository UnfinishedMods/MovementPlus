using System;
using UnityEngine;

// Token: 0x0200000D RID: 13
[CreateAssetMenu(fileName = "New Achievement", menuName = "Achivement", order = 1)]
public class AchievementObject : ScriptableObject
{
	// Token: 0x04000087 RID: 135
	public string title;

	// Token: 0x04000088 RID: 136
	public string description;

	// Token: 0x04000089 RID: 137
	public Sprite spriteComplete;

	// Token: 0x0400008A RID: 138
	public Sprite spriteUncompleted;
}
