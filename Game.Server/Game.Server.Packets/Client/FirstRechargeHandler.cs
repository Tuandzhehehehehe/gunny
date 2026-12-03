using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using Bussiness;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Server.Game.Server.Managers;
using Game.Server.Managers;
using SqlDataProvider.Data;
using SqlDataProvider.Model;

namespace Game.Server.Packets.Client
{

	[PacketHandler(678, "场景用户离开")]
	public class FirstRechargeHandler : IPacketHandler
	{
		private static int beansTemplateId = -4300;

		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			int num = packet.ReadByte();
			switch (num)
			{
				case 2:
					client.Player.sendUserFirstRechargeInfo();
					sendInfo(client, isSendToAll: false);
					break;
				case 3:
					{
						using (Db_Tank41Entities Db_Tank41Entities = new Db_Tank41Entities())
						{
							using Db_TankEntities Db_TankEntities = new Db_TankEntities();
							int TemplateId = packet.ReadInt();
							int num2 = packet.ReadInt();
							if (num2 < 0)
							{
								client.Player.SendMessage("Vật phẩm đã bán hết");
								return 0;
							}
							FistPayShopTemp info = FistPayShopTempMgr.GetInfo(TemplateId);
							if (info.MstType == 2)
							{
								FistPayShopTemp fistPayShopTemp = Db_TankEntities.FistPayShopTemps.FirstOrDefault((FistPayShopTemp p) => p.TemplateId == TemplateId);
								if (fistPayShopTemp != null)
								{
									fistPayShopTemp.SelledCount += num2;
								}
							}
							else
							{
								ItemTemplateInfo itemTemplateInfo = ItemMgr.FindItemTemplate(-4300);
								int itemCount = client.Player.PropBag.GetItemCount(0, itemTemplateInfo.TemplateID);
								FistPayShopUserBuyItemData entity = new FistPayShopUserBuyItemData
								{
									BeansGold = num2 * info.NeedGoldBeans,
									BuyItemAt = DateTime.Now,
									BuyTempID = TemplateId,
									Quantity = num2,
									UserID = client.Player.PlayerId
								};
								if (itemCount < info.NeedGoldBeans)
								{
									client.Player.SendMessage("Đậu vàng không đủ");
									return 0;
								}
								Db_Tank41Entities.FistPayShopUserBuyItemDatas.Add(entity);
							}
							Db_Tank41Entities.SaveChanges();
							Db_TankEntities.SaveChanges();
							ItemTemplateInfo template = ItemMgr.FindItemTemplate(beansTemplateId);
							client.Player.RemoveTempate(eBageType.PropBag, template, num2 * info.NeedGoldBeans);
							client.Player.SendItemToMailByTemplateId(info.ItemTempId, info.ValidityDay, num2 * info.ItemTempCount, "Shop đậu vàng", "Mua thành công", eMailType.BuyItem);
							client.Player.SendMessage("Mua thành công");
							sendInfo(client, info.MstType == 2);
						}
						break;
					}
				case 4:
					{
						int index = packet.ReadInt();
						getReward(index, client);
						break;
					}
				default:
					Console.WriteLine("-------FirstRechargeHandler---byte: {0}", num);
					break;
				case 0:
				case 1:
				case 6:
					break;
			}
			return 0;
		}

		public static int GetWeekNumberOfMonth(DateTime date)
		{
            //return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return CultureInfo.CurrentCulture.Calendar.GetMonth(date);
        }

		private void sendInfo(GameClient client, bool isSendToAll = true)
		{
			using Db_Tank41Entities Db_Tank41Entities = new Db_Tank41Entities();
			using Db_TankEntities Db_TankEntities = new Db_TankEntities();
			List<FistPayShopUserBuyItemData> list = Db_Tank41Entities.FistPayShopUserBuyItemDatas.Where((FistPayShopUserBuyItemData p) => p.UserID == client.Player.PlayerId && p.BuyItemAt != null).ToList();
			Dictionary<int, FistPayShopUserBuyItemData> dic = new Dictionary<int, FistPayShopUserBuyItemData>();
			if (list.Count > 0)
			{
				list.ForEach(delegate (FistPayShopUserBuyItemData p)
				{
					DateTime buyItemAt = p.BuyItemAt;
					DateTime now = DateTime.Now;
					if (GetWeekNumberOfMonth(buyItemAt) == GetWeekNumberOfMonth(now))
					{
						if (dic.ContainsKey(p.BuyTempID))
						{
							dic[p.BuyTempID].Quantity += p.Quantity;
						}
						else
						{
							dic.Add(p.BuyTempID, p);
						}
					}
				});
			}
			GSPacketIn gSPacketIn = new GSPacketIn(678);
			gSPacketIn.WriteByte(2);
			int itemCount = client.Player.PropBag.GetItemCount(beansTemplateId);
			gSPacketIn.WriteInt(itemCount);
			Dictionary<int, FistPayShopTemp> dictionary = Db_TankEntities.FistPayShopTemps.ToDictionary((FistPayShopTemp p) => p.TemplateId);
			gSPacketIn.WriteInt(dictionary.Count);
			foreach (KeyValuePair<int, FistPayShopTemp> item in dictionary)
			{
				gSPacketIn.WriteInt(item.Key);
				if (item.Value.MstType == 1)
				{
					gSPacketIn.WriteInt(dic.ContainsKey(item.Key) ? (item.Value.LimitBuyCount - dic[item.Key].Quantity) : item.Value.LimitBuyCount);
					gSPacketIn.WriteInt(dic.ContainsKey(item.Key) ? (item.Value.LimitBuyCount - dic[item.Key].Quantity) : item.Value.LimitBuyCount);
				}
				else
				{
					gSPacketIn.WriteInt(item.Value.LimitBuyCount - item.Value.SelledCount);
					gSPacketIn.WriteInt(item.Value.LimitBuyCount - item.Value.SelledCount);
				}
			}
			if (isSendToAll)
			{
				WorldMgr.SendToAll(gSPacketIn);
			}
			else
			{
				client.Player.Out.SendTCP(gSPacketIn);
			}
		}

		private void getReward(int index, GameClient client)
		{
			using (Db_Tank41Entities Db_Tank41Entities = new Db_Tank41Entities())
			{
				FistPayShopUserGetRewardData fistPayShopUserGetRewardData = Db_Tank41Entities.FistPayShopUserGetRewardDatas.FirstOrDefault((FistPayShopUserGetRewardData p) => p.UserID == client.Player.PlayerId);
				switch (index)
				{
					case 1:
						if (fistPayShopUserGetRewardData.GetReward1At.HasValue)
						{
							client.Player.SendMessage("Bạn đã nhận quà này rồi!");
							return;
						}
						fistPayShopUserGetRewardData.GetReward1At = DateTime.Now;
						break;
					case 2:
						if (fistPayShopUserGetRewardData.GetReward2At.HasValue && GetWeekNumberOfMonth(fistPayShopUserGetRewardData.GetReward2At.Value) == GetWeekNumberOfMonth(DateTime.Now))
						{
							client.Player.SendMessage("Bạn đã nhận quà này rồi!");
							return;
						}
						fistPayShopUserGetRewardData.GetReward2At = DateTime.Now;
						break;
					case 3:
						if (fistPayShopUserGetRewardData.GetReward3At.HasValue && DateTime.Now.Month == fistPayShopUserGetRewardData.GetReward3At.Value.Month)
						{
							client.Player.SendMessage("Bạn đã nhận quà này rồi!");
							return;
						}
						fistPayShopUserGetRewardData.GetReward3At = DateTime.Now;
						break;
				}
				Db_Tank41Entities.Entry(fistPayShopUserGetRewardData).State = EntityState.Modified;
				int value = Db_Tank41Entities.SaveChanges();
				Console.WriteLine(value);
			}
			string[] array = GameProperties.FirstPayMoneys.Split(',');
			client.Player.sendUserFirstRechargeInfo();
			List<ItemInfo> listByType = FistPayShopAwardMgr.GetListByType(index);
			client.Player.SendItemsToMail(listByType, "Nhận thành công", "Quà nạp " + array[index - 1], eMailType.BuyItem);
			client.Player.SendMessage("Nhận quà thành công!");
		}
	}
}