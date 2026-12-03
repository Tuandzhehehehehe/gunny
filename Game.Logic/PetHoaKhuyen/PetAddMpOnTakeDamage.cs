using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetAddMpOnTakeDamage : BasePetEffect
    {
        private int skillId;

        private int mp;

        private int qtdDano;

        public PetAddMpOnTakeDamage(int skillId, string elementID) : base(
            ePetEffectType.PetAddMpOnTakeDamage,
            elementID)
        {
            this.skillId = skillId;
            switch (skillId)
            {
                case 583:
                    mp = 20;
                    qtdDano = 20;
                    break;
                case 628:
                    mp = 20;
                    qtdDano = 25;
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
            if (damageamount + criticalamount > qtdDano)
            {
                living.BeforeTakeDamage -= onTakeDamage;
                living.Game.sendShowPicSkil(living, ElementInfo, true);
                (living as Player).AddPetMP(mp);
                living.BeginNextTurn += iniciarNovamente;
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
            PetAddMpOnTakeDamage petActiveDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddMpOnTakeDamage) as PetAddMpOnTakeDamage;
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