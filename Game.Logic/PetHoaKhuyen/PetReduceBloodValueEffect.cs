using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetReduceBloodValueEffect : AbstractPetEffect
    {
        private int int_0;

        private int blood;

        private bool percent;

        public PetReduceBloodValueEffect(int count, int value, bool percent, string elementID) : base(ePetEffectType.PetReduceBloodValueEquip, elementID)
        {
            int_0 = count;
            blood = value;
            this.percent = percent;
        }

        private void method_0(Living living_0)
        {
            int_0--;
            if (ElementInfo.Pic != -1)
            {
                living_0.Game.sendShowPicSkil(living_0, Info, false);
            }
            if (int_0 < 0)
            {
                living_0.Game.sendShowPicSkil(living_0, Info, false);
                Stop();
            }
            else if (living_0.Game.RoomType == eRoomType.Match || living_0.Game.RoomType == eRoomType.Freedom)
            {
                living_0.SyncAtTime = true;
                if (!percent)
                {
                    living_0.RemoveBlood(blood);
                }
                else
                {
                    int value = living_0.Blood / 100 * blood;
                    living_0.RemoveBlood(value);
                }
                living_0.SyncAtTime = false;

                if (living_0.Blood <= 0)
                {
                    living_0.Die();
                }
            }
        }

        public override void OnAttached(Living living)
        {
            living.BeginSelfTurn += method_0;
        }

        public override void OnRemoved(Living living)
        {
            living.BeginSelfTurn -= method_0;
        }

        public override bool Start(Living living)
        {
            PetReduceBloodValueEffect petReduceBloodEquip2 = living.PetEffectList.GetOfType(ePetEffectType.PetReduceBloodValueEquip) as PetReduceBloodValueEffect;
            bool result;
            if (petReduceBloodEquip2 != null)
            {
                petReduceBloodEquip2.int_0 = int_0;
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
