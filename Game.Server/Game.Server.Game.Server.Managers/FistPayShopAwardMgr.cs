using System.Collections.Generic;
using System.Linq;
using Bussiness.Managers;
using SqlDataProvider.Data;
using SqlDataProvider.Model;

namespace Game.Server.Game.Server.Managers

{

	public class FistPayShopAwardMgr
	{
		public static List<FistPayShopAward> FistPayShopAwardList;

		public static bool Init()
		{
			using (Db_TankEntities Db_TankEntities = new Db_TankEntities())
			{
				FistPayShopAwardList = Db_TankEntities.FistPayShopAwards.ToList();
			}
			if (FistPayShopAwardList == null)
			{
				FistPayShopAwardList = new List<FistPayShopAward>();
			}
			return FistPayShopAwardList.Count > 0;
		}

		public static List<ItemInfo> GetListByType(int type)
		{
			List<ItemInfo> list = new List<ItemInfo>();
			if (FistPayShopAwardList.Count > 0)
			{
				FistPayShopAwardList.Where((FistPayShopAward p) => p.Type == type).ToList().ForEach(delegate (FistPayShopAward p)
				{
					ItemTemplateInfo goods = ItemMgr.FindItemTemplate(p.TemplateID);
					ItemInfo itemInfo = ItemInfo.CreateFromTemplate(goods, 1, 102);
					if (itemInfo != null)
					{
						itemInfo.Count = p.Count;
						list.Add(itemInfo);
					}
				});
			}
			return list;
		}
	}
}
