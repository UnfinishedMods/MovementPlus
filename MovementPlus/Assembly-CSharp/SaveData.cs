using System;
using System.IO;
using UnityEngine;

// Token: 0x02000052 RID: 82
public static class SaveData
{
	// Token: 0x060001D4 RID: 468 RVA: 0x0000B4E4 File Offset: 0x000096E4
	public static void SaveOptionsToJSON(OptionData optionData)
	{
		string text = Application.persistentDataPath + "/OptionsData.json";
		Debug.Log(text);
		string text2 = JsonUtility.ToJson(optionData);
		File.WriteAllText(text, text2);
		Debug.Log("Save option completed");
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000B520 File Offset: 0x00009720
	public static OptionData LoadOptionsFromJSON()
	{
		string text = Application.persistentDataPath + "/OptionsData.json";
		if (File.Exists(text))
		{
			string text2 = File.ReadAllText(text);
			Debug.Log("Loading save file");
			return JsonUtility.FromJson<OptionData>(text2);
		}
		Debug.Log("Save file not found, trying to create a new one");
		SaveData.SaveOptionsToJSON(new OptionData());
		return JsonUtility.FromJson<OptionData>(File.ReadAllText(text));
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000B57C File Offset: 0x0000977C
	public static void SavePlayerDataToJSON(PlayerData newPlayerData)
	{
		string text = Application.persistentDataPath + "/PlayerData.json";
		Debug.Log(text);
		string text2 = JsonUtility.ToJson(newPlayerData);
		File.WriteAllText(text, text2);
		Debug.Log("Save player completed");
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000B5B8 File Offset: 0x000097B8
	public static PlayerData LoadPlayerDataFromJSON()
	{
		string text = Application.persistentDataPath + "/PlayerData.json";
		if (File.Exists(text))
		{
			string text2 = File.ReadAllText(text);
			Debug.Log("Loading save file at : " + text);
			return JsonUtility.FromJson<PlayerData>(text2);
		}
		Debug.Log("Save file not found, trying to create a new one");
		SaveData.SavePlayerDataToJSON(new PlayerData());
		return JsonUtility.FromJson<PlayerData>(File.ReadAllText(text));
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000B618 File Offset: 0x00009818
	public static void SaveAchievementDataToJSON(AchievementData newAchievementData)
	{
		string text = Application.persistentDataPath + "/AchievementData.json";
		Debug.Log(text);
		string text2 = JsonUtility.ToJson(newAchievementData);
		File.WriteAllText(text, text2);
		Debug.Log("Achievement save completed");
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000B654 File Offset: 0x00009854
	public static AchievementData LoadAchievementDataFromJSON()
	{
		string text = Application.persistentDataPath + "/AchievementData.json";
		if (File.Exists(text))
		{
			string text2 = File.ReadAllText(text);
			Debug.Log("Loading Achievement save file");
			return JsonUtility.FromJson<AchievementData>(text2);
		}
		Debug.Log("Save file not found, trying to create a new one");
		SaveData.SaveAchievementDataToJSON(new AchievementData());
		return JsonUtility.FromJson<AchievementData>(File.ReadAllText(text));
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000B6AE File Offset: 0x000098AE
	public static void ResetPlayerData()
	{
		SaveData.SavePlayerDataToJSON(new PlayerData());
		SaveData.SaveAchievementDataToJSON(new AchievementData());
	}
}
