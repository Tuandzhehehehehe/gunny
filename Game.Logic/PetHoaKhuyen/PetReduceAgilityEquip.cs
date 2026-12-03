using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetReduceAgilityEquip : AbstractPetEffect
    {
        private int int_0;

        private int int_1;

        private double removido;

        public PetReduceAgilityEquip(int count, int skillId, string elementID) : base(
            ePetEffectType.PetReduceAgilityEquip, elementID)
        {
            int_0 = count;
            switch (skillId)
            {
                case 449:
                    int_1 = 62;
                    break;
                case 450:
                    int_1 = 52;
                    break;
            }
        }

        private void method_0(Living living_0)
        {
            int_0--;
            if (int_0 < 0)
            {
                living_0.Game.sendShowPicSkil(living_0, Info, false);
                Stop();
            }
        }

        public override void OnAttached(Living living)
        {
            var player = living as Player;
            if (player != null)
            {
                removido = living.Agility * int_1 / 100;
                living.Agility -= removido;
            }

            living.BeginSelfTurn += method_0;
        }

        public override void OnRemoved(Living living)
        {
            var player = living as Player;
            if (player != null)
            {
                living.Agility += removido;
            }

            living.BeginSelfTurn -= method_0;
        }

        public override bool Start(Living living)
        {
            PetReduceAgilityEquip petAddCritRateEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetReduceAgilityEquip) as PetReduceAgilityEquip;
            bool result;
            if (petAddCritRateEquip != null)
            {
                petAddCritRateEquip.int_0 = int_0;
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