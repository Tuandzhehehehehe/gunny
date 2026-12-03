using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x02000179 RID: 377
	public class BanNgayXauXeEQ : AbstractPetEffect
	{
		// Token: 0x06000BE8 RID: 3048 RVA: 0x00047A38 File Offset: 0x00045C38
		public BanNgayXauXeEQ(int count, int skilId, string elementID) : base(ePetEffectType.ContinueDamageEffect, elementID)
		{
			this.int_0 = count;
			switch (skilId)
			{
			case 563:
				break;
			case 564:
				goto IL_7A;
			case 565:
				goto IL_84;
			default:
				if (skilId == 596)
				{
					goto IL_84;
				}
				switch (skilId)
				{
				case 612:
					goto IL_7A;
				case 613:
					return;
				case 614:
					this.phantramtrumau = 3;
					return;
				case 615:
					break;
				case 616:
					this.phantramtrumau = 5;
					return;
				default:
					return;
				}
				break;
			}
			this.phantramtrumau = 4;
			return;
			IL_7A:
			this.phantramtrumau = 6;
			return;
			IL_84:
			this.phantramtrumau = 8;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00047AD4 File Offset: 0x00045CD4
		private void method_0(Living hientai)
		{
			bool flag = this.int_0 <= 0;
			if (flag)
			{
				this.Stop();
				hientai.HoaKhuyen_TruMauPixel = false;
				hientai.HoaKhuyen_PhanTramTruMauPixel = 0;
			}
			else
			{
				hientai.HoaKhuyen_TruMauPixel = true;
				hientai.HoaKhuyen_PhanTramTruMauPixel = this.phantramtrumau;
				foreach (Player player in hientai.Game.GetAllEnemyPlayersByPixel(hientai, 300))
				{
					int value = Convert.ToInt32((float)player.Blood * ((float)hientai.HoaKhuyen_PhanTramTruMauPixel / 100f));
					player.ReduceBlood(value);
				}
				this.int_0--;
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00047BA4 File Offset: 0x00045DA4
		public override void OnAttached(Living player)
		{
			player.BeginSelfTurn += this.method_0;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00047BBA File Offset: 0x00045DBA
		public override void OnRemoved(Living player)
		{
			player.BeginSelfTurn -= this.method_0;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00047BD0 File Offset: 0x00045DD0
		public override bool Start(Living living)
		{
			BanNgayXauXeEQ banNgayXauXeEQ = living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) as BanNgayXauXeEQ;
			bool flag = banNgayXauXeEQ != null;
			bool result;
			if (flag)
			{
				banNgayXauXeEQ.int_0 = this.int_0;
				result = true;
			}
			else
			{
				result = base.Start(living);
			}
			return result;
		}

		// Token: 0x04000BF0 RID: 3056
		private int int_0;

		// Token: 0x04000BF1 RID: 3057
		private int phantramtrumau;
	}
}
