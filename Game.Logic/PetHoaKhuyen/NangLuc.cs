using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x02000184 RID: 388
	public class NangLuc : BasePetEffect
	{
		// Token: 0x06000C20 RID: 3104 RVA: 0x00048CC0 File Offset: 0x00046EC0
		public NangLuc(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.NangLuc, elementID)
		{
			this.int_1 = count - 1;
			this.int_2 = ((probability == -1) ? 10000 : probability);
			this.int_0 = type;
			this.int_3 = delay;
			this.int_4 = skillId;
			this.elementID_ = elementID;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00048D3C File Offset: 0x00046F3C
		private void method_0(Living living_0)
		{
			bool flag = this.rand.Next(10000) < this.int_2 && living_0.PetEffects.CurrentUseSkill == this.int_4;
			if (flag)
			{
				living_0.PetEffectTrigger = true;
				living_0.Game.method_4(living_0, base.Info, true);
				living_0.Game.UpdateWind(living_0.Game.Wind * -1f, true);
				new NangLucEQ(2, this.int_4, base.Info.ID.ToString()).Start(living_0);
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00048DDD File Offset: 0x00046FDD
		protected override void OnAttachedToPlayer(Player player)
		{
			player.PlayerBuffSkillPet += new PlayerEventHandle(this.method_0);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00048DF3 File Offset: 0x00046FF3
		protected override void OnRemovedFromPlayer(Player player)
		{
			player.PlayerBuffSkillPet -= new PlayerEventHandle(this.method_0);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00048E0C File Offset: 0x0004700C
		public override bool Start(Living living)
		{
			NangLuc nangLuc = living.PetEffectList.GetOfType(ePetEffectType.NangLuc) as NangLuc;
			bool flag = nangLuc != null;
			bool result;
			if (flag)
			{
				nangLuc.int_2 = ((this.int_2 > nangLuc.int_2) ? this.int_2 : nangLuc.int_2);
				result = true;
			}
			else
			{
				result = base.Start(living);
			}
			return result;
		}

		// Token: 0x04000C23 RID: 3107
		private int int_0 = 0;

		// Token: 0x04000C24 RID: 3108
		private int int_1 = 0;

		// Token: 0x04000C25 RID: 3109
		private int int_2 = 0;

		// Token: 0x04000C26 RID: 3110
		private int int_3 = 0;

		// Token: 0x04000C27 RID: 3111
		private int int_4 = 0;

		// Token: 0x04000C28 RID: 3112
		private string elementID_;
	}
}
