using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetAddMpAfterCount : BasePetEffect
    {
        private int skillId;

        private int mp;

        private int count;

        private int countAtual;

        public PetAddMpAfterCount(int skillId, string elementID) : base(
            ePetEffectType.PetAddMpAfterCount,
            elementID)
        {
            this.skillId = skillId;
            switch (skillId)
            {
                case 583:
                    mp = 20;
                    count = 3;
                    break;
                case 628:
                    mp = 20;
                    count = 4;
                    break;
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.BeforeTakeDamage += onTakeDamage;
        }

        private void onTakeDamage(Living living, Living source, ref int damageamount, ref int criticalamount)
        {
            if (living == source)
            {
                return;
            }

            if (damageamount + criticalamount > count)
            {
                living.BeforeTakeDamage -= onTakeDamage;
                living.BeginNextTurn += iniciarNovamente;
                countAtual++;
                if (countAtual == count)
                {
                    countAtual = 0;
                    (living as Player).AddPetMP(mp);
                    living.Game.sendShowPicSkil(living, ElementInfo, true);
                }
            }
        }

        private void iniciarNovamente(Living living)
        {
            living.BeforeTakeDamage += onTakeDamage;
            living.BeginNextTurn -= iniciarNovamente;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeforeTakeDamage -= onTakeDamage;
        }

        public override bool Start(Living living)
        {
            PetAddMpAfterCount petActiveDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddMpAfterCount) as PetAddMpAfterCount;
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