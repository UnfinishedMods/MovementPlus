using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x0200004F RID: 79
public class ProfileVisualEffect : MonoBehaviour
{
	// Token: 0x060001C7 RID: 455 RVA: 0x0000B214 File Offset: 0x00009414
	private void Start()
	{
		this.UpdateVisualProfile();
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000B21C File Offset: 0x0000941C
	public void UpdateVisualProfile()
	{
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		this._isFunkyVisualActive = playerData.visualEffectEquiped;
		if (this._isFunkyVisualActive)
		{
			this._volume.profile = this._funkyVisual;
			this._funkyVisual.TryGet<ColorAdjustments>(out this._colorAdjustments);
			base.StopAllCoroutines();
			base.StartCoroutine(this.CoroutineVisualEffect());
			return;
		}
		base.StopAllCoroutines();
		this._volume.profile = this._globalVolumeProfile;
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000B291 File Offset: 0x00009491
	private IEnumerator CoroutineVisualEffect()
	{
		for (;;)
		{
			for (float i = 135f; i < 200f; i += 0.5f)
			{
				this._colorAdjustments.colorFilter.value = new Color(0.78431374f, 0.5294118f, i / 255f);
				yield return null;
			}
			for (float i = 200f; i > 135f; i -= 0.5f)
			{
				this._colorAdjustments.colorFilter.value = new Color(i / 255f, 0.5294118f, 0.78431374f);
				yield return null;
			}
			for (float i = 135f; i < 200f; i += 0.5f)
			{
				this._colorAdjustments.colorFilter.value = new Color(0.5294118f, i / 255f, 0.78431374f);
				yield return null;
			}
			for (float i = 200f; i > 135f; i -= 0.5f)
			{
				this._colorAdjustments.colorFilter.value = new Color(0.5294118f, 0.78431374f, i / 255f);
				yield return null;
			}
			for (float i = 135f; i < 200f; i += 0.5f)
			{
				this._colorAdjustments.colorFilter.value = new Color(i / 255f, 0.78431374f, 0.5294118f);
				yield return null;
			}
			for (float i = 200f; i > 135f; i -= 0.5f)
			{
				this._colorAdjustments.colorFilter.value = new Color(0.78431374f, i / 255f, 0.5294118f);
				yield return null;
			}
		}
		yield break;
	}

	// Token: 0x04000296 RID: 662
	public Volume _volume;

	// Token: 0x04000297 RID: 663
	public VolumeProfile _globalVolumeProfile;

	// Token: 0x04000298 RID: 664
	public VolumeProfile _funkyVisual;

	// Token: 0x04000299 RID: 665
	private bool _isFunkyVisualActive;

	// Token: 0x0400029A RID: 666
	private ColorAdjustments _colorAdjustments;
}
