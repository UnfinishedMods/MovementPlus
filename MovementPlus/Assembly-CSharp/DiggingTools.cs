using System;
using UnityEngine;

// Token: 0x02000043 RID: 67
public class DiggingTools : MonoBehaviour
{
	// Token: 0x0600017A RID: 378 RVA: 0x0000920B File Offset: 0x0000740B
	private void Start()
	{
		this.blockRes = this.chunkManager.GetBlockResolution();
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00009220 File Offset: 0x00007420
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && Physics.Raycast(this.camPlayer.transform.position, this.camPlayer.transform.forward, out this.hit, 6f, ~this.layerToIgnore) && this.hit.transform.gameObject.GetComponent<VoxelChunk>() != null)
		{
			this.hit.transform.gameObject.GetComponent<VoxelChunk>().GetChunkManager().ChangeBlock(this.hit.point + this.camPlayer.transform.forward * 0.005f, 0);
		}
		if (Input.GetMouseButtonDown(1) && Physics.Raycast(this.camPlayer.transform.position, this.camPlayer.transform.forward, out this.hit, 6f))
		{
			Vector3 vector = this.hit.point + this.hit.normal * 0.005f;
			vector = new Vector3(Mathf.Floor(vector.x) + 0.5f, Mathf.Floor(vector.y) + 0.5f, Mathf.Floor(vector.z) + 0.5f);
			if (Vector3.Distance(vector, this.cameraPivot.position) > 0.8f && Vector3.Distance(vector, this.footposition.position) > 0.8f)
			{
				if (this.hit.transform.gameObject.GetComponent<VoxelChunk>() != null)
				{
					this.hit.transform.gameObject.GetComponent<VoxelChunk>().GetChunkManager().ChangeBlock(this.hit.point + this.hit.normal * 0.005f, 1);
				}
				if (this.hit.transform.gameObject.GetComponent<BuildingPlatform>() != null)
				{
					this.hit.transform.gameObject.GetComponent<BuildingPlatform>().GetChunkManager().ChangeBlock(this.hit.point + this.hit.normal * 0.005f, 1);
				}
			}
		}
	}

	// Token: 0x04000255 RID: 597
	[SerializeField]
	private ChunkManager chunkManager;

	// Token: 0x04000256 RID: 598
	[SerializeField]
	private GameObject camPlayer;

	// Token: 0x04000257 RID: 599
	[SerializeField]
	private Transform footposition;

	// Token: 0x04000258 RID: 600
	[SerializeField]
	private Transform cameraPivot;

	// Token: 0x04000259 RID: 601
	[SerializeField]
	private LayerMask layerToIgnore;

	// Token: 0x0400025A RID: 602
	private float blockRes = 1f;

	// Token: 0x0400025B RID: 603
	private RaycastHit hit;
}
