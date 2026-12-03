using System;
using Bussiness;
using Bussiness.Managers;
using Game.Logic;
using Game.Server.ConsortiaTask;
using Game.Server.GMActives;

//using Game.Server.Emblem;
using Game.Server.Managers;
using Game.Server.RingStation;
using SqlDataProvider.Data;
//using YbxMgr;

namespace Game.Service;

internal class ServerManagment
{
	public static void AllReload()
	{
		GameProperties.Refresh();
		Console.WriteLine("loading MissionEnergyMgr:" + MissionEnergyMgr.Init());
		Console.WriteLine("loading LanguageMgr : " + LanguageMgr.Setup(""));
		//Console.WriteLine("loading SealPetMgrLogic : " + SealPetMgrLogic.Intit());
		Console.WriteLine("reload NewTitleMgr :" + NewTitleMgr.Init());
		Console.WriteLine("reload Map :" + MapMgr.Init());
		Console.WriteLine("reload Item :" + ItemMgr.Init());
		Console.WriteLine("reload ItemBox :" + ItemBoxMgr.Init());
		Console.WriteLine("reload Ball :" + BallMgr.Init());
        Console.WriteLine("reload gm :" + GmActivityMgr.Init());
        Console.WriteLine("reload Exercise :" + ExerciseMgr.Init());
		Console.WriteLine("reload Level :" + LevelMgr.Init());
		Console.WriteLine("reload BallConfig :" + BallConfigMgr.Init());
		Console.WriteLine("reload Fusion :" + FusionMgr.Init());
		Console.WriteLine("reload Award :" + AwardMgr.Init());
		Console.WriteLine("reload Achievement :" + AchievementMgr.Init());
		Console.WriteLine("reload NPCInfo :" + NPCInfoMgr.Init());
		Console.WriteLine("reload MissionInfo :" + MissionInfoMgr.Init());
		Console.WriteLine("reload MissionEnergy :" + PetMgr.Init());
		Console.WriteLine("reload PveInfo :" + PveInfoMgr.Init());
		Console.WriteLine("reload Drop :" + DropMgr.Init());
		Console.WriteLine("reload FightRate :" + FightRateMgr.Init());
		Console.WriteLine("reload Refinery :" + RefineryMgr.Init());
		Console.WriteLine("reload Strengthen :" + StrengthenMgr.Init());
		Console.WriteLine("reload Item PVE :" + PropItemMgr.Init());
		Console.WriteLine("reload Shop :" + ShopMgr.Init());
		Console.WriteLine("reload Quest :" + QuestMgr.Init());
		Console.WriteLine("reload Guild :" + ConsortiaMgr.Init());
		Console.WriteLine("reload Card :" + CardMgr.Init());
		Console.WriteLine("reload GoldEquip :" + GoldEquipMgr.Init());
		Console.WriteLine("reload ActiveSystem :" + EventLiveMgr.Init());
		Console.WriteLine("reload LightriddleQuest :" + EventAwardMgr.Init());
		Console.WriteLine("reload WorldEvent :" + ConsortiaTaskMgr.Init());
		Console.WriteLine("reload SubActive :" + SubActiveMgr.Init());
		Console.WriteLine("reload DiceLevelAward :" + CommandsMgr.Init());
		Console.WriteLine("reload RankMgr :" + RankMgr.Init());
		Console.WriteLine("reload RingStationMgr :" + RingStationMgr.Init());
		//Console.WriteLine("reload bottaophong :" + RobotManager.Start());
		//Console.WriteLine("reload EmblemMgr :" + EmblemMgr.Init());
	}
}
