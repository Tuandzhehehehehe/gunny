using System;
using Bussiness;
using Game.Logic.Actions;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x02000185 RID: 389
	public class NangLucEQ : AbstractPetEffect
	{
		// Token: 0x06000C25 RID: 3109 RVA: 0x00048E6F File Offset: 0x0004706F
		public NangLucEQ(int count, int skilId, string elementID) : base(ePetEffectType.ContinueDamageEffect, elementID)
		{
			this.int_0 = count;
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00048E8C File Offset: 0x0004708C
		private void method_0(Player player_0)
		{
			bool flag = player_0.CurrentBall.ID == 3;
			if (flag)
			{
				this.Stop();
			}
			else
			{
				player_0.Game.AddAction(new LivingSayAction(player_0, LanguageMgr.GetTranslation("AddBombEquipEffect.msg", new object[0]), 9, 0, 1000));
				player_0.Game.method_53(player_0, LanguageMgr.GetTranslation("AttackEffect.Success", new object[0]));
				this.bool_0 = false;
				player_0.ShootCount += this.int_0;
				this.Stop();
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00048F20 File Offset: 0x00047120
		private void method_1(Living living_0)
		{
			bool flag = !(living_0 as Player).CurrentBall.IsSpecial();
			if (flag)
			{
				this.bool_0 = true;
				living_0.AttackGemLimit = 4;
				this.IsTrigger = true;
				Player player = living_0 as Player;
				player.ShootCount += this.int_0;
				living_0.EffectTrigger = true;
				player.Game.AddAction(new LivingSayAction(player, LanguageMgr.GetTranslation("AddBombEquipEffect.msg", new object[0]), 9, 0, 1000));
				player.Game.method_53(player, LanguageMgr.GetTranslation("AttackEffect.Success", new object[0]));
				this.Stop();
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00048FD0 File Offset: 0x000471D0
		public override void OnAttached(Living player)
		{
			Player player2 = player as Player;
			player2.BeginAttacking += this.method_1;
			player2.PlayerShoot += this.method_0;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0004900C File Offset: 0x0004720C
		public override void OnRemoved(Living player)
		{
			Player player2 = player as Player;
			player2.BeginAttacking -= this.method_1;
			player2.PlayerShoot -= this.method_0;
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00049048 File Offset: 0x00047248
		public override bool Start(Living living)
		{
			NangLucEQ nangLucEQ = living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) as NangLucEQ;
			bool flag = nangLucEQ != null;
			bool result;
			if (flag)
			{
				nangLucEQ.int_0 = this.int_0;
				result = true;
			}
			else
			{
				result = base.Start(living);
			}
			return result;
		}

		// Token: 0x04000C29 RID: 3113
		private int int_0;

		// Token: 0x04000C2A RID: 3114
		private int chieusatthuong;

		// Token: 0x04000C2B RID: 3115
		private bool bool_0 = false;
	}
}
