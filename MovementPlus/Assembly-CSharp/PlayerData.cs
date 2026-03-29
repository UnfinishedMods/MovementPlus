using System;

// Token: 0x02000054 RID: 84
[Serializable]
public class PlayerData
{
	// Token: 0x040002A9 RID: 681
	public bool doubleJumpBought;

	// Token: 0x040002AA RID: 682
	public bool doubleJumpEquiped;

	// Token: 0x040002AB RID: 683
	public bool clownShoesBought;

	// Token: 0x040002AC RID: 684
	public bool clownShoesEquiped;

	// Token: 0x040002AD RID: 685
	public bool graplingHookBought;

	// Token: 0x040002AE RID: 686
	public bool graplingHoonkEquiped;

	// Token: 0x040002AF RID: 687
	public bool visualEffectBought;

	// Token: 0x040002B0 RID: 688
	public bool visualEffectEquiped;

	// Token: 0x040002B1 RID: 689
	public LevelData[] levels = new LevelData[25];
}
