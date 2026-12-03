using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetReduceEnemyBloodEquip : BasePetEffect
    {
        private int type;

        private int count;

        private int probability;

        private int delay;

        private int skillId;

        private int blood;

        private int distanciaRequirida = -1;

        private bool percent;

        private String elementid;

        public PetReduceEnemyBloodEquip(int count, int probability, int type, int skillId, int delay, string elementID)
            : base(ePetEffectType.PetReduceEnemyBloodEquip, elementID)
        {
            this.count = count;
            this.probability = ((probability == -1) ? 10000 : probability);
            this.type = type;
            this.delay = delay;
            this.skillId = skillId;
            elementid = elementID;
            switch (skillId)
            {
                case 563:
                    blood = 4;
                    percent = true;
                    distanciaRequirida = 300;
                    break;
                case 564:
                    blood = 6;
                    percent = true;
                    distanciaRequirida = 300;
                    break;
                case 565:
                    blood = 8;
                    percent = true;
                    distanciaRequirida = 300;
                    break;
                case 614:
                    blood = 3;
                    percent = true;
                    distanciaRequirida = 300;
                    break;
                case 615:
                    blood = 4;
                    percent = true;
                    distanciaRequirida = 300;
                    break;
                case 616:
                    blood = 5;
                    percent = true;
                    distanciaRequirida = 300;
                    break;
            }
        }

        private void method_0(Living living_0)
        {
            if (rand.Next(10000) < probability && living_0.PetEffects.CurrentUseSkill == skillId)
            {
                foreach (var enemy in living_0.Game.GetAllEnemyPlayers(living_0))
                {
                    if (distanciaRequirida != -1 && Math.Abs(living_0.X - enemy.X) > distanciaRequirida)
                    {
                        continue;
                    }
                    for (int x = 0; x < count; x++)
                    {
                        enemy.Game.sendShowPicSkil(enemy, Info, true);
                    }
                    enemy.AddPetEffect(new PetReduceBloodValueEffect(count, blood, percent, elementid), delay);
                }
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.PlayerBuffSkillPet += method_0;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= method_0;
        }

        public override bool Start(Living living)
        {
            PetReduceEnemyBloodEquip petDamageAllEnemyEquipEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetReduceEnemyBloodEquip) as PetReduceEnemyBloodEquip;
            bool result;
            if (petDamageAllEnemyEquipEquip != null)
            {
                petDamageAllEnemyEquipEquip.probability = ((probability > petDamageAllEnemyEquipEquip.probability)
                    ? probability
                    : petDamageAllEnemyEquipEquip.probability);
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