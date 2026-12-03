using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetChangeTernoEquip : BasePetEffect
    {
        private int count;
        private int skillId;
        private String elementID;
        private String terno;

        public PetChangeTernoEquip(int count, int skillId, string elementID) : base(ePetEffectType.PetChangeTernoEquip,elementID)
        {
            this.elementID = elementID;
            this.count = count;
            this.skillId = skillId;
            if (skillId == 576)
            {
                this.suit = "13831|suits628";
            }
        }

        private void method_0(Living living_0)
        {
            for (int x = 0; x < count; x++)
            {
                living_0.Game.sendShowPicSkil(living_0, ElementInfo, true);
            }

            living_0.AddPetEffect(new PetChangeTernoEffect(count, terno, elementID), 0);
        }


        private void player_PlayerBuffSkillPet(Living living)
        {
            bool flag = living.PetEffects.CurrentUseSkill == this.skillId;
            if (flag)
            {
                for (int i = 0; i < this.count; i++)
                {
                    living.Game.sendShowPicSkil(living, base.ElementInfo, true);
                }
                living.AddPetEffect(new PetChangeTernoEffect(this.count, this.suit, base.ElementInfo.ID.ToString()), 0);
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.PlayerBuffSkillPet += new PlayerEventHandle(this.player_PlayerBuffSkillPet);
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet += new PlayerEventHandle(this.player_PlayerBuffSkillPet);
        }

        public override bool Start(Living living)
        {
            PetChangeTernoEquip petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetChangeTernoEquip) as PetChangeTernoEquip;
            bool result;
            if (petAddDamageEquip != null)
            {
                petAddDamageEquip.count = count;
                result = true;
            }
            else
            {
                result = base.Start(living);
            }

            return result;
        }

        // Token: 0x04000711 RID: 1809
        private int m_count;

        // Token: 0x04000712 RID: 1810
        private int m_skillId;

        // Token: 0x04000713 RID: 1811
        private string suit;
    }
}