using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000026 RID: 38
public class FakeCrash : MonoBehaviour
{
	// Token: 0x060000C4 RID: 196 RVA: 0x000058E5 File Offset: 0x00003AE5
	private void Start()
	{
		this._canvasBlueScreen.SetActive(false);
		this._audioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x000058FF File Offset: 0x00003AFF
	public void StartFakeCrash()
	{
		base.StartCoroutine(this.CoroutineCrash());
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0000590E File Offset: 0x00003B0E
	private IEnumerator CoroutineCrash()
	{
		GameManager.instance._firstPersonController.ToggleFreezeMovement(true);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(true);
		Transform cameraPlayer = GameManager.instance._playerCamera;
		float timer = 0f;
		cameraPlayer.transform.position += cameraPlayer.transform.forward * 1f;
		while (timer < 3f)
		{
			cameraPlayer.transform.position -= cameraPlayer.transform.forward * 2f;
			yield return new WaitForSeconds(0.2f);
			cameraPlayer.transform.position += cameraPlayer.transform.forward * 2f;
			this._audioSourceFoot.PlayOneShot(this._walkingSound);
			timer += Time.deltaTime + 0.2f;
			yield return null;
		}
		this._blackScreenScreen.SetActive(true);
		this._canvasBlueScreen.SetActive(true);
		yield return new WaitForSeconds(3f);
		this._blackScreenScreen.SetActive(false);
		this._canvasBlueScreen.SetActive(true);
		this._audioSource.PlayOneShot(this._windowsNotifications);
		yield return new WaitForSeconds(4f);
		this._canvasBlueScreen.SetActive(false);
		GameManager.instance._firstPersonController.gameObject.transform.position = this._posTeleport.position;
		GameManager.instance._firstPersonController.ToggleFreezeMovement(false);
		GameManager.instance._firstPersonController.ToggleFreezeCamera(false);
		yield break;
	}

	// Token: 0x0400011D RID: 285
	[SerializeField]
	private GameObject _canvasBlueScreen;

	// Token: 0x0400011E RID: 286
	[SerializeField]
	private GameObject _blackScreenScreen;

	// Token: 0x0400011F RID: 287
	[SerializeField]
	private AudioClip _walkingSound;

	// Token: 0x04000120 RID: 288
	[SerializeField]
	private AudioClip _windowsNotifications;

	// Token: 0x04000121 RID: 289
	[SerializeField]
	private AudioSource _audioSourceFoot;

	// Token: 0x04000122 RID: 290
	[SerializeField]
	private Transform _posTeleport;

	// Token: 0x04000123 RID: 291
	private AudioSource _audioSource;
}
