using System;
using Steamworks;
using UnityEngine;

// Token: 0x02000060 RID: 96
public static class SteamScript
{
	// Token: 0x06000203 RID: 515 RVA: 0x0000BFF6 File Offset: 0x0000A1F6
	public static void TestSteamUsername()
	{
		if (SteamManager.Initialized)
		{
			Debug.Log(SteamFriends.GetPersonaName());
		}
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000C009 File Offset: 0x0000A209
	public static void WinAchievement(string achievementName)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.SetAchievement(achievementName);
			SteamUserStats.StoreStats();
		}
	}
}
