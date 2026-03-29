using System;
using UnityEngine;

// Token: 0x02000041 RID: 65
public class BuildingPlatform : MonoBehaviour
{
	// Token: 0x06000171 RID: 369 RVA: 0x00008B45 File Offset: 0x00006D45
	public ChunkManager GetChunkManager()
	{
		return this._chunkManager;
	}

	// Token: 0x04000248 RID: 584
	[SerializeField]
	private ChunkManager _chunkManager;
}
