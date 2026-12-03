using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetChangeTernoEffect : BasePetEffect
    {
        private int type;

        private int count;

        private string terno;

        private string oldStyle;

        public PetChangeTernoEffect(int count, string terno, string elementID)
            : base(ePetEffectType.PetChangeTernoEffect, elementID)
        {
            this.count = count;
            this.terno = terno;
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
                (living_0 as Player).PlayerDetail.UpdatePublicPlayer("");
                Stop();
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            string[] style = player.PlayerDetail.PlayerCharacter.Style.Split(new char[]
            {
                ','
            });
            //0,1,2,3,4,5,6,13914|suits616,,,,,,,,
            style[7] = terno;
            player.PlayerDetail.UpdatePublicPlayer(string.Join(",", style));
            player.BeginSelfTurn += beginSelfTurn;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeginSelfTurn -= beginSelfTurn;
        }

        public override bool Start(Living living)
        {
            PetChangeTernoEffect petDamageAllEnemyEquipEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetChangeTernoEffect) as PetChangeTernoEffect;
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