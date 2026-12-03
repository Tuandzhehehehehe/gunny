using Game.Logic.PetEffects.ContinueElement;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects.Element.Actives
{
    public class AE1745 : BasePetEffect
    {
        private int m_type = 0;
        private int m_count = 0;
        private int m_probability = 0;
        private int m_delay = 0;
        private int m_coldDown = 0;
        private int m_added = 0;
        private int m_currentId;

        public AE1745(
          int count,
          int probability,
          int type,
          int skillId,
          int delay,
          string elementID)
          : base(ePetEffectType.AE1745, elementID)
        {
            this.m_count = count;
            this.m_coldDown = count;
            this.m_probability = probability == -1 ? 10000 : probability;
            this.m_type = type;
            this.m_delay = delay;
            this.m_currentId = skillId;
        }

        public override bool Start(Living living)
        {
            AE1745 ofType = living.PetEffectList.GetOfType(ePetEffectType.AE1745) as AE1745;
            if (ofType == null)
                return base.Start(living);
            ofType.m_probability = this.m_probability > ofType.m_probability ? this.m_probability : ofType.m_probability;
            return true;
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.PlayerBuffSkillPet += new PlayerEventHandle(this.Player_PlayerBuffSkillPet);
        }

        private void Player_PlayerBuffSkillPet(Player player)
        {
            if (player.PetEffects.CurrentUseSkill != this.m_currentId)
                return;
            player.Game.SendPetBuff((Living)player, this.ElementInfo, true);
            player.AddPetEffect((AbstractPetEffect)new CE1745(2, this.m_probability, this.m_type, this.m_currentId, this.m_delay, this.ElementInfo.ID.ToString()), 0);
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= new PlayerEventHandle(this.Player_PlayerBuffSkillPet);
        }
    }
}