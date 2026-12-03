using System;
using System.Threading;
using Game.Logic;

namespace Game.Server.Rooms
{
    public class FakeRoomAction : IAction
    {
        private string roomName;

        private int playerCount;

        private int maxPlayerCount;

        private int roomType;

        private int HardLevel;

        private Random rand;

        public FakeRoomAction(string roomName, int playerCount, int maxPlayerCount, int roomType, int HardLevel)
        {
            this.roomName = roomName;
            this.playerCount = playerCount;
            this.maxPlayerCount = maxPlayerCount;
            this.roomType = roomType;
            this.HardLevel = HardLevel;
            rand = new Random();
        }

        public void Execute()
        {
            BaseRoom[] rooms = RoomMgr.Rooms;
            FakeRoom fakeRoom = null;
            int num = rand.Next(rooms.Length);
            for (int i = 0; i < rooms.Length; i++)
            {
                if (!rooms[num].IsUsing)
                {
                    fakeRoom = (FakeRoom)(rooms[num] = new FakeRoom(rooms[num].RoomId, roomName, playerCount, maxPlayerCount, roomType, HardLevel));
                    break;
                }
                num = rand.Next(rooms.Length);
            }
            if (fakeRoom != null && roomType != 1)
            {
                fakeRoom.Start();
                RoomMgr.WaitingRoom.SendUpdateRoom(fakeRoom);
                RoomMgr.WaitingRoom.SendUpdateCurrentRoom(fakeRoom);
            }
            if (roomType == 1 && fakeRoom != null)
            {
                fakeRoom.HardLevel = ((HardLevel != 1) ? ((HardLevel == 2) ? eHardLevel.Normal : ((HardLevel == 3) ? eHardLevel.Hard : ((HardLevel == 5) ? eHardLevel.Terror : eHardLevel.Easy))) : eHardLevel.Easy);
                Thread.Sleep(500);
                fakeRoom.Start();
                fakeRoom.UpdateRoom2(roomName);
                RoomMgr.WaitingRoom.SendUpdateRoom(fakeRoom);
                RoomMgr.WaitingRoom.SendUpdateCurrentRoom(fakeRoom);
            }
        }
    }
}