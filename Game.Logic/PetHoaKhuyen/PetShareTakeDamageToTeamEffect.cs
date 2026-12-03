using System.Collections.Generic;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetShareTakeDamageToTeamEffect : BasePetEffect
    {
        private int count;

        private int probability;

        private int skillId;


        public PetShareTakeDamageToTeamEffect(int count, int probability, int skillId, string elementID) :
            base(ePetEffectType.PetShareTakeDamageToTeamEffect, elementID)
        {
            this.count = count;
            this.probability = ((probability == -1) ? 10000 : probability);
            this.skillId = skillId;
        }


        protected override void OnAttachedToPlayer(Player player)
        {
            player.Game.sendShowPicSkil(player, ElementInfo, true);
            player.BeginSelfTurn += beginSelfTurn;
            player.TakePlayerDamage += takeDamage;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeginSelfTurn -= beginSelfTurn;
            player.TakePlayerDamage -= takeDamage;
        }

        private void takeDamage(Living living, Living source, ref int damageamount, ref int criticalamount)
        {
            List<Player> players = living.Game.GetAllTeamPlayers(living);
            int danoPorPlayer = damageamount / players.Count;
            int danoCriticoPlayer = criticalamount / players.Count;
            foreach (var player in players)
            {
                if (player == living)
                {
                    continue;
                }

                player.SyncAtTime = true;
                player.ReduceBlood(danoPorPlayer + danoCriticoPlayer);
                player.SyncAtTime = false;
                if (player.Blood <= 0)
                {
                    player.Die();
                    if (source != null && source is Player)
                        (source as Player).PlayerDetail.OnKillingLiving(source.Game, 2, player.Id, player.IsLiving,
                            danoPorPlayer + danoCriticoPlayer);
                }
            }

            damageamount = danoPorPlayer;
            criticalamount = danoCriticoPlayer;
        }

        private void beginSelfTurn(Living living)
        {
            count--;
            if (count < 0)
            {
                living.Game.sendShowPicSkil(living, ElementInfo, false);
                Stop();
            }
        }

        public override bool Start(Living living)
        {
            PetShareTakeDamageToTeamEffect petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetShareTakeDamageToTeamEffect) as
                    PetShareTakeDamageToTeamEffect;
            bool result;
            if (petAddDamageEquip != null)
            {
                petAddDamageEquip.count =
                    ((probability > petAddDamageEquip.count) ? probability : petAddDamageEquip.count);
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