using System;
using UnityEngine;

// Token: 0x0200005D RID: 93
public static class SpeedrunningStats
{
	// Token: 0x060001F5 RID: 501 RVA: 0x0000BCAC File Offset: 0x00009EAC
	public static void DebugInfo()
	{
		Debug.Log("isLoading : " + SpeedrunningStats.isLoading.ToString());
		Debug.Log("totalTime : " + SpeedrunningStats.totalTime.ToString());
		Debug.Log("levelTime : " + SpeedrunningStats.levelTime.ToString());
		Debug.Log("isRunning : " + SpeedrunningStats.isRunning.ToString());
		Debug.Log("levelID : " + SpeedrunningStats.levelID.ToString());
		Debug.Log("bugsCounter : " + SpeedrunningStats.bugsCounter.ToString());
		string text = "";
		for (int i = 0; i < 15; i++)
		{
			text += "(";
			for (int j = 0; j < 3; j++)
			{
				text += SpeedrunningStats.bugsArray[i, j].ToString();
			}
			text += ")";
		}
		Debug.Log("bugsArray : " + text);
	}

	// Token: 0x040002E6 RID: 742
	public static bool isLoading = false;

	// Token: 0x040002E7 RID: 743
	public static double totalTime = 0.0;

	// Token: 0x040002E8 RID: 744
	public static double levelTime = 0.0;

	// Token: 0x040002E9 RID: 745
	public static int isRunning = 0;

	// Token: 0x040002EA RID: 746
	public static int levelID = 0;

	// Token: 0x040002EB RID: 747
	public static int bugsCounter = 0;

	// Token: 0x040002EC RID: 748
	public static bool[,] bugsArray = new bool[15, 3];
}
