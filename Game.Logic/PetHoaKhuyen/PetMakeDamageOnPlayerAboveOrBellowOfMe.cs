using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetAddDamageOnPlayerAboveOrBellowOfMe : BasePetEffect
    {
        private int int_0;

        private int int_1;

        private int damage;

        private int damagePerPixel;

        private int pixels;

        private int danoAdicionado;

        private PlayerAcimaOuAbaixo AcimaOuAbaixo;

        public PetAddDamageOnPlayerAboveOrBellowOfMe(int probability, int gametype, int skilId, int delay,
            string elementID) :
            base(ePetEffectType.PetAddDamageOnPlayerAboveOrBellowOfMe, elementID)
        {
            int_0 = ((probability == -1) ? 10000 : probability);
            switch (skilId)
            {
                case 569:
                    damagePerPixel = 6;
                    pixels = 100;
                    AcimaOuAbaixo = PlayerAcimaOuAbaixo.ACIMA;
                    break;
                case 570:
                    damagePerPixel = 8;
                    pixels = 100;
                    AcimaOuAbaixo = PlayerAcimaOuAbaixo.ACIMA;
                    break;
                case 571:
                    damagePerPixel = 10;
                    pixels = 100;
                    AcimaOuAbaixo = PlayerAcimaOuAbaixo.ABAIXO;
                    break;
                case 620:
                    damagePerPixel = 6;
                    pixels = 100;
                    AcimaOuAbaixo = PlayerAcimaOuAbaixo.ACIMA;
                    break;
                case 621:
                    damagePerPixel = 8;
                    pixels = 100;
                    AcimaOuAbaixo = PlayerAcimaOuAbaixo.ACIMA;
                    break;
                case 622:
                    damagePerPixel = 10;
                    pixels = 100;
                    AcimaOuAbaixo = PlayerAcimaOuAbaixo.ABAIXO;
                    break;
            }
        }

        private void onMakeDamage(Living target, Living source, ref int damageamount, ref int criticalamount)
        {
            int danoAdicionado = 0;
            if (AcimaOuAbaixo == PlayerAcimaOuAbaixo.ACIMA)
            {
                if (source.X < target.X) //player esta embaixo do que leva o tiro
                {
                    int distancia = Math.Abs(target.Y - source.Y);
                    danoAdicionado = damagePerPixel * distancia / pixels;
                }
            }
            else if (AcimaOuAbaixo == PlayerAcimaOuAbaixo.ABAIXO)
            {
                if (source.X > target.X) //player esta acima do que leva o tiro
                {
                    int distancia = Math.Abs(target.Y - source.Y);
                    danoAdicionado = damagePerPixel * distancia / pixels;
                }
            }

            damageamount += damageamount * danoAdicionado / 100;
            criticalamount += criticalamount * danoAdicionado / 100;
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.OnMakeDamageEvent += onMakeDamage;
            player.BeginSelfTurn += enviarImg;
        }

        private void enviarImg(Living living)
        {
            living.Game.sendShowPicSkil(living, ElementInfo, true);
            living.BeginSelfTurn -= enviarImg;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.OnMakeDamageEvent -= onMakeDamage;
        }

        public override bool Start(Living living)
        {
            PetAddDamageOnPlayerAboveOrBellowOfMe petAddAttackEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddDamageOnPlayerAboveOrBellowOfMe) as
                    PetAddDamageOnPlayerAboveOrBellowOfMe;
            bool result;
            if (petAddAttackEquip != null)
            {
                petAddAttackEquip.int_0 = int_0;
                result = true;
            }
            else
            {
                result = base.Start(living);
            }

            return result;
        }
    }

    public enum PlayerAcimaOuAbaixo
    {
        ACIMA,
        ABAIXO
    }
}