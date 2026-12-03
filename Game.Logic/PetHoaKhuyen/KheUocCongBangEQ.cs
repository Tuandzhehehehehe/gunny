using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x02000181 RID: 385
	public class KheUocCongBangEQ : AbstractPetEffect
	{
		// Token: 0x06000C11 RID: 3089 RVA: 0x000488FB File Offset: 0x00046AFB
		public KheUocCongBangEQ(int count, int skilId, string elementID) : base(ePetEffectType.ContinueDamageEffect, elementID)
		{
			this.int_0 = count;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00048910 File Offset: 0x00046B10
		private void method_0(Living hientai)
		{
			bool flag = this.int_0 <= 0;
			if (flag)
			{
				this.Stop();
			}
			else
			{
				this.int_0--;
				Player player = hientai as Player;
				player.Energy -= player.Energy / 2;
				player.AddPetMP(20);
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0004896F File Offset: 0x00046B6F
		public override void OnAttached(Living player)
		{
			player.BeginSelfTurn += this.method_0;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00048985 File Offset: 0x00046B85
		public override void OnRemoved(Living player)
		{
			player.BeginSelfTurn -= this.method_0;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0004899C File Offset: 0x00046B9C
		public override bool Start(Living living)
		{
			KheUocCongBangEQ kheUocCongBangEQ = living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) as KheUocCongBangEQ;
			bool flag = kheUocCongBangEQ != null;
			bool result;
			if (flag)
			{
				kheUocCongBangEQ.int_0 = this.int_0;
				result = true;
			}
			else
			{
				result = base.Start(living);
			}
			return result;
		}

		// Token: 0x04000C19 RID: 3097
		private int int_0;

		// Token: 0x04000C1A RID: 3098
		private int chieusatthuong;
	}
}
