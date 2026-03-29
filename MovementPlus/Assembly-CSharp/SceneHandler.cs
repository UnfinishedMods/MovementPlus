using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000058 RID: 88
public class SceneHandler : MonoBehaviour
{
	// Token: 0x060001E0 RID: 480 RVA: 0x0000B941 File Offset: 0x00009B41
	public void LoadScene(int sceneId)
	{
		base.StartCoroutine(this.LoadAsyncScene(sceneId));
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000B951 File Offset: 0x00009B51
	private IEnumerator LoadAsyncScene(int sceneId)
	{
		this.canvasLoading.SetActive(true);
		SpeedrunningStats.isLoading = true;
		Time.timeScale = 1f;
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneId);
		while (!asyncLoad.isDone)
		{
			this._loadingCircle.transform.Rotate(0f, 0f, 5f);
			yield return null;
		}
		yield break;
	}

	// Token: 0x040002C7 RID: 711
	[SerializeField]
	private GameObject canvasLoading;

	// Token: 0x040002C8 RID: 712
	[SerializeField]
	private GameObject _loadingCircle;
}
