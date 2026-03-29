using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000045 RID: 69
public class VoxelChunk : MonoBehaviour
{
	// Token: 0x0600017F RID: 383 RVA: 0x000094A5 File Offset: 0x000076A5
	public void SetChunkStaticValues(int[,,] newAtlas, int newChunkHeight, int newChunkWidth, int newChunkDepth, float newScaleBlock)
	{
		this.atlas = newAtlas;
		this.chunkHeight = newChunkHeight;
		this.chunkWidth = newChunkWidth;
		this.chunkDepth = newChunkDepth;
		this.scaleBlock = newScaleBlock;
	}

	// Token: 0x06000180 RID: 384 RVA: 0x000094CC File Offset: 0x000076CC
	public void SetChunkPosition(Vector3Int newChunkPosition)
	{
		this.chunkPosition = newChunkPosition;
	}

	// Token: 0x06000181 RID: 385 RVA: 0x000094D5 File Offset: 0x000076D5
	public void SetChunkManager(ChunkManager chunkManager)
	{
		this._chunkManager = chunkManager;
	}

	// Token: 0x06000182 RID: 386 RVA: 0x000094DE File Offset: 0x000076DE
	public ChunkManager GetChunkManager()
	{
		return this._chunkManager;
	}

	// Token: 0x06000183 RID: 387 RVA: 0x000094E8 File Offset: 0x000076E8
	private void Start()
	{
		this.mesh = new Mesh();
		base.GetComponent<MeshFilter>().mesh = this.mesh;
		this.mesh.name = "Terrain";
		this.meshCollider = base.GetComponent<MeshCollider>();
		this.meshCollider.sharedMesh = this.mesh;
		this.GenerateWorldMesh();
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00009544 File Offset: 0x00007744
	public void GenerateWorldMesh()
	{
		this.GenerateWorldMeshCubic();
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000954C File Offset: 0x0000774C
	private void GenerateWorldMeshMarching()
	{
		this.mesh = new Mesh();
		base.GetComponent<MeshFilter>().mesh = this.mesh;
		this.meshCollider = base.GetComponent<MeshCollider>();
		this.meshCollider.sharedMesh = this.mesh;
		this.mesh.Clear();
		this.mesh.subMeshCount = 2;
		this.dictionaryVertexIndex = new Dictionary<Vector3, int>();
		this.verticeList = new List<Vector3>();
		this.faceList = new List<int>();
		this.uvList = new List<Vector2>();
		this.normalsList = new List<Vector3>();
		this.colorList = new List<Color>();
		this.subMeshIdList = new List<int>();
		int num = 0;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < this.chunkWidth; i++)
		{
			for (int j = 0; j < this.chunkHeight; j++)
			{
				for (int k = 0; k < this.chunkDepth; k++)
				{
					int num2 = 0;
					int num3 = i + this.chunkPosition.x;
					int num4 = j + this.chunkPosition.y;
					int num5 = k + this.chunkPosition.z;
					Vector3 zero2 = Vector3.zero;
					int num6 = this.atlas[num3, num4, num5];
					if (this.atlas[num3, num4, num5 + 1] != 0)
					{
						num2++;
					}
					if (this.atlas[num3 + 1, num4, num5 + 1] != 0)
					{
						num2 += 2;
					}
					if (this.atlas[num3 + 1, num4, num5] != 0)
					{
						num2 += 4;
					}
					if (this.atlas[num3, num4, num5] != 0)
					{
						num2 += 8;
					}
					if (this.atlas[num3, num4 + 1, num5 + 1] != 0)
					{
						num2 += 16;
					}
					if (this.atlas[num3 + 1, num4 + 1, num5 + 1] != 0)
					{
						num2 += 32;
					}
					if (this.atlas[num3 + 1, num4 + 1, num5] != 0)
					{
						num2 += 64;
					}
					if (this.atlas[num3, num4 + 1, num5] != 0)
					{
						num2 += 128;
					}
					int num7 = 0;
					while (this.triTable[num2, num7] != -1)
					{
						Vector3 vector = this.edgePositionTable[this.triTable[num2, num7]] + new Vector3((float)i, (float)j, (float)k);
						Vector3 vector2 = this.edgePositionTable[this.triTable[num2, num7 + 1]] + new Vector3((float)i, (float)j, (float)k);
						Vector3 vector3 = this.edgePositionTable[this.triTable[num2, num7 + 2]] + new Vector3((float)i, (float)j, (float)k);
						if (this.dictionaryVertexIndex.ContainsKey(vector3))
						{
							this.faceList.Add(this.dictionaryVertexIndex[vector3]);
						}
						else
						{
							this.dictionaryVertexIndex.Add(vector3, num);
							this.verticeList.Add(vector3);
							this.faceList.Add(num);
							num++;
							this.colorList.Add(this.matColorTable[num6]);
						}
						if (this.dictionaryVertexIndex.ContainsKey(vector2))
						{
							this.faceList.Add(this.dictionaryVertexIndex[vector2]);
						}
						else
						{
							this.dictionaryVertexIndex.Add(vector2, num);
							this.verticeList.Add(vector2);
							this.faceList.Add(num);
							num++;
							this.colorList.Add(this.matColorTable[num6]);
						}
						if (this.dictionaryVertexIndex.ContainsKey(vector))
						{
							this.faceList.Add(this.dictionaryVertexIndex[vector]);
						}
						else
						{
							this.dictionaryVertexIndex.Add(vector, num);
							this.verticeList.Add(vector);
							this.faceList.Add(num);
							num++;
							this.colorList.Add(this.matColorTable[num6]);
						}
						num7 += 3;
					}
				}
			}
		}
		this.mesh.vertices = this.verticeList.ToArray();
		this.mesh.SetTriangles(this.faceList.ToArray(), 0);
		this.mesh.colors = this.colorList.ToArray();
		this.mesh.RecalculateNormals();
		this.meshCollider.enabled = false;
		this.meshCollider.enabled = true;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x000099C4 File Offset: 0x00007BC4
	public void GenerateWorldMeshCubic()
	{
		VoxelChunk.<>c__DisplayClass27_0 CS$<>8__locals1;
		CS$<>8__locals1.<>4__this = this;
		this.mesh = new Mesh();
		this.mesh.name = "Terrain";
		base.GetComponent<MeshFilter>().mesh = this.mesh;
		this.meshCollider = base.GetComponent<MeshCollider>();
		this.meshCollider.sharedMesh = this.mesh;
		this.dictionaryVertexIndex = new Dictionary<Vector3, int>();
		this.verticeList = new List<Vector3>();
		this.faceList = new List<int>();
		this.uvList = new List<Vector2>();
		this.normalsList = new List<Vector3>();
		this.colorList = new List<Color>();
		CS$<>8__locals1.idFace = 0;
		for (int i = 0; i < this.chunkWidth; i++)
		{
			for (int j = 0; j < this.chunkHeight; j++)
			{
				for (int k = 0; k < this.chunkDepth; k++)
				{
					int num = i + this.chunkPosition.x;
					int num2 = j + this.chunkPosition.y;
					int num3 = k + this.chunkPosition.z;
					if (this.atlas[num, num2, num3] != 0)
					{
						if (num == 0 || num2 == 0 || num3 == 0)
						{
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)k), Vector3.up, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)(k + 1)), new Vector3((float)i, (float)j, (float)k), new Vector3((float)(i + 1), (float)j, (float)k), new Vector3((float)(i + 1), (float)j, (float)(k + 1)), Vector3.down, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)i, (float)j, (float)k), Vector3.left, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)(i + 1), (float)j, (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)j, (float)(k + 1)), Vector3.right, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)k), new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)j, (float)k), Vector3.forward, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)(i + 1), (float)j, (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)j, (float)(k + 1)), Vector3.back, this.atlas[num, num2, num3], ref CS$<>8__locals1);
						}
						else if (i == this.chunkWidth - 1 || j == this.chunkHeight - 1 || k == this.chunkDepth - 1)
						{
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)k), Vector3.up, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)(k + 1)), new Vector3((float)i, (float)j, (float)k), new Vector3((float)(i + 1), (float)j, (float)k), new Vector3((float)(i + 1), (float)j, (float)(k + 1)), Vector3.down, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)i, (float)j, (float)k), Vector3.left, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)(i + 1), (float)j, (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)j, (float)(k + 1)), Vector3.right, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)k), new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)j, (float)k), Vector3.forward, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)(i + 1), (float)j, (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)j, (float)(k + 1)), Vector3.back, this.atlas[num, num2, num3], ref CS$<>8__locals1);
						}
						else
						{
							if (this.atlas[num, num2 + 1, num3] == 0)
							{
								this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)k), Vector3.up, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							}
							if (this.atlas[num, num2 - 1, num3] == 0)
							{
								this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)(k + 1)), new Vector3((float)i, (float)j, (float)k), new Vector3((float)(i + 1), (float)j, (float)k), new Vector3((float)(i + 1), (float)j, (float)(k + 1)), Vector3.down, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							}
							if (this.atlas[num - 1, num2, num3] == 0)
							{
								this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)i, (float)j, (float)k), Vector3.left, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							}
							if (this.atlas[num + 1, num2, num3] == 0)
							{
								this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)(i + 1), (float)j, (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)(i + 1), (float)j, (float)(k + 1)), Vector3.right, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							}
							if (this.atlas[num, num2, num3 - 1] == 0)
							{
								this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)i, (float)j, (float)k), new Vector3((float)i, (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)k), new Vector3((float)(i + 1), (float)j, (float)k), Vector3.forward, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							}
							if (this.atlas[num, num2, num3 + 1] == 0)
							{
								this.<GenerateWorldMeshCubic>g__AddFace|27_0(new Vector3((float)(i + 1), (float)j, (float)(k + 1)), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)(j + 1), (float)(k + 1)), new Vector3((float)i, (float)j, (float)(k + 1)), Vector3.back, this.atlas[num, num2, num3], ref CS$<>8__locals1);
							}
						}
					}
				}
			}
		}
		this.mesh.Clear();
		this.mesh.vertices = this.verticeList.ToArray();
		this.mesh.triangles = this.faceList.ToArray();
		this.mesh.uv = this.uvList.ToArray();
		this.mesh.normals = this.normalsList.ToArray();
		this.mesh.colors = this.colorList.ToArray();
		this.mesh.RecalculateNormals();
		Debug.Log("Finished updating the mesh");
		this.meshCollider.enabled = false;
		this.meshCollider.enabled = true;
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000A4D8 File Offset: 0x000086D8
	[CompilerGenerated]
	private void <GenerateWorldMeshCubic>g__AddFace|27_0(Vector3 verticeA, Vector3 verticeB, Vector3 verticeC, Vector3 verticeD, Vector3 normal, int blockId, ref VoxelChunk.<>c__DisplayClass27_0 A_7)
	{
		this.verticeList.AddRange(new List<Vector3> { verticeA, verticeB, verticeC, verticeD });
		this.faceList.AddRange(new List<int>
		{
			A_7.idFace,
			A_7.idFace + 1,
			A_7.idFace + 3,
			A_7.idFace + 1,
			A_7.idFace + 2,
			A_7.idFace + 3
		});
		this.uvList.AddRange(new List<Vector2>
		{
			new Vector3(0f, 0f),
			new Vector3(0f, 1f),
			new Vector3(1f, 1f),
			new Vector3(1f, 0f)
		});
		this.normalsList.AddRange(new List<Vector3> { normal, normal, normal, normal });
		this.colorList.AddRange(new List<Color>
		{
			new Color(0.01f * (float)blockId, 0f, 0f, 1f),
			new Color(0.01f * (float)blockId, 0f, 0f, 1f),
			new Color(0.01f * (float)blockId, 0f, 0f, 1f),
			new Color(0.01f * (float)blockId, 0f, 0f, 1f)
		});
		A_7.idFace += 4;
	}

	// Token: 0x0400025D RID: 605
	private int[,,] atlas;

	// Token: 0x0400025E RID: 606
	private int chunkHeight;

	// Token: 0x0400025F RID: 607
	private int chunkWidth;

	// Token: 0x04000260 RID: 608
	private int chunkDepth;

	// Token: 0x04000261 RID: 609
	private float scaleBlock;

	// Token: 0x04000262 RID: 610
	private Vector3Int chunkPosition = Vector3Int.zero;

	// Token: 0x04000263 RID: 611
	private Mesh mesh;

	// Token: 0x04000264 RID: 612
	private MeshCollider meshCollider;

	// Token: 0x04000265 RID: 613
	private List<Vector3> verticeList;

	// Token: 0x04000266 RID: 614
	private List<int> faceList;

	// Token: 0x04000267 RID: 615
	private List<Vector2> uvList;

	// Token: 0x04000268 RID: 616
	private List<Vector3> normalsList;

	// Token: 0x04000269 RID: 617
	private List<Color> colorList;

	// Token: 0x0400026A RID: 618
	private List<int> subMeshIdList;

	// Token: 0x0400026B RID: 619
	public ChunkManager _chunkManager;

	// Token: 0x0400026C RID: 620
	private IDictionary<Vector3, int> dictionaryVertexIndex;

	// Token: 0x0400026D RID: 621
	private Color[] matColorTable = new Color[]
	{
		Color.black,
		Color.red,
		Color.green,
		Color.blue
	};

	// Token: 0x0400026E RID: 622
	private int[] matIndexTable = new int[4];

	// Token: 0x0400026F RID: 623
	private int[,] triTable = new int[,]
	{
		{
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 3, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 1, 9, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 8, 3, 9, 8, 1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 10, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 3, 1, 2, 10, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 2, 10, 0, 2, 9, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 8, 3, 2, 10, 8, 10, 9, 8, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 11, 2, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 11, 2, 8, 11, 0, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 9, 0, 2, 3, 11, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 11, 2, 1, 9, 11, 9, 8, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 10, 1, 11, 10, 3, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 10, 1, 0, 8, 10, 8, 11, 10, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 9, 0, 3, 11, 9, 11, 10, 9, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 8, 10, 10, 8, 11, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 7, 8, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 3, 0, 7, 3, 4, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 1, 9, 8, 4, 7, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 1, 9, 4, 7, 1, 7, 3, 1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 10, 8, 4, 7, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 4, 7, 3, 0, 4, 1, 2, 10, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 2, 10, 9, 0, 2, 8, 4, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 10, 9, 2, 9, 7, 2, 7, 3, 7,
			9, 4, -1, -1, -1, -1
		},
		{
			8, 4, 7, 3, 11, 2, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			11, 4, 7, 11, 2, 4, 2, 0, 4, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 0, 1, 8, 4, 7, 2, 3, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 7, 11, 9, 4, 11, 9, 11, 2, 9,
			2, 1, -1, -1, -1, -1
		},
		{
			3, 10, 1, 3, 11, 10, 7, 8, 4, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 11, 10, 1, 4, 11, 1, 0, 4, 7,
			11, 4, -1, -1, -1, -1
		},
		{
			4, 7, 8, 9, 0, 11, 9, 11, 10, 11,
			0, 3, -1, -1, -1, -1
		},
		{
			4, 7, 11, 4, 11, 9, 9, 11, 10, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 5, 4, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 5, 4, 0, 8, 3, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 5, 4, 1, 5, 0, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 5, 4, 8, 3, 5, 3, 1, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 10, 9, 5, 4, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 0, 8, 1, 2, 10, 4, 9, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 2, 10, 5, 4, 2, 4, 0, 2, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 10, 5, 3, 2, 5, 3, 5, 4, 3,
			4, 8, -1, -1, -1, -1
		},
		{
			9, 5, 4, 2, 3, 11, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 11, 2, 0, 8, 11, 4, 9, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 5, 4, 0, 1, 5, 2, 3, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 1, 5, 2, 5, 8, 2, 8, 11, 4,
			8, 5, -1, -1, -1, -1
		},
		{
			10, 3, 11, 10, 1, 3, 9, 5, 4, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 9, 5, 0, 8, 1, 8, 10, 1, 8,
			11, 10, -1, -1, -1, -1
		},
		{
			5, 4, 0, 5, 0, 11, 5, 11, 10, 11,
			0, 3, -1, -1, -1, -1
		},
		{
			5, 4, 8, 5, 8, 10, 10, 8, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 7, 8, 5, 7, 9, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 3, 0, 9, 5, 3, 5, 7, 3, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 7, 8, 0, 1, 7, 1, 5, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 5, 3, 3, 5, 7, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 7, 8, 9, 5, 7, 10, 1, 2, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 1, 2, 9, 5, 0, 5, 3, 0, 5,
			7, 3, -1, -1, -1, -1
		},
		{
			8, 0, 2, 8, 2, 5, 8, 5, 7, 10,
			5, 2, -1, -1, -1, -1
		},
		{
			2, 10, 5, 2, 5, 3, 3, 5, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			7, 9, 5, 7, 8, 9, 3, 11, 2, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 5, 7, 9, 7, 2, 9, 2, 0, 2,
			7, 11, -1, -1, -1, -1
		},
		{
			2, 3, 11, 0, 1, 8, 1, 7, 8, 1,
			5, 7, -1, -1, -1, -1
		},
		{
			11, 2, 1, 11, 1, 7, 7, 1, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 5, 8, 8, 5, 7, 10, 1, 3, 10,
			3, 11, -1, -1, -1, -1
		},
		{
			5, 7, 0, 5, 0, 9, 7, 11, 0, 1,
			0, 10, 11, 10, 0, -1
		},
		{
			11, 10, 0, 11, 0, 3, 10, 5, 0, 8,
			0, 7, 5, 7, 0, -1
		},
		{
			11, 10, 5, 7, 11, 5, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 6, 5, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 3, 5, 10, 6, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 0, 1, 5, 10, 6, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 8, 3, 1, 9, 8, 5, 10, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 6, 5, 2, 6, 1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 6, 5, 1, 2, 6, 3, 0, 8, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 6, 5, 9, 0, 6, 0, 2, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 9, 8, 5, 8, 2, 5, 2, 6, 3,
			2, 8, -1, -1, -1, -1
		},
		{
			2, 3, 11, 10, 6, 5, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			11, 0, 8, 11, 2, 0, 10, 6, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 1, 9, 2, 3, 11, 5, 10, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 10, 6, 1, 9, 2, 9, 11, 2, 9,
			8, 11, -1, -1, -1, -1
		},
		{
			6, 3, 11, 6, 5, 3, 5, 1, 3, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 11, 0, 11, 5, 0, 5, 1, 5,
			11, 6, -1, -1, -1, -1
		},
		{
			3, 11, 6, 0, 3, 6, 0, 6, 5, 0,
			5, 9, -1, -1, -1, -1
		},
		{
			6, 5, 9, 6, 9, 11, 11, 9, 8, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 10, 6, 4, 7, 8, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 3, 0, 4, 7, 3, 6, 5, 10, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 9, 0, 5, 10, 6, 8, 4, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 6, 5, 1, 9, 7, 1, 7, 3, 7,
			9, 4, -1, -1, -1, -1
		},
		{
			6, 1, 2, 6, 5, 1, 4, 7, 8, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 5, 5, 2, 6, 3, 0, 4, 3,
			4, 7, -1, -1, -1, -1
		},
		{
			8, 4, 7, 9, 0, 5, 0, 6, 5, 0,
			2, 6, -1, -1, -1, -1
		},
		{
			7, 3, 9, 7, 9, 4, 3, 2, 9, 5,
			9, 6, 2, 6, 9, -1
		},
		{
			3, 11, 2, 7, 8, 4, 10, 6, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 10, 6, 4, 7, 2, 4, 2, 0, 2,
			7, 11, -1, -1, -1, -1
		},
		{
			0, 1, 9, 4, 7, 8, 2, 3, 11, 5,
			10, 6, -1, -1, -1, -1
		},
		{
			9, 2, 1, 9, 11, 2, 9, 4, 11, 7,
			11, 4, 5, 10, 6, -1
		},
		{
			8, 4, 7, 3, 11, 5, 3, 5, 1, 5,
			11, 6, -1, -1, -1, -1
		},
		{
			5, 1, 11, 5, 11, 6, 1, 0, 11, 7,
			11, 4, 0, 4, 11, -1
		},
		{
			0, 5, 9, 0, 6, 5, 0, 3, 6, 11,
			6, 3, 8, 4, 7, -1
		},
		{
			6, 5, 9, 6, 9, 11, 4, 7, 9, 7,
			11, 9, -1, -1, -1, -1
		},
		{
			10, 4, 9, 6, 4, 10, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 10, 6, 4, 9, 10, 0, 8, 3, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 0, 1, 10, 6, 0, 6, 4, 0, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 3, 1, 8, 1, 6, 8, 6, 4, 6,
			1, 10, -1, -1, -1, -1
		},
		{
			1, 4, 9, 1, 2, 4, 2, 6, 4, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 0, 8, 1, 2, 9, 2, 4, 9, 2,
			6, 4, -1, -1, -1, -1
		},
		{
			0, 2, 4, 4, 2, 6, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 3, 2, 8, 2, 4, 4, 2, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 4, 9, 10, 6, 4, 11, 2, 3, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 2, 2, 8, 11, 4, 9, 10, 4,
			10, 6, -1, -1, -1, -1
		},
		{
			3, 11, 2, 0, 1, 6, 0, 6, 4, 6,
			1, 10, -1, -1, -1, -1
		},
		{
			6, 4, 1, 6, 1, 10, 4, 8, 1, 2,
			1, 11, 8, 11, 1, -1
		},
		{
			9, 6, 4, 9, 3, 6, 9, 1, 3, 11,
			6, 3, -1, -1, -1, -1
		},
		{
			8, 11, 1, 8, 1, 0, 11, 6, 1, 9,
			1, 4, 6, 4, 1, -1
		},
		{
			3, 11, 6, 3, 6, 0, 0, 6, 4, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			6, 4, 8, 11, 6, 8, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			7, 10, 6, 7, 8, 10, 8, 9, 10, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 7, 3, 0, 10, 7, 0, 9, 10, 6,
			7, 10, -1, -1, -1, -1
		},
		{
			10, 6, 7, 1, 10, 7, 1, 7, 8, 1,
			8, 0, -1, -1, -1, -1
		},
		{
			10, 6, 7, 10, 7, 1, 1, 7, 3, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 6, 1, 6, 8, 1, 8, 9, 8,
			6, 7, -1, -1, -1, -1
		},
		{
			2, 6, 9, 2, 9, 1, 6, 7, 9, 0,
			9, 3, 7, 3, 9, -1
		},
		{
			7, 8, 0, 7, 0, 6, 6, 0, 2, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			7, 3, 2, 6, 7, 2, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 3, 11, 10, 6, 8, 10, 8, 9, 8,
			6, 7, -1, -1, -1, -1
		},
		{
			2, 0, 7, 2, 7, 11, 0, 9, 7, 6,
			7, 10, 9, 10, 7, -1
		},
		{
			1, 8, 0, 1, 7, 8, 1, 10, 7, 6,
			7, 10, 2, 3, 11, -1
		},
		{
			11, 2, 1, 11, 1, 7, 10, 6, 1, 6,
			7, 1, -1, -1, -1, -1
		},
		{
			8, 9, 6, 8, 6, 7, 9, 1, 6, 11,
			6, 3, 1, 3, 6, -1
		},
		{
			0, 9, 1, 11, 6, 7, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			7, 8, 0, 7, 0, 6, 3, 11, 0, 11,
			6, 0, -1, -1, -1, -1
		},
		{
			7, 11, 6, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			7, 6, 11, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 0, 8, 11, 7, 6, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 1, 9, 11, 7, 6, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 1, 9, 8, 3, 1, 11, 7, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 1, 2, 6, 11, 7, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 10, 3, 0, 8, 6, 11, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 9, 0, 2, 10, 9, 6, 11, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			6, 11, 7, 2, 10, 3, 10, 8, 3, 10,
			9, 8, -1, -1, -1, -1
		},
		{
			7, 2, 3, 6, 2, 7, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			7, 0, 8, 7, 6, 0, 6, 2, 0, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 7, 6, 2, 3, 7, 0, 1, 9, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 6, 2, 1, 8, 6, 1, 9, 8, 8,
			7, 6, -1, -1, -1, -1
		},
		{
			10, 7, 6, 10, 1, 7, 1, 3, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 7, 6, 1, 7, 10, 1, 8, 7, 1,
			0, 8, -1, -1, -1, -1
		},
		{
			0, 3, 7, 0, 7, 10, 0, 10, 9, 6,
			10, 7, -1, -1, -1, -1
		},
		{
			7, 6, 10, 7, 10, 8, 8, 10, 9, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			6, 8, 4, 11, 8, 6, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 6, 11, 3, 0, 6, 0, 4, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 6, 11, 8, 4, 6, 9, 0, 1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 4, 6, 9, 6, 3, 9, 3, 1, 11,
			3, 6, -1, -1, -1, -1
		},
		{
			6, 8, 4, 6, 11, 8, 2, 10, 1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 10, 3, 0, 11, 0, 6, 11, 0,
			4, 6, -1, -1, -1, -1
		},
		{
			4, 11, 8, 4, 6, 11, 0, 2, 9, 2,
			10, 9, -1, -1, -1, -1
		},
		{
			10, 9, 3, 10, 3, 2, 9, 4, 3, 11,
			3, 6, 4, 6, 3, -1
		},
		{
			8, 2, 3, 8, 4, 2, 4, 6, 2, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 4, 2, 4, 6, 2, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 9, 0, 2, 3, 4, 2, 4, 6, 4,
			3, 8, -1, -1, -1, -1
		},
		{
			1, 9, 4, 1, 4, 2, 2, 4, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 1, 3, 8, 6, 1, 8, 4, 6, 6,
			10, 1, -1, -1, -1, -1
		},
		{
			10, 1, 0, 10, 0, 6, 6, 0, 4, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 6, 3, 4, 3, 8, 6, 10, 3, 0,
			3, 9, 10, 9, 3, -1
		},
		{
			10, 9, 4, 6, 10, 4, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 9, 5, 7, 6, 11, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 3, 4, 9, 5, 11, 7, 6, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 0, 1, 5, 4, 0, 7, 6, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			11, 7, 6, 8, 3, 4, 3, 5, 4, 3,
			1, 5, -1, -1, -1, -1
		},
		{
			9, 5, 4, 10, 1, 2, 7, 6, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			6, 11, 7, 1, 2, 10, 0, 8, 3, 4,
			9, 5, -1, -1, -1, -1
		},
		{
			7, 6, 11, 5, 4, 10, 4, 2, 10, 4,
			0, 2, -1, -1, -1, -1
		},
		{
			3, 4, 8, 3, 5, 4, 3, 2, 5, 10,
			5, 2, 11, 7, 6, -1
		},
		{
			7, 2, 3, 7, 6, 2, 5, 4, 9, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 5, 4, 0, 8, 6, 0, 6, 2, 6,
			8, 7, -1, -1, -1, -1
		},
		{
			3, 6, 2, 3, 7, 6, 1, 5, 0, 5,
			4, 0, -1, -1, -1, -1
		},
		{
			6, 2, 8, 6, 8, 7, 2, 1, 8, 4,
			8, 5, 1, 5, 8, -1
		},
		{
			9, 5, 4, 10, 1, 6, 1, 7, 6, 1,
			3, 7, -1, -1, -1, -1
		},
		{
			1, 6, 10, 1, 7, 6, 1, 0, 7, 8,
			7, 0, 9, 5, 4, -1
		},
		{
			4, 0, 10, 4, 10, 5, 0, 3, 10, 6,
			10, 7, 3, 7, 10, -1
		},
		{
			7, 6, 10, 7, 10, 8, 5, 4, 10, 4,
			8, 10, -1, -1, -1, -1
		},
		{
			6, 9, 5, 6, 11, 9, 11, 8, 9, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 6, 11, 0, 6, 3, 0, 5, 6, 0,
			9, 5, -1, -1, -1, -1
		},
		{
			0, 11, 8, 0, 5, 11, 0, 1, 5, 5,
			6, 11, -1, -1, -1, -1
		},
		{
			6, 11, 3, 6, 3, 5, 5, 3, 1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 10, 9, 5, 11, 9, 11, 8, 11,
			5, 6, -1, -1, -1, -1
		},
		{
			0, 11, 3, 0, 6, 11, 0, 9, 6, 5,
			6, 9, 1, 2, 10, -1
		},
		{
			11, 8, 5, 11, 5, 6, 8, 0, 5, 10,
			5, 2, 0, 2, 5, -1
		},
		{
			6, 11, 3, 6, 3, 5, 2, 10, 3, 10,
			5, 3, -1, -1, -1, -1
		},
		{
			5, 8, 9, 5, 2, 8, 5, 6, 2, 3,
			8, 2, -1, -1, -1, -1
		},
		{
			9, 5, 6, 9, 6, 0, 0, 6, 2, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 5, 8, 1, 8, 0, 5, 6, 8, 3,
			8, 2, 6, 2, 8, -1
		},
		{
			1, 5, 6, 2, 1, 6, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 3, 6, 1, 6, 10, 3, 8, 6, 5,
			6, 9, 8, 9, 6, -1
		},
		{
			10, 1, 0, 10, 0, 6, 9, 5, 0, 5,
			6, 0, -1, -1, -1, -1
		},
		{
			0, 3, 8, 5, 6, 10, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 5, 6, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			11, 5, 10, 7, 5, 11, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			11, 5, 10, 11, 7, 5, 8, 3, 0, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 11, 7, 5, 10, 11, 1, 9, 0, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			10, 7, 5, 10, 11, 7, 9, 8, 1, 8,
			3, 1, -1, -1, -1, -1
		},
		{
			11, 1, 2, 11, 7, 1, 7, 5, 1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 3, 1, 2, 7, 1, 7, 5, 7,
			2, 11, -1, -1, -1, -1
		},
		{
			9, 7, 5, 9, 2, 7, 9, 0, 2, 2,
			11, 7, -1, -1, -1, -1
		},
		{
			7, 5, 2, 7, 2, 11, 5, 9, 2, 3,
			2, 8, 9, 8, 2, -1
		},
		{
			2, 5, 10, 2, 3, 5, 3, 7, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 2, 0, 8, 5, 2, 8, 7, 5, 10,
			2, 5, -1, -1, -1, -1
		},
		{
			9, 0, 1, 5, 10, 3, 5, 3, 7, 3,
			10, 2, -1, -1, -1, -1
		},
		{
			9, 8, 2, 9, 2, 1, 8, 7, 2, 10,
			2, 5, 7, 5, 2, -1
		},
		{
			1, 3, 5, 3, 7, 5, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 7, 0, 7, 1, 1, 7, 5, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 0, 3, 9, 3, 5, 5, 3, 7, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 8, 7, 5, 9, 7, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 8, 4, 5, 10, 8, 10, 11, 8, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			5, 0, 4, 5, 11, 0, 5, 10, 11, 11,
			3, 0, -1, -1, -1, -1
		},
		{
			0, 1, 9, 8, 4, 10, 8, 10, 11, 10,
			4, 5, -1, -1, -1, -1
		},
		{
			10, 11, 4, 10, 4, 5, 11, 3, 4, 9,
			4, 1, 3, 1, 4, -1
		},
		{
			2, 5, 1, 2, 8, 5, 2, 11, 8, 4,
			5, 8, -1, -1, -1, -1
		},
		{
			0, 4, 11, 0, 11, 3, 4, 5, 11, 2,
			11, 1, 5, 1, 11, -1
		},
		{
			0, 2, 5, 0, 5, 9, 2, 11, 5, 4,
			5, 8, 11, 8, 5, -1
		},
		{
			9, 4, 5, 2, 11, 3, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 5, 10, 3, 5, 2, 3, 4, 5, 3,
			8, 4, -1, -1, -1, -1
		},
		{
			5, 10, 2, 5, 2, 4, 4, 2, 0, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 10, 2, 3, 5, 10, 3, 8, 5, 4,
			5, 8, 0, 1, 9, -1
		},
		{
			5, 10, 2, 5, 2, 4, 1, 9, 2, 9,
			4, 2, -1, -1, -1, -1
		},
		{
			8, 4, 5, 8, 5, 3, 3, 5, 1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 4, 5, 1, 0, 5, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			8, 4, 5, 8, 5, 3, 9, 0, 5, 0,
			3, 5, -1, -1, -1, -1
		},
		{
			9, 4, 5, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 11, 7, 4, 9, 11, 9, 10, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 8, 3, 4, 9, 7, 9, 11, 7, 9,
			10, 11, -1, -1, -1, -1
		},
		{
			1, 10, 11, 1, 11, 4, 1, 4, 0, 7,
			4, 11, -1, -1, -1, -1
		},
		{
			3, 1, 4, 3, 4, 8, 1, 10, 4, 7,
			4, 11, 10, 11, 4, -1
		},
		{
			4, 11, 7, 9, 11, 4, 9, 2, 11, 9,
			1, 2, -1, -1, -1, -1
		},
		{
			9, 7, 4, 9, 11, 7, 9, 1, 11, 2,
			11, 1, 0, 8, 3, -1
		},
		{
			11, 7, 4, 11, 4, 2, 2, 4, 0, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			11, 7, 4, 11, 4, 2, 8, 3, 4, 3,
			2, 4, -1, -1, -1, -1
		},
		{
			2, 9, 10, 2, 7, 9, 2, 3, 7, 7,
			4, 9, -1, -1, -1, -1
		},
		{
			9, 10, 7, 9, 7, 4, 10, 2, 7, 8,
			7, 0, 2, 0, 7, -1
		},
		{
			3, 7, 10, 3, 10, 2, 7, 4, 10, 1,
			10, 0, 4, 0, 10, -1
		},
		{
			1, 10, 2, 8, 7, 4, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 9, 1, 4, 1, 7, 7, 1, 3, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 9, 1, 4, 1, 7, 0, 8, 1, 8,
			7, 1, -1, -1, -1, -1
		},
		{
			4, 0, 3, 7, 4, 3, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			4, 8, 7, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 10, 8, 10, 11, 8, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 0, 9, 3, 9, 11, 11, 9, 10, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 1, 10, 0, 10, 8, 8, 10, 11, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 1, 10, 11, 3, 10, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 2, 11, 1, 11, 9, 9, 11, 8, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 0, 9, 3, 9, 11, 1, 2, 9, 2,
			11, 9, -1, -1, -1, -1
		},
		{
			0, 2, 11, 8, 0, 11, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			3, 2, 11, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 3, 8, 2, 8, 10, 10, 8, 9, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			9, 10, 2, 0, 9, 2, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			2, 3, 8, 2, 8, 10, 0, 1, 8, 1,
			10, 8, -1, -1, -1, -1
		},
		{
			1, 10, 2, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			1, 3, 8, 9, 1, 8, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 9, 1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			0, 3, 8, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		},
		{
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1
		}
	};

	// Token: 0x04000270 RID: 624
	private Vector3[] edgePositionTable = new Vector3[]
	{
		new Vector3(0.5f, 0f, 1f),
		new Vector3(1f, 0f, 0.5f),
		new Vector3(0.5f, 0f, 0f),
		new Vector3(0f, 0f, 0.5f),
		new Vector3(0.5f, 1f, 1f),
		new Vector3(1f, 1f, 0.5f),
		new Vector3(0.5f, 1f, 0f),
		new Vector3(0f, 1f, 0.5f),
		new Vector3(0f, 0.5f, 1f),
		new Vector3(1f, 0.5f, 1f),
		new Vector3(1f, 0.5f, 0f),
		new Vector3(0f, 0.5f, 0f)
	};
}
