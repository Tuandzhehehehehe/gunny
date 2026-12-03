using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetAddShootCount : BasePetEffect
    {
        private int skillId;

        private int int_1;

        private int probability;

        public PetAddShootCount(int skillId, string elementID, int probability) : base(
            ePetEffectType.PetAddShootCount,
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
                player.Game.sendShowPicSkil(player, Info, true);
                player.PlayerShoot -= onPlayerShoot;
                player.PlayerShoot += onPlayerShoot;
            }
        }

        private void onPlayerShoot(Player player)
        {
            player.PlayerShoot -= onPlayerShoot;
            player.ShootCount *= 2;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= onPetUseSkill;
        }

        public override bool Start(Living living)
        {
            PetAddShootCount petActiveDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddShootCount) as PetAddShootCount;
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