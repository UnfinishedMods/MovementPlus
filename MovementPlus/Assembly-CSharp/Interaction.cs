using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000035 RID: 53
public class Interaction : MonoBehaviour
{
	// Token: 0x06000123 RID: 291 RVA: 0x00006CA2 File Offset: 0x00004EA2
	private void Start()
	{
		this._light.enabled = false;
		this._audioSource = base.GetComponent<AudioSource>();
		this._pauseMenu = UIManager.instance.gameObject.GetComponent<PauseMenu>();
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00006CD4 File Offset: 0x00004ED4
	private void Update()
	{
		if (this._isPlayerLooking && this._isActive)
		{
			this._button.SetActive(true);
			this._light.enabled = true;
			this._button.transform.LookAt(GameManager.instance._playerCamera.position);
			this._isPlayerLooking = false;
			if (Input.GetKeyDown(KeyCode.F))
			{
				if (this._pauseMenu.GetIsPauseMenuOpen())
				{
					return;
				}
				if (this._playSound)
				{
					this._audioSource.PlayOneShot(this._clickSounds);
				}
				this._onInteract.Invoke();
				Debug.Log("Interacting!");
				if (this._once)
				{
					this._isActive = false;
					base.GetComponent<SphereCollider>().enabled = false;
					this._particuleSystem.Stop();
					return;
				}
			}
		}
		else
		{
			this._button.SetActive(false);
			this._light.enabled = false;
		}
	}

	// Token: 0x040001B4 RID: 436
	[SerializeField]
	private UnityEvent _onInteract;

	// Token: 0x040001B5 RID: 437
	[SerializeField]
	private bool _once;

	// Token: 0x040001B6 RID: 438
	[SerializeField]
	private bool _playSound = true;

	// Token: 0x040001B7 RID: 439
	[SerializeField]
	private GameObject _button;

	// Token: 0x040001B8 RID: 440
	[SerializeField]
	private Light _light;

	// Token: 0x040001B9 RID: 441
	[HideInInspector]
	public bool _isPlayerLooking;

	// Token: 0x040001BA RID: 442
	[SerializeField]
	private AudioClip _clickSounds;

	// Token: 0x040001BB RID: 443
	[SerializeField]
	private ParticleSystem _particuleSystem;

	// Token: 0x040001BC RID: 444
	private AudioSource _audioSource;

	// Token: 0x040001BD RID: 445
	private bool _isActive = true;

	// Token: 0x040001BE RID: 446
	private PauseMenu _pauseMenu;
}
