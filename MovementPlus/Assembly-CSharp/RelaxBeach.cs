using System;
using TMPro;
using UnityEngine;

// Token: 0x02000050 RID: 80
public class RelaxBeach : MonoBehaviour
{
	// Token: 0x060001CB RID: 459 RVA: 0x0000B2A8 File Offset: 0x000094A8
	private void Start()
	{
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000B2AC File Offset: 0x000094AC
	private void Update()
	{
		if (this._isCounterRolling)
		{
			if (this._timeLeft > 0f)
			{
				this._ms = (this._timeLeft - (float)Mathf.FloorToInt(this._timeLeft)) * 1000f;
				this._second = Mathf.FloorToInt(this._timeLeft) % 60;
				this._min = Mathf.FloorToInt(this._timeLeft) / 60;
				this._textLevelTime.text = string.Concat(new string[]
				{
					this._min.ToString("00"),
					":",
					this._second.ToString("00"),
					":",
					this._ms.ToString("000")
				});
				this._timeLeft -= Time.deltaTime;
				return;
			}
			this.OpenGate();
		}
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000B394 File Offset: 0x00009594
	public void OpenGate()
	{
		this._isCounterRolling = false;
		this._gate.OpenGate();
		this._animCanvas.SetTrigger("BreakOver");
		this._textLevelTime.text = "00:00:000";
		this._audioSourceAlarm.PlayOneShot(this._clipAlarm);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000B3E4 File Offset: 0x000095E4
	public void ReduceTime(int amountReduce)
	{
		if (this._timeLeft > 0f)
		{
			this._animCanvas.SetTrigger("Show");
			this._timeLeft -= (float)amountReduce;
			if (this._timeLeft < 0f)
			{
				this._timeLeft = 0f;
			}
		}
	}

	// Token: 0x0400029B RID: 667
	[SerializeField]
	private TextMeshPro _textLevelTime;

	// Token: 0x0400029C RID: 668
	[SerializeField]
	private Gate _gate;

	// Token: 0x0400029D RID: 669
	[SerializeField]
	private AudioSource _audioSourceAlarm;

	// Token: 0x0400029E RID: 670
	[SerializeField]
	private AudioClip _clipAlarm;

	// Token: 0x0400029F RID: 671
	[SerializeField]
	private Animator _animCanvas;

	// Token: 0x040002A0 RID: 672
	private float _timeLeft = 300f;

	// Token: 0x040002A1 RID: 673
	private float _ms;

	// Token: 0x040002A2 RID: 674
	private int _second;

	// Token: 0x040002A3 RID: 675
	private int _min;

	// Token: 0x040002A4 RID: 676
	private bool _isCounterRolling = true;
}
