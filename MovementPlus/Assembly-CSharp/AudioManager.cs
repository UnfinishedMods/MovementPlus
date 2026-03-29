using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000010 RID: 16
public class AudioManager : MonoBehaviour
{
	// Token: 0x06000056 RID: 86 RVA: 0x00004164 File Offset: 0x00002364
	private void Awake()
	{
		this._currentVolume = SaveData.LoadOptionsFromJSON().mainVolume;
		this.UnMuteSounds();
		this._snapshots[0] = this._masterMixer.FindSnapshot("Water");
		this._snapshots[1] = this._masterMixer.FindSnapshot("Main");
		this.weigths[0] = 0f;
		this.weigths[1] = 1f;
		this._masterMixer.TransitionToSnapshots(this._snapshots, this.weigths, 1f);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x000041ED File Offset: 0x000023ED
	private void Start()
	{
		this._currentVolume = SaveData.LoadOptionsFromJSON().mainVolume;
		this.UnMuteSounds();
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00004205 File Offset: 0x00002405
	public void MuteSounds()
	{
		this._masterMixer.SetFloat("mainVolume", -80f);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00004220 File Offset: 0x00002420
	public void UnMuteSounds()
	{
		Debug.Log(Mathf.Log10(this._currentVolume) * 20f);
		if (Mathf.Log10(this._currentVolume) * 20f > -55f)
		{
			this._masterMixer.SetFloat("mainVolume", Mathf.Log10(this._currentVolume) * 20f);
			return;
		}
		this._masterMixer.SetFloat("mainVolume", -80f);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00004299 File Offset: 0x00002499
	public void FadeInSounds()
	{
		base.StartCoroutine(this.CoroutineFadeInSounds());
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000042A8 File Offset: 0x000024A8
	private IEnumerator CoroutineFadeInSounds()
	{
		float fadeSpeed = 0.1f;
		Debug.Log("fade in sound" + this._currentVolume.ToString());
		for (float volume = 0f; volume < this._currentVolume; volume += Time.deltaTime * fadeSpeed)
		{
			this._masterMixer.SetFloat("mainVolume", Mathf.Log10(volume) * 20f);
			yield return null;
		}
		this.UnMuteSounds();
		yield break;
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000042B7 File Offset: 0x000024B7
	public void FadeOutSounds()
	{
		base.StartCoroutine(this.CoroutineFadeOutSounds());
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000042C6 File Offset: 0x000024C6
	private IEnumerator CoroutineFadeOutSounds()
	{
		float fadeSpeed = 0.1f;
		for (float volume = this._currentVolume; volume > 0f; volume -= Time.deltaTime * fadeSpeed)
		{
			this._masterMixer.SetFloat("mainVolume", Mathf.Log10(volume) * 20f);
			yield return null;
		}
		this.MuteSounds();
		yield break;
	}

	// Token: 0x0600005E RID: 94 RVA: 0x000042D5 File Offset: 0x000024D5
	public void ResetVolume()
	{
		this._currentVolume = SaveData.LoadOptionsFromJSON().mainVolume;
		this.UnMuteSounds();
	}

	// Token: 0x04000092 RID: 146
	[SerializeField]
	private AudioMixer _masterMixer;

	// Token: 0x04000093 RID: 147
	private AudioMixerSnapshot[] _snapshots = new AudioMixerSnapshot[2];

	// Token: 0x04000094 RID: 148
	private float[] weigths = new float[2];

	// Token: 0x04000095 RID: 149
	private float _currentVolume;
}
