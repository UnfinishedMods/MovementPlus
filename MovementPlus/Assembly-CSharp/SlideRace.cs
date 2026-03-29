using System;
using System.Collections;
using TMPro;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class SlideRace : MonoBehaviour
{
	// Token: 0x060001EE RID: 494 RVA: 0x0000BB18 File Offset: 0x00009D18
	private void Start()
	{
		this._audioSource = base.GetComponent<AudioSource>();
		this._startBooster.SetActive(false);
		this._uiCanvas.SetActive(false);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000BB40 File Offset: 0x00009D40
	private void Update()
	{
		if (this._hasCounterStarted)
		{
			this._time += Time.deltaTime;
			this._ms = (this._time - (float)Mathf.FloorToInt(this._time)) * 1000f;
			this._second = Mathf.FloorToInt(this._time) % 60;
			this._min = Mathf.FloorToInt(this._time) / 60;
			this._textCounter.text = string.Concat(new string[]
			{
				this._min.ToString("00"),
				":",
				this._second.ToString("00"),
				":",
				this._ms.ToString("000")
			});
		}
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000BC10 File Offset: 0x00009E10
	public void StartRace()
	{
		base.StartCoroutine(this.CoroutineStartRace());
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000BC1F File Offset: 0x00009E1F
	private IEnumerator CoroutineStartRace()
	{
		this._startCollider.SetActive(false);
		this._playerChair.SetActive(false);
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
		GameManager.instance._firstPersonController.transform.position = this._posPlayerStart.transform.position;
		GameManager.instance._firstPersonController.transform.LookAt(this._lookAtPosStart.position);
		this._uiCanvas.SetActive(true);
		yield return new WaitForSeconds(1f);
		this._textStart.text = "Get Ready!!";
		this._textStart.gameObject.SetActive(true);
		yield return new WaitForSeconds(2f);
		this._textStart.text = "";
		yield return new WaitForSeconds(1f);
		this._textStart.text = "5";
		this._audioSource.PlayOneShot(this._startSound);
		yield return new WaitForSeconds(1f);
		this._textStart.text = "4";
		this._audioSource.PlayOneShot(this._startSound);
		yield return new WaitForSeconds(1f);
		this._textStart.text = "3";
		this._audioSource.PlayOneShot(this._startSound);
		yield return new WaitForSeconds(1f);
		this._animRacer.SetTrigger("start");
		ParticleSystem[] particulesRacer = this._particulesRacer;
		for (int i = 0; i < particulesRacer.Length; i++)
		{
			particulesRacer[i].Play();
		}
		AudioSource[] audioSourceFire = this._audioSourceFire;
		for (int i = 0; i < audioSourceFire.Length; i++)
		{
			audioSourceFire[i].Play();
		}
		this._textStart.text = "Wait! What are you guys doing?";
		yield return new WaitForSeconds(2f);
		this._textStart.text = "2";
		this._audioSource.PlayOneShot(this._startSound);
		yield return new WaitForSeconds(1f);
		this._textStart.text = "1";
		this._audioSource.PlayOneShot(this._startSound);
		yield return new WaitForSeconds(1f);
		this._textStart.text = "GO !!!";
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		this._startBooster.SetActive(true);
		this._audioSource.Play();
		this._audioSource.PlayOneShot(this._startSound);
		this._hasCounterStarted = true;
		yield return new WaitForSeconds(4f);
		this._textStart.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000BC30 File Offset: 0x00009E30
	public void EndRace()
	{
		this._audioSource.Stop();
		this._audioSource.PlayOneShot(this._endSound);
		this._textcongrats.SetActive(true);
		this._hasCounterStarted = false;
		if (this._min < 1)
		{
			GameManager.instance.GetComponent<AchievementManager>().UnlockFasterFaster();
		}
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000BC84 File Offset: 0x00009E84
	public void ChangePosition(int newPosition)
	{
		this._textRacePosition.text = newPosition.ToString() + "/4";
	}

	// Token: 0x040002D0 RID: 720
	[SerializeField]
	private GameObject _uiCanvas;

	// Token: 0x040002D1 RID: 721
	[SerializeField]
	private TextMeshProUGUI _textCounter;

	// Token: 0x040002D2 RID: 722
	[SerializeField]
	private GameObject _textcongrats;

	// Token: 0x040002D3 RID: 723
	[SerializeField]
	private TextMeshProUGUI _textStart;

	// Token: 0x040002D4 RID: 724
	[SerializeField]
	private TextMeshProUGUI _textRacePosition;

	// Token: 0x040002D5 RID: 725
	[SerializeField]
	private AudioClip _startSound;

	// Token: 0x040002D6 RID: 726
	[SerializeField]
	private AudioClip _endSound;

	// Token: 0x040002D7 RID: 727
	[SerializeField]
	private GameObject _startBooster;

	// Token: 0x040002D8 RID: 728
	[SerializeField]
	private GameObject _posPlayerStart;

	// Token: 0x040002D9 RID: 729
	[SerializeField]
	private Transform _lookAtPosStart;

	// Token: 0x040002DA RID: 730
	[SerializeField]
	private GameObject _startCollider;

	// Token: 0x040002DB RID: 731
	[SerializeField]
	private GameObject _playerChair;

	// Token: 0x040002DC RID: 732
	[SerializeField]
	private Animator _animRacer;

	// Token: 0x040002DD RID: 733
	[SerializeField]
	private ParticleSystem[] _particulesRacer;

	// Token: 0x040002DE RID: 734
	[SerializeField]
	private AudioSource[] _audioSourceFire;

	// Token: 0x040002DF RID: 735
	private AudioSource _audioSource;

	// Token: 0x040002E0 RID: 736
	private bool _hasCounterStarted;

	// Token: 0x040002E1 RID: 737
	private float _time;

	// Token: 0x040002E2 RID: 738
	private float _ms;

	// Token: 0x040002E3 RID: 739
	private int _second;

	// Token: 0x040002E4 RID: 740
	private int _min;

	// Token: 0x040002E5 RID: 741
	private Rigidbody _rb;
}
