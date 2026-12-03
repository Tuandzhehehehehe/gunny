using Game.Logic;
using Game.Logic.AI;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.Messions
{

	public class NguoiCa_AnhHung_S2 : AMissionControl
	{
		private SimpleBoss boss = null;

		private SimpleNpc Cotbuom = null;

		private SimpleNpc k1 = null;

		private SimpleNpc k2 = null;

		private SimpleNpc k3 = null;

		private SimpleNpc k4 = null;

		private int kenkenId = 2004105;

		private int bossID = 2004106;

		private int cotbuomID = 2004107;

		private int kill = 0;

		private PhysicalObj m_moive;

		private PhysicalObj m_front;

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
			Player[] allPlayers = base.Game.GetAllPlayers();
			Player[] array = allPlayers;
			foreach (Player player in array)
			{
				if (player.X > 1067)
				{
					player.ReducedBlood(99999999);
					player.IsLiving = false;
				}
			}
		}

		public override void OnPrepareNewSession()
		{
			base.OnPrepareNewSession();
			int[] npcIds = new int[3] { bossID, kenkenId, cotbuomID };
			int[] npcIds2 = new int[3] { bossID, kenkenId, cotbuomID };
			base.Game.LoadResources(npcIds);
			base.Game.LoadNpcGameOverResources(npcIds2);
			base.Game.SetMap(1505);
		}

		public override void OnStartGame()
		{
			base.OnStartGame();
			base.Game.IsBossWar = "2002103";
			LivingConfig livingConfig = base.Game.BaseLivingConfig();
			livingConfig.IsFly = true;
			LivingConfig livingConfig2 = base.Game.BaseLivingConfig();
			livingConfig2.IsFly = true;
			base.Game.SendFreeFocus(1802, 1017, 1, 0, 5000);
			boss = base.Game.CreateBoss(bossID, 1767, 1291, -1, 1, "", livingConfig);
			boss.Say("Các ngươi sẽ vào bụng cá hết", 1, 0);
			boss.CallFuction(taocotbuom, 5000);
			boss.SetRelateDemagemRect(boss.NpcInfo.X, boss.NpcInfo.Y, boss.NpcInfo.Width, boss.NpcInfo.Height);
			Call();
		}

		public void taocotbuom()
		{
			Cotbuom = base.Game.CreateNpc(cotbuomID, 743, 351, 1, -1);
			Cotbuom.Say("Không được bắn ta, nếu không thuyền sẽ chìm", 1, 1000);
		}

		public override void OnNewTurnStarted()
		{
		}

		public override void OnBeginNewTurn()
		{
			base.OnBeginNewTurn();
		}

		private void Call()
		{
			LivingConfig livingConfig = base.Game.BaseLivingConfig();
			livingConfig.IsFly = true;
			k1 = base.Game.CreateNpc(kenkenId, 1345, 398, 1, -1, livingConfig);
			k2 = base.Game.CreateNpc(kenkenId, 1535, 320, 1, -1, livingConfig);
			k3 = base.Game.CreateNpc(kenkenId, 1793, 385, 1, -1, livingConfig);
			k4 = base.Game.CreateNpc(kenkenId, 1911, 510, 1, -1, livingConfig);
		}

		public override bool CanGameOver()
		{
			if ((boss != null && !boss.IsLiving) || (Cotbuom != null && !Cotbuom.IsLiving))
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
