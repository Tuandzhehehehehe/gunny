using System;
using Game.Logic;
using Lsj.Util.Text;
using SqlDataProvider.Data;

namespace Game.Server.Rooms
{

    public class FakeRoom : BaseRoom
    {
        private static Random random = new Random(Environment.TickCount);

        private bool isPlaying = false;

        private PveInfo pveinfo;

        public override bool IsPlaying => isPlaying;

        public FakeRoom(int roomId, string roomName, int playerCount, int maxPlayerCount, int roomType, int HardLevel)
            : base(roomId)
        {
            m_playerCount = playerCount;
            m_placesCount = maxPlayerCount;
            Name = roomName;
            switch (roomType)
            {
                case 2:
                    RoomType = eRoomType.Match;
                    isPlaying = true;
                    break;
                case 1:
                    RoomType = eRoomType.Dungeon;
                    isPlaying = true;
                    break;
            }
        }

        private eHardLevel GetRandomHardLevel()
        {
            int num;
            do
            {
                num = random.Next(0, 3);
                if (num != 0 || pveinfo.SimpleGameScript.IsNullOrEmpty())
                {
                    if (num != 1 || pveinfo.NormalGameScript.IsNullOrEmpty())
                    {
                        if (num == 2 && !pveinfo.HardGameScript.IsNullOrEmpty())
                        {
                            return eHardLevel.Hard;
                        }
                        continue;
                    }
                    return eHardLevel.Normal;
                }
                return eHardLevel.Simple;
            }
            while (num != 3 || pveinfo.TerrorGameScript.IsNullOrEmpty());
            return eHardLevel.Terror;
        }

        protected override void Reset()
        {
        }

        public override void Stop()
        {
        }
    }
}
