using Bussiness;
using Bussiness.Managers;
using Game.Base.Packets;
using SqlDataProvider.Data;
using System;
using System.Configuration;

namespace Game.Server.Packets.Client
{
	[PacketHandler(46, "物品强化")]
	public class BuyGiftBagHandler : IPacketHandler
	{
		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			if (Convert.ToBoolean(ConfigurationManager.AppSettings["BuyGiftBag"]))
			{
				int GiftPrice = 988;
				if (client.Player.PlayerCharacter.Money < GiftPrice)
				{
					client.Player.SendMessage("Bạn không đủ Xu để mua túi quà cường hóa!");
					return 0;
				}
				if (client.Player.PropBag.CountTotalEmptySlot() < 5)
				{
					client.Player.SendMessage("Túi đạo cụ của bạn không đủ 5 chỗ trống!");
					return 0;
				}
				if (client.Player.RemoveMoney(GiftPrice, isConsume: true) > 0)
				{
					client.Player.ClearStoreBagWithOutPlace(5);
					int[] templateIds = new int[] { 11023, 11023, 11023, 11020, 11018 };
					for (int i = 0; i < templateIds.Length; i++)
					{
						ItemTemplateInfo tpl = ItemMgr.FindItemTemplate(templateIds[i]);
						if (tpl == null) continue;
						ItemInfo itemInfo = ItemInfo.CreateFromTemplate(tpl, 1, 101);
						itemInfo.Count = 1;
						itemInfo.ValidDate = 0;
						itemInfo.IsBinds = true;
						client.Player.StoreBag.AddItemTo(itemInfo, i);
					}
					client.Player.SendMessage("Mua thành công túi quà cường hóa!");
				}
			}
			return 0;
		}
	}
}
