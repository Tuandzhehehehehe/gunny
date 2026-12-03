using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetReduceBloodAfterFinishEffect : BasePetEffect
    {
        private int probability;

        private int skillId;

        private int blood;
        private int count;
        private bool percent, maxHp;

        public PetReduceBloodAfterFinishEffect(int count, int skillId, int probability, string elementID) :
            base(ePetEffectType.PetReduceBloodAfterFinishEffect, elementID)
        {
            this.probability = ((probability == -1) ? 10000 : probability);
            this.skillId = skillId;
            this.count = count;
            switch (skillId)
            {
                case 580:
                    blood = 10;
                    percent = true;
                    maxHp = true;
                    break;
                case 627:
                    blood = 10;
                    percent = true;
                    maxHp = true;
                    break;
            }
        }

        private void beginSelfTurn(Living living_0)
        {
            count--;
            if (ElementInfo.Pic != -1)
            {
                living_0.Game.sendShowPicSkil(living_0, ElementInfo, false);
            }

            if (count < 0)
            {
                int value = 0;
                if (percent)
                {
                    if (maxHp)
                    {
                        value = Convert.ToInt32(living_0.MaxBlood * blood / 100);
                    }
                    else
                    {
                        value = Convert.ToInt32(living_0.Blood * blood / 100);
                    }
                }
                else
                {
                    value = blood;
                }

                living_0.Game.sendShowPicSkil(living_0, ElementInfo, false);
                living_0.SyncAtTime = true;

                if (value >= living_0.Blood)
                {
                    living_0.RemoveBlood(living_0.Blood - 1);

                }
                else
                {
                    living_0.RemoveBlood(value);

                }
                living_0.SyncAtTime = false;

                Stop();
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.BeginSelfTurn += beginSelfTurn;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeginSelfTurn -= beginSelfTurn;
        }

        public override bool Start(Living living)
        {
            PetReduceBloodAfterFinishEffect petAddMagicAttackEquipEffect =
                living.PetEffectList.GetOfType(ePetEffectType.PetReduceBloodAfterFinishEffect) as
                    PetReduceBloodAfterFinishEffect;
            bool result;
            if (petAddMagicAttackEquipEffect != null)
            {
                petAddMagicAttackEquipEffect.count = ((count > petAddMagicAttackEquipEffect.count) ? count : petAddMagicAttackEquipEffect.count);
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