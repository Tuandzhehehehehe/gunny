using Bussiness;
using Game.Base.Packets;
using Game.Logic;
using Game.Server.GameObjects;
using Game.Server.Managers;

namespace Game.Server.Packets.Client

{
    [PacketHandler(70, "邀请")]
    public class GameInviteHandler : IPacketHandler
    {
        public int HandlePacket(GameClient client, GSPacketIn packet)
        {
            bool flag = client.Player.CurrentRoom != null;
            bool flag2 = flag;
            int playerId = packet.ReadInt();
            bool flag3 = packet.ReadBoolean();
            if (flag2 || flag3)
            {
                GamePlayer playerById = WorldMgr.GetPlayerById(playerId);
                if (playerById == client.Player || playerById == null)
                {
                    return 0;
                }
                GSPacketIn gSPacketIn = new GSPacketIn(70, client.Player.PlayerCharacter.ID);
                if (flag3)
                {
                    if (playerById.IsPlayingOTT)
                    {
                        client.Player.SendMessage("Đối phương đang chơi với người khác.");
                        return 0;
                    }
                    if (playerById.CurrentRoom != null && playerById.CurrentRoom.IsPlaying)
                    {
                        client.Player.SendMessage("Đối phương đang trong trận.");
                        return 0;
                    }
                    if (!playerById.Friends.ContainsKey(client.Player.PlayerCharacter.ID))
                    {
                        client.Player.SendMessage("Đối phương chưa kết bạn với bạn, không thể gửi lời mời.");
                        return 0;
                    }
                    if (!client.Player.Friends.ContainsKey(playerById.PlayerCharacter.ID))
                    {
                        client.Player.SendMessage("Bạn cần kết bạn với đối thủ trước.");
                        return 0;
                    }
                    gSPacketIn.WriteInt(client.Player.PlayerCharacter.ID);
                    gSPacketIn.WriteInt(0);
                    gSPacketIn.WriteInt(0);
                    gSPacketIn.WriteByte(2);
                    gSPacketIn.WriteByte(99);
                    gSPacketIn.WriteByte(0);
                    gSPacketIn.WriteByte(20);
                    gSPacketIn.WriteString(client.Player.PlayerCharacter.NickName);
                    gSPacketIn.WriteByte(client.Player.PlayerCharacter.typeVIP);
                    gSPacketIn.WriteInt(client.Player.PlayerCharacter.VIPLevel);
                    gSPacketIn.WriteString("Oẳn tù tì");
                    gSPacketIn.WriteString("");
                    gSPacketIn.WriteInt(2);
                    gSPacketIn.WriteBoolean(val: false);
                    playerById.Out.SendTCP(gSPacketIn);
                    return 0;
                }
                foreach (GamePlayer player in client.Player.CurrentRoom.GetPlayers())
                {
                    if (player == playerById)
                    {
                        client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, LanguageMgr.GetTranslation("friendnotinthesameserver.Sameroom"));
                        return 0;
                    }
                }
                if (playerById != null && playerById.CurrentRoom == null)
                {
                    gSPacketIn.WriteInt(client.Player.PlayerCharacter.ID);
                    gSPacketIn.WriteInt(client.Player.CurrentRoom.RoomId);
                    gSPacketIn.WriteInt(client.Player.CurrentRoom.MapId);
                    gSPacketIn.WriteByte(client.Player.CurrentRoom.TimeMode);
                    gSPacketIn.WriteByte((byte)client.Player.CurrentRoom.RoomType);
                    gSPacketIn.WriteByte((byte)client.Player.CurrentRoom.HardLevel);
                    gSPacketIn.WriteByte((byte)client.Player.CurrentRoom.LevelLimits);
                    gSPacketIn.WriteString(client.Player.PlayerCharacter.NickName);
                    gSPacketIn.WriteBoolean(client.Player.PlayerCharacter.typeVIP > 0);
                    gSPacketIn.WriteInt(client.Player.PlayerCharacter.VIPLevel);
                    gSPacketIn.WriteString(client.Player.CurrentRoom.Name);
                    gSPacketIn.WriteString(client.Player.CurrentRoom.Password);
                    if (client.Player.CurrentRoom.RoomType == eRoomType.Dungeon)
                    {
                        if (client.Player.CurrentRoom.Game != null)
                        {
                            gSPacketIn.WriteInt((client.Player.CurrentRoom.Game as PVEGame).SessionId);
                        }
                        else
                        {
                            gSPacketIn.WriteInt(0);
                        }
                    }
                    else
                    {
                        gSPacketIn.WriteInt(-1);
                    }
                    gSPacketIn.WriteBoolean(client.Player.CurrentRoom.isOpenBoss);
                    playerById.Out.SendTCP(gSPacketIn);
                }
                else if (playerById != null && playerById.CurrentRoom != null && playerById.CurrentRoom != client.Player.CurrentRoom)
                {
                    client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, LanguageMgr.GetTranslation("friendnotinthesameserver.Room"));
                }
                else
                {
                    client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, LanguageMgr.GetTranslation("friendnotinthesameserver.Fail"));
                }
            }
            return 0;
        }
    }
}
