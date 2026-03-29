using System;
using UnityEngine;

// Token: 0x02000044 RID: 68
[CreateAssetMenu(fileName = "New Atlas", menuName = "CubeAtlas")]
public class MineCubeAtlas : ScriptableObject
{
	// Token: 0x0600017D RID: 381 RVA: 0x0000948A File Offset: 0x0000768A
	public string GetAtlasString()
	{
		return this.atlasString;
	}

	// Token: 0x0400025C RID: 604
	public string atlasString = "";
}
