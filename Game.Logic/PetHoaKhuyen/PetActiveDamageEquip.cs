using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetActiveDamageEquip : AbstractPetEffect
    {
        private int int_0;

        private int int_1;

        public PetActiveDamageEquip(int count, int skillId, string elementID) : base(ePetEffectType.PetActiveDamageEquip, elementID)
        {
            int_0 = count;
            switch (skillId)
            {
                case 42:
                    int_1 = 400;
                    break;
                case 43:
                    int_1 = 300;
                    break;
            }
        }

        private void method_0(Living living_0, Living living_1, ref int int_2, ref int int_3)
        {
            if (living_0.PetEffects.AddGuardValue < int_1)
            {
                Player player = living_0 as Player;
                if (player != null) player.BaseGuard += int_1;
                living_0.PetEffects.AddGuardValue = int_1;
            }
        }

        private void method_1(Living living_0)
        {
            int_0--;
            if (int_0 < 0)
            {
                Player player = living_0 as Player;
                if (player != null) player.BaseDamage -= living_0.PetEffects.AddDameValue;
                living_0.PetEffects.AddDameValue = 0;
                living_0.Game.sendShowPicSkil(living_0, Info, false);
                Stop();
            }
        }

        public override void OnAttached(Living living)
        {
            living.BeginSelfTurn += method_1;
            living.BeforeTakeDamage += method_0;
        }

        public override void OnRemoved(Living living)
        {
            living.BeginSelfTurn -= method_1;
            living.BeforeTakeDamage -= method_0;
        }

        public override bool Start(Living living)
        {
            PetActiveDamageEquip petActiveDamageEquip = living.PetEffectList.GetOfType(ePetEffectType.PetActiveDamageEquip) as PetActiveDamageEquip;
            bool result;
            if (petActiveDamageEquip != null)
            {
                petActiveDamageEquip.int_0 = int_0;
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
