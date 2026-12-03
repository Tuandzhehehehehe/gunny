using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetShareTakeDamageToTeamEquip : BasePetEffect
    {
        private int count;

        private int probability;

        private int skillId;

        public PetShareTakeDamageToTeamEquip(int count, int probability, int skillId, string elementID) :
            base(ePetEffectType.PetShareTakeDamageToTeamEquip, elementID)
        {
            this.count = count;
            this.probability = ((probability == -1) ? 10000 : probability);
            this.skillId = skillId;
        }

        private void petUseSkill(Player player)
        {
            if (rand.Next(100) < probability && player.PetEffects.CurrentUseSkill == skillId &&
                player.Game.GetAllTeamPlayers(player).Count > 1)
            {
                foreach (var playerr in player.Game.GetAllTeamPlayers(player))
                {
                    playerr.AddPetEffect(
                        new PetShareTakeDamageToTeamEffect(count, probability, skillId, ElementInfo.ID.ToString()), 0);
                }
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.PlayerBuffSkillPet += petUseSkill;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= petUseSkill;
        }

        public override bool Start(Living living)
        {
            PetShareTakeDamageToTeamEquip petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetShareTakeDamageToTeamEquip) as
                    PetShareTakeDamageToTeamEquip;
            bool result;
            if (petAddDamageEquip != null)
            {
                petAddDamageEquip.count =
                    ((probability > petAddDamageEquip.count) ? probability : petAddDamageEquip.count);
                result = true;
            }
            else
            {
                result = base.Start(living);
            }

            return result;
        }
    }
}