using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200003A RID: 58
public class LevelSelectUI : MonoBehaviour
{
	// Token: 0x0600014A RID: 330 RVA: 0x0000750C File Offset: 0x0000570C
	private void Start()
	{
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		for (int i = 0; i < this.levelNumber.Length; i++)
		{
			this._textLevelNames[i].text = this.levelNames[i];
			this._textLevelNumber[i].text = this.levelNumber[i].ToString();
			if (playerData.levels[this.levelNumber[i] - 1].levelCompleted)
			{
				this._levelButton[i].interactable = true;
			}
			else
			{
				this._levelButton[i].interactable = false;
			}
			if (this.levelNumber[i] - 1 < 1)
			{
				this._levelButton[i].interactable = true;
			}
			int num = 0;
			if (playerData.levels[this.levelNumber[i]].bugFoundFirst)
			{
				num++;
			}
			if (playerData.levels[this.levelNumber[i]].bugFoundSecond)
			{
				num++;
			}
			if (playerData.levels[this.levelNumber[i]].bugFoundThird)
			{
				num++;
			}
			this._textBugFound[i].text = num.ToString() + "/3";
		}
	}

	// Token: 0x040001FB RID: 507
	[Header("Assign")]
	[SerializeField]
	private int[] levelNumber;

	// Token: 0x040001FC RID: 508
	[SerializeField]
	private string[] levelNames;

	// Token: 0x040001FD RID: 509
	[Header("Prefab")]
	[SerializeField]
	private TextMeshProUGUI[] _textBugFound;

	// Token: 0x040001FE RID: 510
	[SerializeField]
	private TextMeshProUGUI[] _textLevelNames;

	// Token: 0x040001FF RID: 511
	[SerializeField]
	private TextMeshProUGUI[] _textLevelNumber;

	// Token: 0x04000200 RID: 512
	[SerializeField]
	private Button[] _levelButton;
}
