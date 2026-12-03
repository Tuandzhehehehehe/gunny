using Game.Base.Packets;
using Game.Server.Managers;

namespace Game.Server.Packets.Client
{
	[PacketHandler((byte)ePackageType.GET_SIGNAWARD, "场景用户离开")]
	public class SignAwardHandler : IPacketHandler
	{
		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			int dailyLog = packet.ReadInt();
			string message = "Nhận thưởng quà điểm danh tích lũy thành công! (+150 EXP VIP)";
			if (AwardMgr.AddSignAwards(client.Player, dailyLog))
			{
				client.Player.AddExpVip(150);
				client.Out.SendMessage(eMessageType.GM_NOTICE, message);
			}
			return 0;
		}
	}
}
