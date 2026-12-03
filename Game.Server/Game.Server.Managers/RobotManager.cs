using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Game.Server.GameObjects;
using Game.Server.RobotWaiting;
using Game.Server.Rooms;
using log4net;
using Lsj.Util.JSON;
using SqlDataProvider.Data;

namespace Game.Server.Managers
{
    public class RobotManager
    {
        public class Robot
        {
            public string Name { get; set; } = "✿çɦờξm¹tí✿";


            public int Level { get; set; } = 20;


            public int GP { get; set; } = 0;


            public bool Sex { get; set; }

            public int UserType { get; set; } = 1;


            public int VIPLevel { get; set; }

            public byte typeVIP { get; set; } = 2;


            public byte State { get; set; } = 1;


            public byte masterID { get; set; } = 0;


            public byte apprenticeshipState { get; set; } = 1;


            public string VIPExpireDay { get; set; } = new DateTime(2018, 1, 1).ToString();


            public List<Equip> Equips { get; set; } = new List<Equip>
        {
            new Equip()
        };

        }

        public class Equip
        {
            public int ID { get; set; } = 7001;


            public int Strength { get; set; } = 0;


            public int Compose { get; set; } = 0;

        }

        public class RobotRoom
        {
            public int nguoivaophong { get; set; } = randomStatic.Next(2, 4);


            public int nguoivaotoida { get; set; } = 4;


            public string tenphong { get; set; } = "thách đấu vô hạn! vui vô bờ bến";


            public int loaiphong { get; set; } = 2;


            public int capdophoban { get; set; } = 1;

        }

        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static int CurRobotID = -1000000;

        private static Dictionary<int, RobotGamePlayer> RobotGamePlayers = new Dictionary<int, RobotGamePlayer>();

        private static Random randomStatic = new Random();

        public static bool Start()
        {
            try
            {
                CreateBotWaiting();
                string str = "";
                if (File.Exists(".\\robotRoom.json"))
                {
                    str = File.ReadAllText(".\\robotRoom.json");
                }
                List<RobotRoom> list = JSONParser.Parse<List<RobotRoom>>(str);
                if (list == null)
                {
                    list = new List<RobotRoom>
                {
                    new RobotRoom()
                };
                }
                foreach (RobotRoom item in list)
                {
                    RoomMgr.FakeRoom(item.tenphong, item.nguoivaophong, item.nguoivaotoida, item.loaiphong, item.capdophoban);
                }
                File.WriteAllText(".\\robotRoom.json", JSONFormater.Format(JSONConverter.ConvertToJSONString(list)));
            }
            catch (Exception exception)
            {
                log.Error("Robot Init", exception);
                return false;
            }
            return true;
        }
        static void CreateBotWaiting()
        {
            #region Name
            string[] names =
                {
                "Linh","Minh","Hải","Tuấn","Đức","Quang","Hùng","Mạnh","Vinh","Long","Phương","Huy","Thành","Đạt",
                "Dũng","Thắng","Đại","Thành","Hiếu","Thọ","Anh","Vũ","Quốc","Trường","Hoàng","Đông",
                "Thế","Thịnh","Vương","Hoài","Hoàng","Lợi","Quyết","Thiên","Nhật","Phước","Nhân","Hưng",
                "Lâm","Đức","Toàn","Tiến","Tùng","Bình","Đăng","Vân","Cường","Hòa","Nhật","Tâm","An",
                "Đại","Văn","Hải","Hữu","Trung","Điệp","Thái","Nhật","Nam","Bảo","Quân","Trường","Ngọc",
                "Chí","Hùng","Mạnh Ngáo", "Văn Bình", "Duy Lùn", "Chip", "OK", "9999", "love", "Quỳnh Em",
                "Ok", "888","Huy ok", "Tên đăng nhập", "haha", "123456789", "Vip111", "Lucas", "Huyy", "Bố",
                "Oliver", "Kay Trần",
                "Hermec", "Hằng Nga", "Bé", "Bé An", "Quang Tèo", "Ỷ Lan", "Luke", "Cu To", "Cu 1m",
                "Isaac", "8 lạng", "9 Cân", "1 Cân", "LOL", "Chípp", "Xúc Xắc", "Namthan", "Ryan", "Jack",
                "Đức Loz", "Levi", "Ba Số", "Thăng Long", "Bémy", "Chảnh Chó", "Bé Chanh", "hahaha", "LOVE1", "ĐẤNG",
                "Đấng", "Bá", "Cân Hết", "Súc Vật 1", "HeyU", "TiVi", "Tủ Lạnh", "Thắng", "Huyền Em", "My love",
                "Eden", "7Elevent", "Thắng Sevent", "Sevent", "Duy Chim Bé", "Trang Đần", "Huyền Múp", "Dominic", "HIHI1", "Gà Con",
                "Khá Bá", "Mèo", "Adam", "Meo Meo", "Lếu Lều", "I Am My", "III", "4444", "5555", "6666",
                "3333", "1111", "9999", "8888", "Leo1", "Leo2", "Luân Kuty", "Nhok Xinh", "Bướm", "Xa Em",
                "Leo", "Loveee", "Lão Tam", "Đệ", "Đệ Nhị", "LU KA CHIM", "dUYYY", "YYYY", "123", "1234",
                "12345", "Thắng 36", "Đệ Nhị", "ĐEN", "Bóng", "Nhão", "Gon", "Bông Gòn", "Ngu Vl", "Justin",
                "Rách", "Đạt Chấy", "Sơn Dầu", "Bi", "Cổ Lễ", "Diamon", "Robo", "Max", "Thang1", "DUY2",
                "kkkk", "99999", "88888", "777777", "1669", "1996", "Nam Đần", "Bee", "Bê Trần", "Quỳnh",
                "Ngọc Anh", "T1", "Nhớ Em", "Alex", "Lão Tứ", "Đệ Nhất", "Su", "Su Hào", "Tét", "Test1",
                "Test2", "Test3", "Test4", "Test5", "Tets6", "Vinh Râu", "Trà Đá", "Trà Sữa", "Su Su", "Gunny1",
                "Hayy", "Khánh An", "Khánh Tró", "Steven", "Tên gì", "Múc", "Cân Cả Sever", "Vụt", "Chịch", "Khang2k8",
                "Đắc Điền", "Duy Tùng", "King", "Kings", "Khá 1", "An Ann", "Alan", "AnhPhong", "Đông Phong", "Ác Bá",
                "Sờ Ting", "Năm Sao", "Chủ Lò Gạch", "Jeremy", "Mỹ Lệ", "Hào", "Cafe1", "4 Chân", "Kaden", "Nguu",
                "Oscar", "Ocean", "Bé Xinh 1", "sdfsd", "ghjg", "Tý", "Tú", "Admit", "Mít", "Táo Tầu",
                "Tèo", "Cát", "Cát Sa Mạc", "Tô Hiệu", "Lim", "Lin1", "Linh", "Khánh Linh", "Trúc", "Anhh",
                "Nháp", "Bin", "Mey", "Mey Mey", "Bóng Cười", "Thành Chủ Tịch", "Thánh", "Elliot", "Nhất", "Thất Bát",
                "Tài Lộc", "8386", "Mạnh Nát", "Jax", "Say24h", "24h", "24k", "1h", "Ô Tô Kê", "Linh1",
                "Nhàn Nguyen", "Nguyen", "Lép", "Nếu Nều", "Vếu", "Vếu Kìa", "Vếu To", "Chim 1 mét", "Cu Dài 1 Mét", "kkkkk",
                "Bảo", "Khánh Lynk", "Lynh Lee", "lee", "3 Số", "Hải Bánh", "Cody", "Gunner", "Cu Cu", "Bánh Bao",
                "Ryy", "gaga", "Mesi", "Mạnh Ngáo", "Duy Ngáo", "Trang Ngáo", "Lâm Loz", "Cày Chay", "Farm", "Top1",
                "Eduardo", "Spencer", "Lukas", "Damien", "Dallas", "Conner", "Travis", "Knox", "Raymond", "Peyton",
                "Vip111", "Vip222", "Ngáo", "Chó Con", "Bé Con", "Bé Điệu", "Cash", "One", "Bắp", "Chuối",
                "Lùn", "Ly", "k1k2", "10A8", "Hay u", "Loz", "Náttt", "Shit", "Bánh Khoai", "Cóc",
                "Lão Đại", "Thập Tứ", "Đẳng Cấp", "Anh Em", "Caidet", "Mafia", "MảiA", "Maya", "Mây", "Lu Gạch",
                "Hòn Đá", "Anh Bâu", "Trẩu", "Chim Cút", "Trạch", "Lươn", "Louis", "Lâm Thồn", "Back", "Tí",
                "Ti", "Biiii", "Óc", "Cu To", "Quang1", "Thái96", "Phoenix", "Hùng", "Xoài", "Johnny",
                "Edwin", "Julius", "Barrett", "Leon", "Tyson", "Tobias", "Edgar", "Dominick", "Marshall", "Marco",
                "Mai", "ĐẦN", "Andy", "Cruz", "VipOne", "Number 1", "Đại Da", "Đại Gia", "Rocket 1h", "Enzo",
                "Bình", "Jett", "Khánh 85", "Mèoo", "Miuu", "Miu", "Coty", "Erik", "Tờ Rang", "Láo",
                "bẾCH", "Bếch", "Mic", "Axit", "lÂMMM", "Lấm", "Lấm1", "Xuân Quý", "Tùng", "Tuấn Lùn",
                "OCE", "ACE", "Ô Cê", "ggggg", "Hynf", "Huỳn", "Sắc", "City", "Bết", "Tị",
                "Beeee", "Nam", "Anhh", "AnhNguyen", "Shock", "kkkkk", "Pet", "Tỏi", "Tìa", "Tài",
                "Mạnh Cuto", "Nam Cuti", "Cu Tí", "Noel", "Tía", "Hex", "Romeo", "Naul", "Like", "1 Like",
                "Leland", "Kash", "Abram", "Derrick", "Kade", "Gunnar", "Prince", "Brendan", "Leonel", "Kason",
                "ram BO", "Legend", "Cáo", "Jay", "Cáo Ngây Thơ", "Lão", "Lão Đại", "Bôn", "A Thành", "Iunu",
                "INU", "Rẻ Rách", "Rick", "RickVip", "lala", "Lala", "La La", "Theo", "Băm", "Oách",
                "Chén", "con cec", "Con Căc", "Cặc", "Biu Biu", "Pew", "Pew Pew", "Ace", "AEC", "Cô Ba",
                "Tatoo", "Chính", "Chandler", "Milo", "Mi Lô", "Out", "Damon", "Out Trình", "Chấp Hết", "Hmmm",
                "louis", "Hugo", "BeNgok", "Ma Nữ", "Tiên", "Tip", "Ocee", "Okey", "Lớp", "Đớp",
                "Ăn Tao Đi", "Tuổi Loz", "Cô Cô", "Fuch", "You", "Love Me", "Mee", "Toàn", "Brock", "Full Dame",
                "MenDZ", "MrHips", "Gà Con", "Gà Tre", "Gà Chọi", "Gà vl", "tti", "OMG", "sU", "Súu",
                "Cuuu", "Taylor", "Cíu Em", "Nico", "Tao Chấp Hết", "1 Mình", "Auto", "Coin", "Coins", "Xu",
                "Mose", "Cyrus", "Kay Trần", "Davis", "Sơn Đồng", "Sơn Dầu", "Sơn Hồng", "Khanh Hồng", "Củ Chuối", "Mathew",
                "Thuốc Lắc", "1 Hit", "Queen", "Ty", "Tỵ", "Tị", "Hân Hân", "HanHan", "Ngọc", "omgt",
                "Jerry", "Ryland", "Ahmed", "Saul", "Sterling", "Dennis", "Lawrence", "Zayne", "Bodhi", "Arjun",
                "CLGT", "WTF", "hahahaha", "Tony", "Téo", "TEO", "Ông Nội", "Khầy Ông Nội", "Thầy", "Cấp 3",
                "Nát vl", "abc", "abcd", "kkkkk", "Vip1111", "Bolero", "Mai Âm Nhạc", "Xuân Quý", "Xoài Top", "TOP",
                "Bem Bem", "Luka", "Vân Anh", "Cô Ca", "Justice", "Alone", "CÍUUUUU", "Help Me", "Tên Đăng Nhập", "Royce",
                "Asa", "RolROYCE", "My Huỳn", "Han", "ToBaCo", "Roy", "Phát La", "Míttt", "JET", "Case",
                "Báo", "Báo Con", "Báo Mẹ", "Bae", "Baby", "Bay Mach", "OOO", "0Like", "Thả Tim", "Chuồn Chuồn",
                "Bím", "Bim Bim", "Nốc Ao", "Sam", "Anh Hùng", "NamTuoc", "Trần", "Nguyễn", "Nguyên", "Phúc",
                "Thức", "Issac", "Doreamon", "Giai Nhân", "Mỹ Nhân", "Mỹ Nam", "Đánh Lẻ", "Sinh", "Xinh", "Xynh",
                "Cóc", "Ếch", "Chim Lợn", "Chấm Hết", "Tea", "Milk", "SO SO", "Sò Lông", "BÉO", "Béo",
                "Beo", "Beoo", "NIIII", "NICO", "ROBIN", "Phắc", "Oe Oe", "Cannon", "ChaCha", "Tatum",
                "Kobe", "CoBe", "Quỳnh Nhi", "Nát Gáo", "Team", "Joe", "Farmm", "11112", "112233", "99",
                "oki", "Okeyy", "Duke", "Chiến", "London", "Chiến 98", "Boston", "Moscown", "Lennon", "LemONT",
                "ONT", "Talon", "GoGo", "Lest Go", "Hân Hân", "Bo", "Bựa", "CyTi", "CuTi", "CuCon86",
                "Cò", "Cò89", "Huỳnh199z", "Phuc199x", "199x", "1987", "1945", "An2012", "Ju Ju", "LÚ",
                "Lú Vl", "Như 1", "Ramon", "Random", "Đế Vương", "Niko", "Đỉnh", "ViThan", "CaChua", "Titan",
                "Vu To", "Vếu To", "Mess", "Zayn", "Donate", "Nạp 10 Củ", "10 Củ", "1m", "5 Củ", "Kelvin",
                "Khoai", "Mem", "Men", "Đức Xúc", "Dương 86", "lÂM", "Đại8x", "Yaaaa", "yooo", "Yooo",
                "Mack", "Max", "Iphone", "Phone9", "Kylan", "CogNghe", "Robin", "EEE", "Được Của Nó", "Mútt",
                "Liếm", "Bus", "Bú", "anhhh99", "Valentino", "Tâm8686", "Tâm8386", "AnhTam", "Lee", "Lầy",
                "Cuối Năm Lấy Vợ", "Rex", "Call", "Call me", "Casen", "Tripp", "Hùng1", "Hùng1990", "Toby", "BoDy",
                "Kis", "Kít", "RoCo", "Trần", "Quỳnh Đu Bai", "Kyree", "DuBai", "hix", "Hĩm", "Hỉm",
                "Tẹt", "Ngố", "Cả Ngố", "Quang Đca", "Thái ĐZ", "Blaze", "Lady", "Strong Girl", "Girl 16", "Đức BMT",
                "Daophaptunghoanh", "Lầy", "Ray", "Zai Tân", "Crew", "Tân Thủ", "Romeo", "Romei", "Romeos", "Hero",
                "Tình Hero", "Harper", "Rpper", "Ráp Bơ", "Ráp Pơ", "Chaim", "Train1", "Train2", "Cá Viên", "Phờ Bò",
                "Alonso", "Amos", "Vens", "Vin Home", "Homie", "House", "Jon", "Bobby", "Cơm Rang", "Ben",
                "Benz", "Polive", "Live1", "Live2", "Police", "Bê", "Kingsley", "King Star", "Wayne", "Bóng 1",
                "Apollo", "VeRU", "I Am H", "Luccai", "Bentlee", "Cai", "Web", "Adam", "Adam1", "Eva",
                "Axits", "Look At Me", "Train2", "Tran3", "Tran4", "Dash", "tung1", "Tung2", "Tunbg3", "Kody",
                "Tung4", "Téttt", "Ảo Ảnh", "Xinhhhh", "Looky", "678", "789", "012", "Maxim", "Max",
                "Min", "Bo Bo", "Aaden", "Channing", "HO HO", "Zerro", "Dola", "dola", "Dolas", "Neymar",
                "Hùng JR", "Mou Mou", "Hung1", "Hung2", "Thanchet", "Thanchet1", "Duycon", "Duy Lun", "Trang Em", "Huyền Em",
                "Bé Iu", "NYC", "NYC2", "NYC1", "Block", "FB", "Maxton", "Lu y Vui Tươi", "Ben Lì", "Quân4",
                "Quân Tám", "Đỏ ĐEn", "Rene", "Nát Tươm", "Vincenzo", "Hân1", "Trang Trang", "Mys", "BeMyXynk1", "Dung8x",
                "Kiên Nát", "Kiên Đấu", "ABCD", "Kase", "MIUUUU", "Van", "MU", "Sonny", "Fan Cung", "Open",
                "Thuc1990", "Tông Tào", "Đông Tào", "Phương1", "Vy1", "Mnie", "Candy", "okkk1", "MaiMai", "Tùng8x",
                "Điền vI Vu", "Duy Tùng 8x", "Gánh Hết", "Cân Hết", "B00000000", "SOME", "XNXX", "XVIDEO", "PORN", "kay kay1096",
                "Cu Teo 1996", "Anh9x", "Đạo Tặc", "XIAO CHAO MENG", "Đế Chế", "Top One", "Vius", "Landry", "Virus", "Hà Mã",
                "4 Cân", "SOVO", "fAM1", "Fam1", "Fan", "Justus", "Tây Độc", "Ruby1", "RuBy", "Đông Phong",
                "Củ Cải", "Đần", "Toàn91", "BoDe", "Bê Đê", "Củ Chuối", "Ócccc", "FARMMMM", "Cô Lô Nhuê", "Cổ Nhuế",
                "Khánh Hội An", "Phố Cổ HN", "Vivu", "Bứm", "TứnAnh", "Vâu", "Vâu2", "Anh Bâu", "Anh Bầu", "Kenny",
                "Bầu Kiên", "Kiên Máy Cày", "Mỳ Tôm", "ShuShi", "Mum Mum", "mum1", "thang1", "duc1", "co1", "duy1",
                "thai1", "hung1", "Rey", "Key", "Thu1", "Hải Nguyên", "Mạnh kk", "Bình96", "Tốp1", "Đuuuu",
                "Đìu", "Á Đù", "VCL1", "VCL2", "VoLam1", "Volam", "Tuananh", "1996", "9996", "20021998",
                "nyc1", "Valentin", "Long1", "Long Huỳnh", "Thư Thư", "Bé Thư", "Thư Live Dạo", "Live Dạo", "Nhok1", "Musa",
                "Ken", "Ken1", "Chaco", "0987444556", "0974658985", "0339555448", "Steve", "Sevent", "Mút 1ST", "Boom Nè",
                "Huy Nè", "Huntor", "Taiwan", "Gió", "Hải Chiều", "Avis", "Quên", "Seamus", "Ro Xì", "Xịp 7 Màu",
                "Sịp RÁCH", "Bướmmm", "Tokuda", "mai1minh", "Davin", "Kevin", "King Of War", "King1", "King2", "King3",
                "Syden", "hux", "Hexx", "Lux", "Lux1", "Bo Đì", "Louie", "Ava", "Tèo Em", "Tèo Anh",
                "Crush", "Dame", "Robin", "Damage", "Yasua", "Cân 1", "Cậu Cả", "Cậu 2", "Cậu 3", "Tom",
                "Tom1", "Chevy", "Chery", "Hải Đần", "Đù1", "One", "Ba Số", "Ét Ô Ét", "Bishop", "Bánh Bèo 9x",
                "Tèo Teo", "0885954462", "Ma Đô La", "Alons", "lon1", "Vipp", "Leesin", "Bão", "Bảo", "Lover"
                };
            #endregion
            Random r = new Random();
            int countBot = 50;
            List<Robot> listPlayer = new List<Robot>();
            for (int i = 0; i < countBot; i++)
            {
                string name = string.Format($"{names[r.Next(0, names.Length - 1)]} {names[r.Next(0, names.Length - 1)]}");
                listPlayer.Add(new Robot()
                {
                    typeVIP = 2,
                    Name = $"{name}",
                    Level = r.Next(25, 28),
                    GP = r.Next(1200489, 2519637),
                    Sex = new[] { true, false }[r.Next(1)],
                    UserType = 1
                });
            }

            PlayerInfo playerInfo = new PlayerInfo();
            foreach (Robot player in listPlayer)
            {
                try
                {
                    RobotGamePlayer robotGamePlayer = new RobotGamePlayer(CurRobotID, new PlayerInfo
                    {
                        IsAutoBot = true,
                        ID = CurRobotID,
                        GP = player.GP,
                        Grade = player.Level,
                        NickName = player.Name,
                        Texp = new TexpInfo(),
                        Sex = player.Sex,
                        State = player.State
                    });

                    if (player.Level >= 20)
                    {
                        playerInfo.apprenticeshipState = player.apprenticeshipState;
                    }

                    playerInfo.masterID = player.masterID;
                    playerInfo.VIPLevel = player.VIPLevel;

                    DateTime vipExpireDate;
                    if (DateTime.TryParse(player.VIPExpireDay, out vipExpireDate))
                    {
                        playerInfo.VIPExpireDay = vipExpireDate;
                    }
                    else
                    {
                        playerInfo.VIPExpireDay = DateTime.MinValue;
                    }

                    playerInfo.typeVIP = player.typeVIP;

                   // foreach (EquipBot equip in player.Equips)
                   // {
                    //    for (int i = 0; i < equip.itemID.Count; i++)
                    //    {
                    //        robotGamePlayer.Equip(equip.itemID[i], equip.Strength, equip.Compose);
                    //    }
                   // }

                    WorldMgr.AddPlayer(CurRobotID, robotGamePlayer);

                    if (player.UserType == 1)
                    {
                        RoomMgr.WaitingRoom.AddPlayer(robotGamePlayer);
                    }

                    RobotGamePlayers.Add(CurRobotID--, robotGamePlayer);
                }
                catch (Exception Err)
                {
                    log.Error("Error when loading robot, robot name: " + player.Name, Err);
                }
            }
        }
    }
}
