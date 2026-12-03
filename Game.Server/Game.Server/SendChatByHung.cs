using System;
using Game.Server.Packets.Client;

namespace Game.Server.Game.Server
{
	public class SendChatByHung
	{
		public void SendChat()
		{
			for (int i = 0; i <= 23; i++)
			{
				if (DateTime.Now.Hour == i && (DateTime.Now.Minute == 0 || DateTime.Now.Minute == 15))
				{
					GameClient[] allClients = GameServer.Instance.GetAllClients();
					SceneChatHandler sceneChatHandler = new SceneChatHandler();
					sceneChatHandler.CheckTopFightPower(allClients);
					sceneChatHandler.CheckTopOnline(allClients);
					sceneChatHandler.CheckTopLevel(allClients);
					sceneChatHandler.CheckTopHapDan(allClients);
				}
			}
		}
	}
}
