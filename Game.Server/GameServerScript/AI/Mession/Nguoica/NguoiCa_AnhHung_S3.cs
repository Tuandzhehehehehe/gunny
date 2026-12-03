using Game.Logic.AI;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.Messions
{

	public class NguoiCa_AnhHung_S3 : AMissionControl
	{
		private SimpleNpc ChienSi1 = null;

		private SimpleNpc ChienSi2 = null;

		private SimpleNpc Phasu = null;

		private SimpleNpc ThayTe = null;

		private int chiensiId = 2004108;

		private int phapsuid = 2004109;

		private int thayteid = 2004110;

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
			int[] npcIds = new int[3] { phapsuid, chiensiId, thayteid };
			int[] npcIds2 = new int[3] { phapsuid, chiensiId, thayteid };
			base.Game.LoadResources(npcIds);
			base.Game.LoadNpcGameOverResources(npcIds2);
			base.Game.AddLoadingFile(1, "bombs/632.swf", "tank.resource.bombs.Bomb632");
			base.Game.SetMap(1506);
		}

		public override void OnStartGame()
		{
			base.OnStartGame();
			ChienSi1 = base.Game.CreateNpc(chiensiId, 1375, 476, 1, -1);
			ChienSi2 = base.Game.CreateNpc(chiensiId, 1533, 407, 1, -1);
			Phasu = base.Game.CreateNpc(phapsuid, 1362, 1027, 1, -1);
			ThayTe = base.Game.CreateNpc(thayteid, 1507, 997, 1, -1);
		}

		public override void OnNewTurnStarted()
		{
		}

		public override void OnBeginNewTurn()
		{
			base.OnBeginNewTurn();
		}

		public override bool CanGameOver()
		{
			if (ChienSi1 != null && !ChienSi1.IsLiving && ChienSi2 != null && !ChienSi2.IsLiving && ThayTe != null && !ThayTe.IsLiving && Phasu != null && !Phasu.IsLiving)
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
			if (ChienSi1 != null && !ChienSi1.IsLiving && ChienSi2 != null && !ChienSi2.IsLiving && ThayTe != null && !ThayTe.IsLiving && Phasu != null && !ThayTe.IsLiving)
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
