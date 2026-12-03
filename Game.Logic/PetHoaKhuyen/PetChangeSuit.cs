using System;
using Game.Logic.PetEffects;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetHoaKhuyen
{
    // Token: 0x0200011D RID: 285
    public class PetChangeSuit : BasePetEffect
    {

        private string StyleDefaut;
        private string StyleChange = ",,,,,,,13831|suits628,,,,,,,,";
        private int userID;
        private int Hide;
        private string Style;
        private string Skin;
        private string Colors;
        private Boolean Sex;
        private int HideChange = 1111121221;
        private Boolean SexChange = false;
        private string SkinChange = "";
        private string ColorChange = ",,,,,,,,,,,,,,,";
        // Token: 0x06000977 RID: 2423 RVA: 0x0003B984 File Offset: 0x00039B84
        public PetChangeSuit(int count, int skillId, string elementID) : base(ePetEffectType.PetChangeSuit, elementID)
        {
            this.m_count = count;
            this.m_skillId = skillId;
            if (skillId == 576)
            {
                this.suit = ",,,,,,,13831|suits628,,,,,,,,";
            }
        }

        // Token: 0x06000978 RID: 2424 RVA: 0x0003B9C8 File Offset: 0x00039BC8
        public override bool Start(Living living)
        {
            PetChangeSuit petChangeSuit = living.PetEffectList.GetOfType(ePetEffectType.PetChangeSuit) as PetChangeSuit;
            bool flag = petChangeSuit != null;
            bool result;
            if (flag)
            {
                petChangeSuit.m_count = this.m_count;
                result = true;
            }
            else
            {
                result = base.Start(living);
            }
            return result;
        }

        // Token: 0x06000979 RID: 2425 RVA: 0x0003BA10 File Offset: 0x00039C10
        protected override void OnAttachedToPlayer(Player player)
        {
            player.PlayerBuffSkillPet += new PlayerEventHandle(this.player_PlayerBuffSkillPet);
        }

        // Token: 0x0600097A RID: 2426 RVA: 0x0003BA26 File Offset: 0x00039C26
        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= new PlayerEventHandle(this.player_PlayerBuffSkillPet);
        }

        // Token: 0x0600097B RID: 2427 RVA: 0x0003BA3C File Offset: 0x00039C3C
        private void player_PlayerBuffSkillPet(Living living)
        {
            bool flag = living.PetEffects.CurrentUseSkill == this.m_skillId;
            if (flag)
            {
                for (int i = 0; i < this.m_count; i++)
                {
                    living.Game.sendShowPicSkil(living, base.ElementInfo, true);
                }
                var player = living as Player;
                IGamePlayer gp = player.PlayerDetail;
                this.userID = gp.PlayerCharacter.ID;
                this.Style = gp.PlayerCharacter.Style;
                this.Hide = gp.PlayerCharacter.Hide;
                this.Sex = gp.PlayerCharacter.Sex;
                this.Skin = gp.PlayerCharacter.Skin;
                this.Colors = gp.PlayerCharacter.Colors;
                living.Game.SendChangeStyle(this.userID, this.StyleChange, this.HideChange, this.SexChange, this.SkinChange, this.ColorChange);
            }
        }

        // Token: 0x04000711 RID: 1809
        private int m_count;

        // Token: 0x04000712 RID: 1810
        private int m_skillId;

        // Token: 0x04000713 RID: 1811
        private string suit;
    }
}
