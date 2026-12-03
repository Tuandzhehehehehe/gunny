
using System.Collections.Generic;
using System.Linq;
using SqlDataProvider.Model;

namespace Game.Server.Game.Server.Managers
{

	public class FistPayShopTempMgr
	{
		public static Dictionary<int, FistPayShopTemp> FistPayShopTempList;

		public static bool Init(bool onlyShop = false)
		{
			using (Db_TankEntities Db_TankEntities = new Db_TankEntities())
			{
				FistPayShopTempList = Db_TankEntities.FistPayShopTemps.ToDictionary((FistPayShopTemp p) => p.TemplateId);
				if (!onlyShop)
				{
					FistPayShopAwardMgr.Init();
				}
			}
			if (FistPayShopTempList == null)
			{
				FistPayShopTempList = new Dictionary<int, FistPayShopTemp>();
			}
			return FistPayShopTempList.Count > 0;
		}

		public static bool Reload()
		{
			FistPayShopTempList = new Dictionary<int, FistPayShopTemp>();
			if (Init(onlyShop: true))
			{
				return true;
			}
			return false;
		}

		public static FistPayShopTemp GetInfo(int TemplateId)
		{
			if (FistPayShopTempList.Count > 0)
			{
				return FistPayShopTempList[TemplateId];
			}
			return null;
		}
	}
}
