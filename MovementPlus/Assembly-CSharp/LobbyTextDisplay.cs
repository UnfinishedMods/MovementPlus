using System;
using TMPro;
using UnityEngine;

// Token: 0x0200003F RID: 63
public class LobbyTextDisplay : MonoBehaviour
{
	// Token: 0x06000166 RID: 358 RVA: 0x000087A8 File Offset: 0x000069A8
	private void Start()
	{
		int num = 0;
		float num2 = 0f;
		this._stringTimeList = "";
		this._playerData = SaveData.LoadPlayerDataFromJSON();
		for (int i = 0; i < 15; i++)
		{
			if (!this._playerData.levels[i + 1].bugFoundFirst)
			{
				num++;
			}
			if (!this._playerData.levels[i + 1].bugFoundSecond)
			{
				num++;
			}
			if (!this._playerData.levels[i + 1].bugFoundThird)
			{
				num++;
			}
			float msTimeCompleted = this._playerData.levels[i + 1].msTimeCompleted;
			this._stringTimeList = string.Concat(new string[]
			{
				this._stringTimeList,
				Mathf.Floor(msTimeCompleted / 60f).ToString(),
				"m",
				Mathf.Floor(msTimeCompleted % 60f).ToString(),
				"s\n"
			});
			if (i == 4 || i == 9)
			{
				this._stringTimeList += "\n";
			}
			num2 += this._playerData.levels[i + 1].msTimeCompleted;
		}
		this._testingTimeList.text = this._stringTimeList;
		this._bugsToFind.text = "Still <color=\"red\">" + num.ToString() + "</color> bugs left to fix";
		this._totalTestingTime.text = Mathf.Floor(num2 / 60f).ToString() + "m" + Mathf.Floor(num2 % 60f).ToString() + "s";
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00008950 File Offset: 0x00006B50
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > this._timeForChange)
		{
			this._dateCounter.text = string.Concat(new string[]
			{
				"<color=\"yellow\">Game launch date : \n",
				Random.Range(1, 31).ToString(),
				"/",
				Random.Range(1, 13).ToString(),
				"/",
				Random.Range(1000, 9999).ToString(),
				"</color>"
			});
			this._timeCounter = 0f;
			this._moneyCounter += (float)Random.Range(1, 500);
			this._moneyCounter = Mathf.Clamp(this._moneyCounter, -9999999f, 9999999f);
			this._moneyCounterText.text = this._moneyCounter.ToString() + " $";
		}
	}

	// Token: 0x04000235 RID: 565
	[SerializeField]
	private TextMeshPro _dateCounter;

	// Token: 0x04000236 RID: 566
	[SerializeField]
	private TextMeshPro _moneyCounterText;

	// Token: 0x04000237 RID: 567
	[SerializeField]
	private TextMeshPro _bugsToFind;

	// Token: 0x04000238 RID: 568
	[SerializeField]
	private TextMeshPro _totalTestingTime;

	// Token: 0x04000239 RID: 569
	[SerializeField]
	private TextMeshPro _testingTimeList;

	// Token: 0x0400023A RID: 570
	private string _stringTimeList = "";

	// Token: 0x0400023B RID: 571
	private float _timeCounter;

	// Token: 0x0400023C RID: 572
	private float _timeForChange = 0.5f;

	// Token: 0x0400023D RID: 573
	private float _moneyCounter;

	// Token: 0x0400023E RID: 574
	private PlayerData _playerData;
}
