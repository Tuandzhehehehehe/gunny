using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects.ContinueElement
{
    public class CE1745 : BasePetEffect
    {
        private int m_type = 0;
        private int m_count = 0;
        private int m_probability = 0;
        private int m_delay = 0;
        private int m_coldDown = 0;
        private int m_added = 0;
        private int m_currentId;

        public CE1745(
          int count,
          int probability,
          int type,
          int skillId,
          int delay,
          string elementID)
          : base(ePetEffectType.CE1745, elementID)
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
            CE1745 ofType = living.PetEffectList.GetOfType(ePetEffectType.CE1745) as CE1745;
            if (ofType == null)
                return base.Start(living);
            ofType.m_probability = this.m_probability > ofType.m_probability ? this.m_probability : ofType.m_probability;
            return true;
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.BeginSelfTurn += new LivingEventHandle(this.Player_BeginSelfTurn);
            player.PlayerClearBuffSkillPet += new PlayerEventHandle(this.Player_PlayerClearBuffSkillPet);
        }

        private void Player_PlayerClearBuffSkillPet(Player player)
        {
            this.Stop();
        }

        private void Player_BeginSelfTurn(Living living)
        {
            --this.m_count;
            if (this.m_count < 0)
            {
                this.Stop();
            }
            else
            {
                this.m_added = living.MaxBlood * 10 / 100;
                living.SyncAtTime = true;
                living.ReduceBlood(this.m_added);
                living.SyncAtTime = false;
            }
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.Game.SendPetBuff((Living)player, this.ElementInfo, false);
            player.BeginSelfTurn -= new LivingEventHandle(this.Player_BeginSelfTurn);
        }
    }
}