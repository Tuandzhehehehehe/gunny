using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x02000180 RID: 384
	public class KheUocCongBang : BasePetEffect
	{
		// Token: 0x06000C0C RID: 3084 RVA: 0x00048768 File Offset: 0x00046968
		public KheUocCongBang(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.KheUocCongBang, elementID)
		{
			this.int_1 = count - 1;
			this.int_2 = ((probability == -1) ? 10000 : probability);
			this.int_0 = type;
			this.int_3 = delay;
			this.int_4 = skillId;
			this.elementID_ = elementID;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000487E4 File Offset: 0x000469E4
		private void method_0(Living living_0)
		{
			bool flag = this.rand.Next(10000) < this.int_2 && living_0.PetEffects.CurrentUseSkill == this.int_4;
			if (flag)
			{
				living_0.PetEffectTrigger = true;
				living_0.Game.method_4(living_0, base.Info, true);
				new KheUocCongBangEQ(this.int_1, this.int_4, base.Info.ID.ToString()).Start(living_0);
			}
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0004886C File Offset: 0x00046A6C
		protected override void OnAttachedToPlayer(Player player)
		{
			player.PlayerBuffSkillPet += new PlayerEventHandle(this.method_0);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00048882 File Offset: 0x00046A82
		protected override void OnRemovedFromPlayer(Player player)
		{
			player.PlayerBuffSkillPet -= new PlayerEventHandle(this.method_0);
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00048898 File Offset: 0x00046A98
		public override bool Start(Living living)
		{
			KheUocCongBang kheUocCongBang = living.PetEffectList.GetOfType(ePetEffectType.KheUocCongBang) as KheUocCongBang;
			bool flag = kheUocCongBang != null;
			bool result;
			if (flag)
			{
				kheUocCongBang.int_2 = ((this.int_2 > kheUocCongBang.int_2) ? this.int_2 : kheUocCongBang.int_2);
				result = true;
			}
			else
			{
				result = base.Start(living);
			}
			return result;
		}

		// Token: 0x04000C13 RID: 3091
		private int int_0 = 0;

		// Token: 0x04000C14 RID: 3092
		private int int_1 = 0;

		// Token: 0x04000C15 RID: 3093
		private int int_2 = 0;

		// Token: 0x04000C16 RID: 3094
		private int int_3 = 0;

		// Token: 0x04000C17 RID: 3095
		private int int_4 = 0;

		// Token: 0x04000C18 RID: 3096
		private string elementID_;
	}
}
