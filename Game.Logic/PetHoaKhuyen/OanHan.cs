using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x02000186 RID: 390
	public class OanHan : BasePetEffect
	{
		// Token: 0x06000C2B RID: 3115 RVA: 0x00049094 File Offset: 0x00047294
		public OanHan(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.OanHan, elementID)
		{
			this.int_1 = count - 1;
			this.int_2 = ((probability == -1) ? 10000 : probability);
			this.int_0 = type;
			this.int_3 = delay;
			this.int_4 = skillId;
			this.elementID_ = elementID;
			if (skillId != 583)
			{
				if (skillId == 628)
				{
					this.SoLanChiuSatThuong = 25.0;
				}
			}
			else
			{
				this.SoLanChiuSatThuong = 20.0;
			}
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00049168 File Offset: 0x00047368
		private void method_0(Living nguoidanh, Living nguoibidanh, ref int int_5, ref int int_6)
		{
			Player player = nguoibidanh as Player;
			player.SoLanChiuSatThuong++;
			bool flag = (double)player.SoLanChiuSatThuong == this.SoLanChiuSatThuong;
			if (flag)
			{
				player.AddPetMP(20);
				player.SoLanChiuSatThuong = 0;
			}
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000491B0 File Offset: 0x000473B0
		private void method_1(Living living_0)
		{
			Player player = living_0 as Player;
			player.SoLanDungKyNang++;
			bool flag = (double)player.SoLanDungKyNang == this.SoLanDungKyNang;
			if (flag)
			{
				player.AddPetMP(20);
				player.SoLanDungKyNang = 0;
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x000491F8 File Offset: 0x000473F8
		protected override void OnAttachedToPlayer(Player player)
		{
			player.BeforeTakeDamage += this.method_0;
			player.PlayerBuffSkillPet += new PlayerEventHandle(this.method_1);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00049221 File Offset: 0x00047421
		protected override void OnRemovedFromPlayer(Player player)
		{
			player.BeforeTakeDamage -= this.method_0;
			player.PlayerBuffSkillPet -= new PlayerEventHandle(this.method_1);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0004924C File Offset: 0x0004744C
		public override bool Start(Living living)
		{
			OanHan oanHan = living.PetEffectList.GetOfType(ePetEffectType.OanHan) as OanHan;
			bool flag = oanHan != null;
			bool result;
			if (flag)
			{
				oanHan.int_2 = ((this.int_2 > oanHan.int_2) ? this.int_2 : oanHan.int_2);
				result = true;
			}
			else
			{
				result = base.Start(living);
			}
			return result;
		}

		// Token: 0x04000C2C RID: 3116
		private int int_0 = 0;

		// Token: 0x04000C2D RID: 3117
		private int int_1 = 0;

		// Token: 0x04000C2E RID: 3118
		private int int_2 = 0;

		// Token: 0x04000C2F RID: 3119
		private int int_3 = 0;

		// Token: 0x04000C30 RID: 3120
		private int int_4 = 0;

		// Token: 0x04000C31 RID: 3121
		private double SoLanChiuSatThuong = 0.0;

		// Token: 0x04000C32 RID: 3122
		private double SoLanDungKyNang = 0.0;

		// Token: 0x04000C33 RID: 3123
		private string elementID_;
	}
}
