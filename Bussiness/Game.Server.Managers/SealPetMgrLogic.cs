using System;
using System.Collections.Generic;
using System.Linq;
using Bussiness;
using SqlDataProvider.Model;

namespace Game.Server.Managers;

public static class SealPetMgrLogic
{
	public static List<Ybx_PetSkill> _PetSkills;

	public static bool Intit()
	{
		try
		{
			PlayerBussiness playerBussiness = new PlayerBussiness();
			_PetSkills = playerBussiness.GetYbxSillPet().ToList();
			return true;
		}
		catch (Exception ex)
		{
			Console.WriteLine("Intit" + ex.Message);
			return false;
		}
	}
}
