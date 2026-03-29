using System;
using UnityEngine;

// Token: 0x02000042 RID: 66
public class ChunkManager : MonoBehaviour
{
	// Token: 0x06000173 RID: 371 RVA: 0x00008B55 File Offset: 0x00006D55
	public float GetBlockResolution()
	{
		return this.blockResolution;
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00008B60 File Offset: 0x00006D60
	private void Start()
	{
		base.gameObject.transform.localScale = new Vector3(this.blockResolution, this.blockResolution, this.blockResolution);
		if (this.mineCubeAtlas.GetAtlasString() != "")
		{
			this.GenerateBlockAtlasFromString(this.mineCubeAtlas.GetAtlasString());
		}
		this.chunkArray = new VoxelChunk[this.worldSize, this.worldHeight, this.worldSize];
		for (int i = 0; i < this.worldSize; i++)
		{
			for (int j = 0; j < this.worldHeight; j++)
			{
				for (int k = 0; k < this.worldSize; k++)
				{
					GameObject gameObject = Object.Instantiate<GameObject>(this.voxelchunk, new Vector3((float)i * this.blockResolution * (float)this.chunkWidth, (float)j * this.blockResolution * (float)this.chunkHeight, (float)k * this.blockResolution * (float)this.chunkWidth) + base.transform.position, Quaternion.identity, base.gameObject.transform);
					gameObject.GetComponent<VoxelChunk>().SetChunkPosition(new Vector3Int(i * this.chunkWidth, j * this.chunkHeight, k * this.chunkWidth));
					gameObject.GetComponent<VoxelChunk>().SetChunkManager(this);
					gameObject.GetComponent<VoxelChunk>().SetChunkStaticValues(this.atlas, this.chunkHeight, this.chunkWidth, this.chunkDepth, this.blockResolution);
					this.chunkArray[i, j, k] = gameObject.GetComponent<VoxelChunk>();
				}
			}
		}
		VoxelChunk[,,] array = this.chunkArray;
		int upperBound = array.GetUpperBound(0);
		int upperBound2 = array.GetUpperBound(1);
		int upperBound3 = array.GetUpperBound(2);
		for (int l = array.GetLowerBound(0); l <= upperBound; l++)
		{
			for (int m = array.GetLowerBound(1); m <= upperBound2; m++)
			{
				for (int n = array.GetLowerBound(2); n <= upperBound3; n++)
				{
					array[l, m, n].GenerateWorldMesh();
				}
			}
		}
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00008D74 File Offset: 0x00006F74
	private void GenerateBlockAtlasFromString(string stringAtlas)
	{
		Debug.Log("Generating world from string");
		this.atlas = new int[this.worldSize * this.chunkWidth + 1, this.worldHeight * this.chunkHeight + 1, this.worldSize * this.chunkDepth + 1];
		Debug.Log(stringAtlas);
		int num = 0;
		for (int i = 0; i < this.worldSize * this.chunkWidth + 1; i++)
		{
			for (int j = 0; j < this.worldHeight * this.chunkHeight + 1; j++)
			{
				for (int k = 0; k < this.worldSize * this.chunkDepth + 1; k++)
				{
					if (num < stringAtlas.Length)
					{
						this.atlas[i, j, k] = (int)(stringAtlas[num] - '0');
					}
					else
					{
						this.atlas[i, j, k] = 0;
					}
					num++;
				}
			}
		}
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00008E50 File Offset: 0x00007050
	private void GenerateBlockAtlas()
	{
		this.atlas = new int[this.worldSize * this.chunkWidth + 1, this.worldHeight * this.chunkHeight + 1, this.worldSize * this.chunkDepth + 1];
		for (int i = 0; i < this.worldSize * this.chunkWidth + 1; i++)
		{
			for (int j = 0; j < this.worldHeight * this.chunkHeight + 1; j++)
			{
				for (int k = 0; k < this.worldSize * this.chunkDepth + 1; k++)
				{
					float num = (float)Mathf.FloorToInt(Mathf.PerlinNoise((float)i * this.perlinScale * this.blockResolution, (float)k * this.perlinScale * this.blockResolution) * (float)this.worldHeight * (float)this.chunkHeight);
					this.atlas[i, j, k] = 0;
					if (num >= (float)j)
					{
						this.atlas[i, j, k] = 2;
					}
					if (num - 4f > (float)j)
					{
						this.atlas[i, j, k] = 3;
					}
					if (num == (float)j)
					{
						this.atlas[i, j, k] = 1;
					}
					this.atlas[i, j, k] = Random.Range(0, 1);
				}
			}
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00008F98 File Offset: 0x00007198
	private void GenerateRandom()
	{
		Debug.Log("Generating random world");
		this.atlas = new int[this.worldSize * this.chunkWidth + 1, this.worldHeight * this.chunkHeight + 1, this.worldSize * this.chunkDepth + 1];
		for (int i = 0; i < this.worldSize * this.chunkWidth + 1; i++)
		{
			for (int j = 0; j < this.worldHeight * this.chunkHeight + 1; j++)
			{
				for (int k = 0; k < this.worldSize * this.chunkDepth + 1; k++)
				{
					this.atlas[i, j, k] = Random.Range(0, 2);
				}
			}
		}
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000904C File Offset: 0x0000724C
	public void ChangeBlock(Vector3 pos, int newBlockid)
	{
		Debug.Log(pos);
		pos -= base.transform.position;
		Vector3Int vector3Int = new Vector3Int(Mathf.FloorToInt(pos.x / this.blockResolution), Mathf.FloorToInt(pos.y / this.blockResolution), Mathf.FloorToInt(pos.z / this.blockResolution));
		Debug.Log(vector3Int);
		if (vector3Int.x < 0 || vector3Int.y < 0 || vector3Int.z < 0)
		{
			return;
		}
		if (vector3Int.x > this.worldSize * this.chunkWidth + 1 || vector3Int.y > this.worldHeight * this.chunkHeight + 1 || vector3Int.z > this.worldSize * this.chunkDepth + 1)
		{
			return;
		}
		this.atlas[vector3Int.x, vector3Int.y, vector3Int.z] = newBlockid;
		VoxelChunk[,,] array = this.chunkArray;
		int upperBound = array.GetUpperBound(0);
		int upperBound2 = array.GetUpperBound(1);
		int upperBound3 = array.GetUpperBound(2);
		for (int i = array.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = array.GetLowerBound(1); j <= upperBound2; j++)
			{
				for (int k = array.GetLowerBound(2); k <= upperBound3; k++)
				{
					array[i, j, k].GenerateWorldMesh();
				}
			}
		}
	}

	// Token: 0x04000249 RID: 585
	[SerializeField]
	private GameObject voxelchunk;

	// Token: 0x0400024A RID: 586
	[SerializeField]
	private MineCubeAtlas mineCubeAtlas;

	// Token: 0x0400024B RID: 587
	[SerializeField]
	[Range(1f, 10f)]
	private int chunkHeight = 10;

	// Token: 0x0400024C RID: 588
	[SerializeField]
	[Range(1f, 10f)]
	private int chunkWidth = 10;

	// Token: 0x0400024D RID: 589
	[SerializeField]
	[Range(1f, 10f)]
	private int chunkDepth = 10;

	// Token: 0x0400024E RID: 590
	private float blockResolution = 1f;

	// Token: 0x0400024F RID: 591
	[SerializeField]
	[Range(1f, 10f)]
	private int worldHeight = 1;

	// Token: 0x04000250 RID: 592
	[SerializeField]
	[Range(1f, 10f)]
	private int worldSize = 1;

	// Token: 0x04000251 RID: 593
	private float perlinScale = 0.01f;

	// Token: 0x04000252 RID: 594
	private int[,,] atlas;

	// Token: 0x04000253 RID: 595
	private VoxelChunk[,,] chunkArray;

	// Token: 0x04000254 RID: 596
	private VoxelChunk theOneChunk;
}
