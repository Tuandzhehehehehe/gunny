using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetAddMpBeginSelfTurnEffect : BasePetEffect
    {
        private int type;

        private int count;


        private int skillId;

        private int blood;

        private bool percent;

        private int mp;

        private String elementid;

        public PetAddMpBeginSelfTurnEffect(int count, int skillId, string elementID)
            : base(ePetEffectType.PetReduceEnergyEffect, elementID)
        {
            this.count = count;
            this.skillId = skillId;
            elementid = elementID;
            switch (skillId)
            {
                case 579:
                    percent = false;
                    mp = 20;
                    break;
            }
        }

        private void beginSelfTurn(Living living_0)
        {
            if (ElementInfo.Pic != -1)
            {
                living_0.Game.sendShowPicSkil(living_0, ElementInfo, false);
            }

            count--;
            if (count < 0)
            {
                living_0.Game.sendShowPicSkil(living_0, ElementInfo, false);
                Stop();
            }
            else
            {
                if (living_0 is Player)
                {
                    if (!percent)
                    {
                        (living_0 as Player).AddPetMP(mp);
                    }
                    else
                    {
                        (living_0 as Player).AddPetMP((living_0 as Player).PetMP / 100 * mp);
                    }
                }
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
            PetAddMpBeginSelfTurnEffect petDamageAllEnemyEquipEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddMpBeginSelfTurnEffect) as
                    PetAddMpBeginSelfTurnEffect;
            bool result;
            if (petDamageAllEnemyEquipEquip != null)
            {
                petDamageAllEnemyEquipEquip.count = ((count > petDamageAllEnemyEquipEquip.count)
                    ? count
                    : petDamageAllEnemyEquipEquip.count);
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