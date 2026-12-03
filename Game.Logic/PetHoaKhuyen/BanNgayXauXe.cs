using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x02000178 RID: 376
	public class BanNgayXauXe : BasePetEffect
	{
		// Token: 0x06000BE3 RID: 3043 RVA: 0x000478B8 File Offset: 0x00045AB8
		public BanNgayXauXe(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.BanNgayXauXe, elementID)
		{
			this.int_1 = count - 1;
			this.int_2 = ((probability == -1) ? 10000 : probability);
			this.int_0 = type;
			this.int_3 = delay;
			this.int_4 = skillId;
			this.elementID_ = elementID;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00047934 File Offset: 0x00045B34
		private void method_0(Living living_0)
		{
			bool flag = this.rand.Next(10000) < this.int_2 && living_0.PetEffects.CurrentUseSkill == this.int_4;
			if (flag)
			{
				living_0.PetEffectTrigger = true;
				new BanNgayXauXeEQ(this.int_1, this.int_4, base.Info.ID.ToString()).Start(living_0);
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000479A8 File Offset: 0x00045BA8
		protected override void OnAttachedToPlayer(Player player)
		{
			player.PlayerBuffSkillPet += new PlayerEventHandle(this.method_0);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000479BE File Offset: 0x00045BBE
		protected override void OnRemovedFromPlayer(Player player)
		{
			player.PlayerBuffSkillPet -= new PlayerEventHandle(this.method_0);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x000479D4 File Offset: 0x00045BD4
		public override bool Start(Living living)
		{
			BanNgayXauXe banNgayXauXe = living.PetEffectList.GetOfType(ePetEffectType.BanNgayXauXe) as BanNgayXauXe;
			bool flag = banNgayXauXe != null;
			bool result;
			if (flag)
			{
				banNgayXauXe.int_2 = ((this.int_2 > banNgayXauXe.int_2) ? this.int_2 : banNgayXauXe.int_2);
				result = true;
			}
			else
			{
				result = base.Start(living);
			}
			return result;
		}

		// Token: 0x04000BEA RID: 3050
		private int int_0 = 0;

		// Token: 0x04000BEB RID: 3051
		private int int_1 = 0;

		// Token: 0x04000BEC RID: 3052
		private int int_2 = 0;

		// Token: 0x04000BED RID: 3053
		private int int_3 = 0;

		// Token: 0x04000BEE RID: 3054
		private int int_4 = 0;

		// Token: 0x04000BEF RID: 3055
		private string elementID_;
	}
}
