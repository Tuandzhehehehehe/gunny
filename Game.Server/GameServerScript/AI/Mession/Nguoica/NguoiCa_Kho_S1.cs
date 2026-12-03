using Game.Logic;
using Game.Logic.AI;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.Messions
{

	public class NguoiCa_Kho_S1 : AMissionControl
	{
		private SimpleBoss boss = null;

		private SimpleNpc Bongbong = null;

		private SimpleNpc CuaBien = null;

		private int cuabienID = 2003101;

		private int cuagaiID = 2003102;

		private int bongbongId = 2002103;

		private int bossID = 2003104;

		private int kill = 0;

		private PhysicalObj m_moive;

		private PhysicalObj m_front;

		private PhysicalObj physicalObj_0;

		private PhysicalObj physicalObj_1;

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
			int[] npcIds = new int[4] { bossID, bongbongId, cuabienID, cuagaiID };
			int[] npcIds2 = new int[4] { bossID, bongbongId, cuabienID, cuagaiID };
			base.Game.LoadResources(npcIds);
			base.Game.LoadNpcGameOverResources(npcIds2);
			base.Game.AddLoadingFile(2, "image/map/1076/objects/1076MapAsset.swf", "com.mapobject.asset.WaveAsset_01_left");
			base.Game.AddLoadingFile(2, "image/map/1076/objects/1076MapAsset.swf", "com.mapobject.asset.WaveAsset_01_right");
			base.Game.SetMap(1504);
		}

		public override void OnStartGame()
		{
			base.OnStartGame();
			base.Game.IsBossWar = "2002103";
			LivingConfig livingConfig = base.Game.BaseLivingConfig();
			livingConfig.IsFly = true;
			LivingConfig livingConfig2 = base.Game.BaseLivingConfig();
			livingConfig2.IsFly = true;
			boss = base.Game.CreateBoss(bossID, 1310, 629, -1, 1, "", livingConfig);
			Bongbong = base.Game.CreateNpc(bongbongId, 1295, 500, 1, -1, livingConfig);
			physicalObj_0 = base.Game.CreatePhysicalObj(1205, 500, "wallLeft", "", "1", 1, 1, 0);
			physicalObj_1 = base.Game.CreatePhysicalObj(1385, 500, "wallRight", "", "1", 1, 1, 0);
			physicalObj_0.CanPenetrate = false;
			physicalObj_1.CanPenetrate = false;
			physicalObj_0.SetRect(-115, -169, 150, 400);
			physicalObj_1.SetRect(-10, -175, 160, 450);
			boss.SetRelateDemagemRect(boss.NpcInfo.X, boss.NpcInfo.Y, boss.NpcInfo.Width, boss.NpcInfo.Height);
			CuaBien = base.Game.CreateNpc(cuabienID, 629, 403, 1, 1);
		}

		public override void OnNewTurnStarted()
		{
		}

		public override void OnBeginNewTurn()
		{
			base.OnBeginNewTurn();
			if (CuaBien != null && !CuaBien.IsLiving)
			{
				CuaBien = base.Game.CreateNpc(cuabienID, 629, 403, 1, 1);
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