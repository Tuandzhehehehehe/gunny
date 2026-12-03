using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetChangeWindDirection : BasePetEffect
    {
        private int skillId;

        private int int_1;

        private int probability;

        public PetChangeWindDirection(int skillId, string elementID, int probability) : base(
            ePetEffectType.PetChangeWindDirection,
            elementID)
        {
            this.probability = ((probability == -1) ? 10000 : probability);
            this.skillId = skillId;
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.PlayerBuffSkillPet += onPetUseSkill;
        }

        private void onPetUseSkill(Player player)
        {
            if (rand.Next(10000) < probability && player.PetEffects.CurrentUseSkill == skillId)
            {
                player.PetEffectTrigger = true;
                player.Game.sendShowPicSkil(player, Info, true);
                player.Game.UpdateWind(player.Game.Wind * -1, true);
            }
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= onPetUseSkill;
        }

        public override bool Start(Living living)
        {
            PetActiveDamageEquip petActiveDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetChangeWindDirection) as PetActiveDamageEquip;
            bool result;
            if (petActiveDamageEquip != null)
            {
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