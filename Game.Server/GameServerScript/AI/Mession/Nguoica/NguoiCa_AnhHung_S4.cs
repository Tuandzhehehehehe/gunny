using System.Collections.Generic;
using Game.Logic;
using Game.Logic.AI;
using Game.Logic.Effects;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.Messions
{

	public class NguoiCa_AnhHung_S4 : AMissionControl
	{
		private SimpleBoss boss = null;

		private Physics tuongboss = null;

		private Physics khoidoctrai = null;

		private Physics khoidocphai = null;

		private int tuongId = 2002111;

		private int bossId = 2004112;

		private int cuaruongId = 2004113;

		private int doiId = 2004114;

		private int kill = 0;

		private PhysicalObj m_moive;

		private PhysicalObj m_front;

		private bool TaoQua = false;

		private int m_bloodReduce = 200;

		public override int CalculateScoreGrade(int score)
		{
			base.CalculateScoreGrade(score);
			if (score > 1750)
			{
				return 3;
			}
			if (score > 1675)
			{
				return 2;
			}
			if (score > 1600)
			{
				return 1;
			}
			return 0;
		}

		public override void OnMoving()
		{
			base.OnMoving();
		}

		public override void OnPrepareNewSession()
		{
			base.OnPrepareNewSession();
			int[] npcIds = new int[4] { cuaruongId, bossId, doiId, tuongId };
			int[] npcIds2 = new int[4] { cuaruongId, bossId, doiId, tuongId };
			base.Game.LoadResources(npcIds);
			base.Game.LoadNpcGameOverResources(npcIds2);
			base.Game.AddLoadingFile(2, "image/game/effect/7/du.swf", "asset.game.seven.du");
			base.Game.SetMap(1507);
		}

		public override void OnStartGame()
		{
			base.OnStartGame();
			base.Game.CreateNpc(cuaruongId, 330, 376, 1, -1);
			base.Game.CreateNpc(cuaruongId, 857, 150, 1, -1);
			base.Game.CreateNpc(cuaruongId, 1377, 152, 1, -1);
			LivingConfig livingConfig = base.Game.BaseLivingConfig();
			livingConfig.isShowBlood = false;
			livingConfig.isShowSmallMapPoint = false;
			tuongboss = base.Game.CreateNpc(tuongId, 1116, 750, 1, -1, livingConfig);
			tuongboss.BanXuyenThau = true;
		}

		public override void OnNewTurnStarted()
		{
		}

		public override void OnBeginNewTurn()
		{
			base.OnBeginNewTurn();
			LivingConfig livingConfig = base.Game.BaseLivingConfig();
			livingConfig.IsFly = true;
			if (base.Game.FindAllNpcByName("Cua Rương").Count == 0)
			{
				if (boss == null)
				{
					base.Game.RemoveLiving2(tuongboss.Id);
					boss = base.Game.CreateBoss(bossId, 1116, 750, -1, 1, "");
					base.Game.CreateNpc(doiId, base.Game.dieX + 70, base.Game.dieY - 50, 1, -1, livingConfig);
					base.Game.CreateNpc(doiId, base.Game.dieX - 70, base.Game.dieY - 50, 1, -1, livingConfig);
				}
			}
			else
			{
				int count = base.Game.FindAllNpc2().Count;
				if (count == 3 && !TaoQua)
				{
					TaoQua = true;
					SimpleNpc simpleNpc = base.Game.CreateNpc(doiId, base.Game.dieX + 70, base.Game.dieY - 50, 1, -1, livingConfig);
					SimpleNpc simpleNpc2 = base.Game.CreateNpc(doiId, base.Game.dieX - 70, base.Game.dieY - 50, 1, -1, livingConfig);
					base.Game.CreateNpc(cuaruongId, 1865, 354, 1, -1);
					khoidoctrai = base.Game.Createlayer(553, 777, "khoidoctrai", "asset.game.seven.du", "", 1, 1);
					khoidocphai = base.Game.Createlayer(1661, 777, "khoidocphai", "asset.game.seven.du", "", 1, 1);
					foreach (Player allLivingPlayer in base.Game.GetAllLivingPlayers())
					{
						if ((allLivingPlayer.X > 371 && allLivingPlayer.X < 699) || (allLivingPlayer.X > 1474 && allLivingPlayer.X < 1836))
						{
							allLivingPlayer.AddEffect(new ContinueReduceGreenBloodEffect(5, m_bloodReduce, allLivingPlayer), 1500);
						}
					}
				}
			}
			List<Player> allLivingPlayers = base.Game.GetAllLivingPlayers();
			foreach (Player item in allLivingPlayers)
			{
				if (item.Y < 404)
				{
					item.Die();
					item.IsLiving = false;
				}
				if (((item.X > 371 && item.X < 699) || (item.X > 1474 && item.X < 1836)) && khoidocphai != null)
				{
					item.AddEffect(new ContinueReduceGreenBloodEffect(5, m_bloodReduce, item), 1500);
				}
			}
		}

		public override bool CanGameOver()
		{
			if (boss != null && !boss.IsLiving)
			{
				kill++;
				return true;
			}
			return false;
		}

		public override int UpdateUIData()
		{
			base.UpdateUIData();
			return kill;
		}

		public override void OnGameOver()
		{
			base.OnGameOver();
			if (boss != null && !boss.IsLiving)
			{
				base.Game.IsWin = true;
			}
			else
			{
				base.Game.IsWin = false;
			}
		}
	}
}
