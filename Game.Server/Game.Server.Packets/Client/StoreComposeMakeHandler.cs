using System;
using System.Collections.Generic;
using System.Linq;
using Bussiness.Managers;
using Game.Base.Packets;
using SqlDataProvider.Data;

namespace Game.Server.Packets.Client
{

	[PacketHandler(700, "Cộng dồn hợp thành")]
	public class StoreComposeMakeHandler : IPacketHandler
	{
		private static int STONE_ID = 12264;

		private static int SPELL_ID = 12265;

		private static Dictionary<int, UpgradeTemplate> DATABASE = new Dictionary<int, UpgradeTemplate>
	{
		{
			0,
			new UpgradeTemplate
			{
				Data = 0,
				Param1 = 1,
				Param2 = 1000
			}
		},
		{
			1,
			new UpgradeTemplate
			{
				Data = 6,
				Param1 = 1,
				Param2 = 2000
			}
		},
		{
			2,
			new UpgradeTemplate
			{
				Data = 12,
				Param1 = 2,
				Param2 = 5000
			}
		},
		{
			3,
			new UpgradeTemplate
			{
				Data = 21,
				Param1 = 5,
				Param2 = 8000
			}
		},
		{
			4,
			new UpgradeTemplate
			{
				Data = 33,
				Param1 = 8,
				Param2 = 12000
			}
		},
		{
			5,
			new UpgradeTemplate
			{
				Data = 45,
				Param1 = 10,
				Param2 = 15000
			}
		},
		{
			6,
			new UpgradeTemplate
			{
				Data = 60,
				Param1 = 15,
				Param2 = 20000
			}
		},
		{
			7,
			new UpgradeTemplate
			{
				Data = 78,
				Param1 = 20,
				Param2 = 30000
			}
		},
		{
			8,
			new UpgradeTemplate
			{
				Data = 99,
				Param1 = 25,
				Param2 = 40000
			}
		},
		{
			9,
			new UpgradeTemplate
			{
				Data = 123,
				Param1 = 30,
				Param2 = 50000
			}
		},
		{
			10,
			new UpgradeTemplate
			{
				Data = 150,
				Param1 = 0,
				Param2 = 0
			}
		}
	};

		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			int num = packet.ReadInt();
			bool flag = packet.ReadBoolean();
			ItemInfo itemAt = client.Player.StoreBag.GetItemAt(1);
			ItemTemplateInfo itemTemplateInfo = ItemMgr.FindItemTemplate(SPELL_ID);
			if (itemTemplateInfo == null)
			{
				client.Player.SendMessage("Dữ liệu server chưa có vật phẩm này");
				return 0;
			}
			if (client.Player.PropBag.GetItemCount(SPELL_ID) == 0 && flag)
			{
				client.Player.SendMessage("Bạn không đủ " + itemTemplateInfo.Name);
				return 0;
			}
			List<ItemInfo> list = new List<ItemInfo>();
			for (int i = 2; i < 6; i++)
			{
				ItemInfo itemAt2 = client.Player.StoreBag.GetItemAt(i);
				if (itemAt2 != null)
				{
					list.Add(itemAt2);
				}
			}
			bool flag2 = false;
			int num2 = 0;
			switch (num)
			{
				case 1:
					num2 = GetLevel(itemAt.AttackCompose);
					if (num2 == 10)
					{
						client.Player.SendMessage("Thuộc tính khắc đã tối đa");
						return 0;
					}
					if (client.Player.PropBag.GetItemCount(STONE_ID) < DATABASE[num2].Param1)
					{
						client.Player.SendMessage("Bạn không đủ đá khắc");
						return 0;
					}
					if (CanUpLevel(list, DATABASE[num2], flag))
					{
						client.Player.OnItemCompose(list[num - 1].TemplateID);
						itemAt.AttackCompose = DATABASE[num2 + 1].Data + 50;
						client.Player.StoreBag.UpdateItem(itemAt);
						flag2 = true;
					}
					break;
				case 2:
					num2 = GetLevel(itemAt.DefendCompose);
					if (num2 == 10)
					{
						client.Player.SendMessage("Thuộc tính khắc đã tối đa");
						return 0;
					}
					if (client.Player.PropBag.GetItemCount(STONE_ID) < DATABASE[num2].Param1)
					{
						client.Player.SendMessage("Bạn không đủ đá khắc");
						return 0;
					}
					if (CanUpLevel(list, DATABASE[num2], flag))
					{
						client.Player.OnItemCompose(list[num - 1].TemplateID);
						itemAt.DefendCompose = DATABASE[num2 + 1].Data + 50;
						client.Player.StoreBag.UpdateItem(itemAt);
						flag2 = true;
					}
					break;
				case 3:
					num2 = GetLevel(itemAt.AgilityCompose);
					if (num2 == 10)
					{
						client.Player.SendMessage("Thuộc tính khắc đã tối đa");
						return 0;
					}
					if (client.Player.PropBag.GetItemCount(STONE_ID) < DATABASE[num2].Param1)
					{
						client.Player.SendMessage("Bạn không đủ đá khắc");
						return 0;
					}
					if (CanUpLevel(list, DATABASE[num2], flag))
					{
						client.Player.OnItemCompose(list[num - 1].TemplateID);
						itemAt.AgilityCompose = DATABASE[num2 + 1].Data + 50;
						client.Player.StoreBag.UpdateItem(itemAt);
						flag2 = true;
					}
					break;
				case 4:
					num2 = GetLevel(itemAt.LuckCompose);
					if (num2 == 10)
					{
						client.Player.SendMessage("Thuộc tính khắc đã tối đa");
						return 0;
					}
					if (client.Player.PropBag.GetItemCount(STONE_ID) < DATABASE[num2].Param1)
					{
						client.Player.SendMessage("Bạn không đủ đá khắc");
						return 0;
					}
					if (CanUpLevel(list, DATABASE[num2], flag))
					{
						client.Player.OnItemCompose(list[num - 1].TemplateID);
						itemAt.LuckCompose = DATABASE[num2 + 1].Data + 50;
						client.Player.StoreBag.UpdateItem(itemAt);
						flag2 = true;
					}
					break;
			}
			list.ForEach(delegate (ItemInfo p)
			{
				client.Player.StoreBag.RemoveTemplate(p.TemplateID, 1);
			});
			client.Player.PropBag.RemoveTemplate(STONE_ID, DATABASE[num2].Param1);
			GSPacketIn gSPacketIn = new GSPacketIn(58, client.Player.PlayerCharacter.ID);
			if (flag)
			{
				client.Player.PropBag.RemoveTemplate(SPELL_ID, 1);
			}
			if (flag2)
			{
				gSPacketIn.WriteByte(0);
			}
			else
			{
				gSPacketIn.WriteByte(1);
			}
			client.Out.SendTCP(gSPacketIn);
			return 0;
		}

		private static int GetLevel(int data)
		{
			return DATABASE.FirstOrDefault((KeyValuePair<int, UpgradeTemplate> p) => p.Value.Data == data - 50).Key;
		}

		private static bool CanUpLevel(List<ItemInfo> Stones, UpgradeTemplate data, bool isChecked)
		{
			if (data.Param2 == 0)
			{
				return false;
			}
			int num = new Random().Next(0, 101);
			float num2 = (float)(Stones.Sum((ItemInfo p) => p.Template.Property5) * 100) * (isChecked ? 1.1f : 1f) / (float)data.Param2;
			return num2 >= (float)num;
		}
	}
}
