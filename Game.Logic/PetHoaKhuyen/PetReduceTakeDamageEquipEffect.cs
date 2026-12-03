using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetReduceTakeDamageEquipEffect : BasePetEffect
    {
        private int count;

        private int int_1;

        private int int_2;

        private int skillId;

        /*
                private int int_4;
        */

        private int NshqmowuTe;

        public PetReduceTakeDamageEquipEffect(int count, int probability, int type, int skillId, int delay,
            string elementID) : base(ePetEffectType.PetReduceTakeDamageEquipEffect, elementID)
        {
            this.count = count;
            int_1 = ((probability == -1) ? 10000 : probability);
            NshqmowuTe = type;
            int_2 = delay;
            this.skillId = skillId;
        }

        private void method_0(Living living_0)
        {
            if (count == -1 || (rand.Next(10000) < int_1 && living_0.PetEffects.CurrentUseSkill == skillId))
            {
                living_0.AddPetEffect(new PetReduceTakeDamageEquip(count, skillId, Info.ID.ToString()), 0);
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            if (count == -1)
            {
                player.AddPetEffect(new PetReduceTakeDamageEquip(count, skillId, Info.ID.ToString()), 0);
                player.BeginNextTurn += enviarImg;
            }
            player.PlayerBuffSkillPet += method_0;
        }

        private void enviarImg(Living living)
        {
            living.Game.sendShowPicSkil(living, ElementInfo, true);
            living.BeginNextTurn -= enviarImg;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= method_0;
        }

        public override bool Start(Living living)
        {
            PetReduceTakeDamageEquipEffect petReduceTakeDamageEquipEffect = living.PetEffectList.GetOfType(ePetEffectType.PetReduceTakeDamageEquipEffect) as PetReduceTakeDamageEquipEffect;
            bool result;
            if (petReduceTakeDamageEquipEffect != null)
            {
                petReduceTakeDamageEquipEffect.int_1 = ((int_1 > petReduceTakeDamageEquipEffect.int_1)
                    ? int_1
                    : petReduceTakeDamageEquipEffect.int_1);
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