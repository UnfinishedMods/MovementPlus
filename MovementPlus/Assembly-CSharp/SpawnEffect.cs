using System;
using UnityEngine;

// Token: 0x0200000B RID: 11
public class SpawnEffect : MonoBehaviour
{
	// Token: 0x0600003A RID: 58 RVA: 0x000036AC File Offset: 0x000018AC
	private void Start()
	{
		this.shaderProperty = Shader.PropertyToID("_cutoff");
		this._renderer = base.GetComponent<Renderer>();
		this.ps = base.GetComponentInChildren<ParticleSystem>();
		this.ps.main.duration = this.spawnEffectTime;
		this.ps.Play();
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00003708 File Offset: 0x00001908
	private void Update()
	{
		if (this.timer < this.spawnEffectTime + this.pause)
		{
			this.timer += Time.deltaTime;
		}
		else
		{
			this.ps.Play();
			this.timer = 0f;
		}
		this._renderer.material.SetFloat(this.shaderProperty, this.fadeIn.Evaluate(Mathf.InverseLerp(0f, this.spawnEffectTime, this.timer)));
	}

	// Token: 0x04000077 RID: 119
	public float spawnEffectTime = 2f;

	// Token: 0x04000078 RID: 120
	public float pause = 1f;

	// Token: 0x04000079 RID: 121
	public AnimationCurve fadeIn;

	// Token: 0x0400007A RID: 122
	private ParticleSystem ps;

	// Token: 0x0400007B RID: 123
	private float timer;

	// Token: 0x0400007C RID: 124
	private Renderer _renderer;

	// Token: 0x0400007D RID: 125
	private int shaderProperty;
}
