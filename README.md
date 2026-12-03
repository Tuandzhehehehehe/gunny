# Gunny Private Server (DDTank + Radmin VPN + PvP AI Bot)

Source code đầy đủ của hệ thống **Gunny / DDTank Private Server** (chạy trên Windows, .NET Framework 4.8, SQL Server, IIS, kèm Launcher Flash tích hợp sẵn không cần trình duyệt cũ và Bot AI PvP).

---

## 1. Cấu trúc Source Code (`src` gồm những gì?)

### A. Backend Game Server (C# / .NET — Solution `GunnyAE.sln`)
| Thư mục / File | Vai trò |
| :--- | :--- |
| **`Game.Base/`** | Thư viện lõi networking (TCP Socket, `GSPacketIn`, `BaseServer`, `BaseClient`, mã hóa gói tin, command/config loader). |
| **`SqlDataProvider/`** | Lớp kết nối SQL Server (`Sql_DbObject`), các model dữ liệu (`PlayerInfo`, `ItemInfo`, `PetInfo`, `QuestInfo`...) và Entity Framework models. |
| **`Bussiness/`** | Tầng truy vấn nghiệp vụ gọi Stored Procedure (`PlayerBussiness`, `ProduceBussiness`, `ServiceBussiness`, `ConsortiaBussiness`...) và đọc cấu hình game (`GameProperties`). |
| **`Game.Logic/`** | Toàn bộ logic chiến đấu PvP & PvE (bản đồ, đạn, vật lý, gió, kỹ năng, `PVPGame`, `PVEGame`, và **`BotCommand.cs`** điều khiển AI Bot PvP bắn có độ lệch tự nhiên theo gió/khoảng cách). |
| **`Game.Server/`** | Logic máy chủ game chính: xử lý gói tin client (Sảnh, Túi đồ, Tiệm rèn, Shop, Pet, Nông trại, Totem, Châu báu, Thẻ bài, Chiến hồn, VIP, Guild, Nhiệm vụ, Sự kiện, Phó bản, Đấu trường...). |
| **`Center.Server/` & `Center.Service/`** | Máy chủ trung tâm (`Center.Service.exe`): quản lý trạng thái server, đăng ký danh sách máy chủ (`ServerMgr`), WCF Service (`net.tcp://127.0.0.1:2109`) cho web `Tank.Request` lấy `ServerList`, đồng bộ Guild/Boss/thông báo toàn server. |
| **`Fighting.Server/` & `Fighting.Service/`** | Máy chủ chiến đấu liên phòng (`Fighting.Service.exe`, cổng `9308`): ghép trận PvP, quản lý trận đấu PvP & AI Bot. |
| **`Road.Service/`** | Tiến trình chạy Game Server chính (`Road.Service.exe`, cổng `9200`) mà client Flash kết nối trực tiếp để chơi. |

### B. Web Request & Tài nguyên Flash Client
| Thư mục / File | Vai trò |
| :--- | :--- |
| **`Tank.Request/`** | Ứng dụng ASP.NET (chạy trên IIS tại `/request`): xác thực đăng nhập/đăng ký (`launcher_auth.ashx`), trả danh sách server (`ServerList.ashx`), tạo & xuất các file XML dữ liệu game (`TemplateAllList.xml`, `ShopItemList.xml`, `QuestList.xml`, `ActiveList.xml`, `CelebList/*.xml`...) và chứa toàn bộ tài nguyên Flash trong `Tank.Request/flash/` (`Loading.swf`, `config.xml`, `2.png`, `ui/vietnam/xml/xml.png`...). |
| **`Road.Flash/` & `Tank.Flash/`** | Thư viện helper tạo XML cho Flash (`FlashUtils`) và web wrapper Flash cũ. |
| **`PolicyServer843.cs` & `PolicyServer843.exe`** | Socket Policy Server nhỏ gọn mở cổng `843` (`<cross-domain-policy>`) bắt buộc để Flash Player cho phép kết nối TCP tới cổng `9200`. |

### C. Client Launcher & Thư viện phụ trợ
| Thư mục / File | Vai trò |
| :--- | :--- |
| **`GunnyLauncher/`** | Source C# WinForms của Launcher (`GunnyLauncher.exe`) nhúng sẵn Flash Engine (`winfl.ocx`, `c___lib.dll`, `runtime.dll`) — chơi trực tiếp trên Windows 10/11 không cần cài Flash trình duyệt. |
| **`GunnyLauncher_GuiBanBe.zip`** | Gói Launcher đã đóng gói sẵn (gồm `GunnyLauncher.exe`, `c___lib.dll`, `runtime.dll`, `winfl.ocx`) để gửi cho bạn bè giải nén và chơi ngay. |
| **`LSJ/` & `packages/`** | Các thư viện DLL bên thứ ba (`Lsj.Util`, `MoreLinq`, `Costura.Fody`, `log4net`, `EntityFramework`, `Newtonsoft.Json`...). |

### D. Database & Script tiện ích ở thư mục gốc
| Thư mục / File | Công dụng |
| :--- | :--- |
| **`Database/`** | Chứa sẵn 3 file backup nén đầy đủ: `Db_Member.zip`, `Db_Tank.zip`, `Db_Tank41.zip` (đã unlock full chức năng, fix lỗi VIP 10+ và mật khẩu sẵn sàng). |
| **`SetupNewPC.bat` & `SetupNewPC.ps1`** | **Script cài đặt tự động 1-click trên máy mới** (tự Restore 3 DB, tự cập nhật IP & SQL vào mọi file config, tự tạo IIS `/request`, tự phân quyền thư mục và mở Firewall). |
| **`StartServer.bat`** | Khởi động lần lượt `PolicyServer843.exe` → `Center.Service.exe` → `Fighting.Service.exe` → `Road.Service.exe`. |
| **`StopServer.bat`** | Tắt nhanh các tiến trình server Gunny. |
| **`OpenFirewall80_81.bat`** | Mở Windows Firewall (Inbound TCP) cho 3 cổng `80`, `843`, `9200` (chạy bằng **Run as Administrator**). |
| **`PlayGunny.bat`** | Mở nhanh `GunnyLauncher.exe` trên máy chủ. |

---

## 2. Sơ đồ Cổng (Ports) & Cơ sở dữ liệu (Databases)

### Cổng mạng sử dụng
| Dịch vụ | Địa chỉ / Cổng | Ghi chú |
| :--- | :--- | :--- |
| **IIS (`Tank.Request`)** | `0.0.0.0:80` (HTTP) | Phục vụ `/request/...` và Flash client. Cần mở Firewall nếu chơi LAN/VPN. |
| **Flash Policy Server** | `0.0.0.0:843` (TCP) | Bắt buộc mở để Flash nối socket game. Cần mở Firewall. |
| **Game Server (`Road.Service`)** | `<IP_MAY_CHU>:9200` (TCP) | Cổng vào game chính. Cần mở Firewall. |
| **Center Server (`Center.Service`)** | `127.0.0.1:9302` & `127.0.0.1:2109` | Chỉ dùng nội bộ trên máy host (socket `9302` + WCF `2109`). |
| **Fighting Server (`Fighting.Service`)** | `127.0.0.1:9308` | Chỉ dùng nội bộ trên máy host. |

> **Lưu ý kỹ thuật về cổng `9200`:** Client Flash (`2.png`) tự cộng `+69` vào số cổng nhận từ `ServerList.ashx`, nên `ServerList.cs` tự trừ `69` (trả về `9131` → client nối đúng vào `9200`). Trong database `Server_List` vẫn luôn để `Port = 9200`.

### 3 Database SQL Server bắt buộc
1. **`Db_Member`** — Lưu tài khoản đăng nhập (`Mem_Account`: `Email`, `Password` MD5, `IsBan`...).
2. **`Db_Tank`** — Lưu dữ liệu tĩnh toàn game (`Shop_Goods`, `Shop`, `Shop_Goods_Box`, `Quest`, `Active`, `Pve_Info`, `Server_Config`, `Map`, `Ball`...).
3. **`Db_Tank41`** — Lưu dữ liệu nhân vật & máy chủ (`Sys_Users_Detail`, `Sys_Users_Goods`, `Sys_Users_Pet`, `Sys_VIP_Info`, `User_Messages`, `Server_List`...).

---

## 3. Hướng dẫn Set Up trên máy mới (Cách nhanh 3 phút — Khuyến nghị)

Repo đã đóng gói sẵn **full source + binaries + 3 Database (`Database/*.zip`) + script cài đặt tự động (`SetupNewPC.bat`)**. Trên máy mới chỉ cần làm đúng 4 bước:

### Bước 1: Cài 2 phần mềm nền tảng trên Windows 10/11
1. **SQL Server Express** (2019 hoặc 2022, instance mặc định `.\SQLEXPRESS`):
   - Trong lúc cài (hoặc chỉnh trong SSMS sau khi cài), bật chế độ **Mixed Mode (SQL Server and Windows Authentication)** và bật tài khoản **`sa`** (đặt mật khẩu, ví dụ `123123`).
2. **Bật IIS + ASP.NET 4.8** có sẵn của Windows:
   - Mở Start → tìm **`Turn Windows features on or off`** → tích chọn:
     - `Internet Information Services` → `World Wide Web Services` → `Application Development Features` → tích **ASP.NET 4.8**, **.NET Extensibility 4.8**, **ISAPI Extensions**, **ISAPI Filters**.
     - `Web Management Tools` → **IIS Management Console**.
3. *(Nếu chơi cùng bạn bè qua mạng)* Cài **Radmin VPN**, tạo 1 phòng mạng và lấy IPv4 dạng `26.x.x.x` của máy host. *(Chơi 1 mình thì dùng `127.0.0.1`.)*

### Bước 2: Tải source về máy
```bash
git clone https://github.com/Tuandzhehehehehe/gunny.git D:\gunny
```
*(Có thể đặt ở thư mục khác cũng được, miễn đường dẫn không có dấu tiếng Việt.)*

### Bước 3: Chạy script cài đặt tự động `SetupNewPC.bat`
1. Chuột phải vào **`SetupNewPC.bat`** → chọn **Run as administrator**.
2. Nhập lần lượt theo hướng dẫn trên màn hình (nhấn `Enter` để dùng giá trị mặc định):
   - **IP máy chủ:** tự nhận IP Radmin VPN nếu đang bật, hoặc `127.0.0.1`.
   - **SQL Server Instance:** `.\SQLEXPRESS`
   - **Tài khoản / mật khẩu SQL:** `sa` / `123123`
3. Script sẽ **tự động làm hết toàn bộ**:
   - Giải nén & Restore cả 3 database (`Db_Member`, `Db_Tank`, `Db_Tank41`) + cập nhật IP trong `Server_List`.
   - Tự cập nhật IP, đường dẫn thư mục và chuỗi kết nối SQL vào toàn bộ file `.config` và `config.xml`.
   - Tự tạo ứng dụng IIS `/request` trỏ vào `Tank.Request` và phân quyền ghi thư mục.
   - Tự mở Windows Firewall cho 3 cổng `80`, `843`, `9200`.

### Bước 4: Chạy Server & Vào game
1. Nháy đúp **`StartServer.bat`** → chờ khoảng **30–60 giây** cho 4 cửa sổ server (`PolicyServer843`, `Center.Service`, `Fighting.Service`, `Road.Service`) khởi động xong.
2. Mở trình duyệt kiểm tra nhanh: `http://<IP_MAY_CHU>/request/serverlist.ashx?rnd=123` → thấy `value="true" message="Success!"` là đã online.
3. Chạy **`PlayGunny.bat`**, nhập IP máy chủ và đăng nhập (hoặc bấm **Đăng ký mới**):
   - Tài khoản test có sẵn: `tuandz` / `123456` (VIP 12, full tài nguyên)
   - Tài khoản Top 1 BXH: `duyquapro123vn` / `123456` (pass cấp 2: `123321`)
   - Mọi tài khoản BXH cũ khác (Top 2 `thienan2022`, Top 3 `wattee4`...): mật khẩu `123456`.
4. **Gửi cho bạn bè chơi chung:** Gửi duy nhất file **`GunnyLauncher_GuiBanBe.zip`**. Bạn bè giải nén ra, vào chung phòng **Radmin VPN**, mở `GunnyLauncher.exe` và nhập IP Radmin của máy host là chơi được ngay!

---

<details>
<summary><b>Xem thêm: Hướng dẫn cài đặt thủ công từng bước (nếu không chạy SetupNewPC.bat)</b></summary>

### Bước 1: Cài đặt phần mềm nền tảng
1. **Hệ điều hành:** Windows 10 / Windows 11 (64-bit).
2. **SQL Server** (khuyến nghị SQL Server 2019/2022 Express, instance `.\SQLEXPRESS`) + **SSMS** (SQL Server Management Studio).
   - Khi cài bật chế độ **Mixed Mode (SQL Server authentication and Windows authentication)**.
   - Bật tài khoản `sa` (ví dụ mật khẩu `123123`) và bật TCP/IP + Shared Memory trong *SQL Server Configuration Manager*.
3. **IIS (Internet Information Services)** + **ASP.NET 4.x**:
   - Mở *Turn Windows features on or off* → tích chọn:
     - `Internet Information Services` → `World Wide Web Services` → `Application Development Features` → tích **ASP.NET 4.8**, **.NET Extensibility 4.8**, **ISAPI Extensions**, **ISAPI Filters**.
     - `Web Management Tools` → **IIS Management Console**.
4. **Radmin VPN** (nếu muốn chơi cùng bạn bè từ xa): tạo 1 mạng Radmin VPN và lấy IPv4 của máy chủ (ví dụ `26.x.x.x`). Nếu chỉ chơi 1 mình trên máy, dùng `127.0.0.1`.
5. *(Tùy chọn, chỉ cần khi muốn sửa code & build lại)* **Visual Studio 2022** hoặc **Build Tools 2022** có workload *.NET desktop development* (.NET Framework 4.8 targeting pack).

---

### Bước 2: Đặt thư mục Source & Restore Database
1. Giải nén / clone source vào đường dẫn ngắn, không dấu (khuyến nghị đúng đường dẫn **`D:\gunny`** để khỏi phải sửa lại đường dẫn tuyệt đối trong `Web.config`).
2. Mở **SSMS**, kết nối vào `.\SQLEXPRESS` và **Restore** đủ 3 file backup database (`.bak`) tương ứng vào 3 DB:
   - `Db_Member`
   - `Db_Tank`
   - `Db_Tank41`
3. Cập nhật IP máy chủ mới trong bảng `Db_Tank41.dbo.Server_List`:
   ```sql
   UPDATE Db_Tank41.dbo.Server_List
   SET IP = 'IP_MAY_CHU_MOI', Port = 9200, State = 2
   WHERE ID = 4;
   ```
   *(Thay `IP_MAY_CHU_MOI` bằng IP Radmin VPN của máy mới hoặc `127.0.0.1` nếu chơi offline.)*

---

### Bước 3: Cấu hình IIS cho `Tank.Request`
1. Mở **IIS Manager (`inetmgr`)**.
2. Vào **Sites → Default Web Site** → chuột phải chọn **Add Application...**:
   - **Alias:** `request`
   - **Application pool:** `DefaultAppPool` (đảm bảo `.NET CLR Version = v4.0`, `Managed Pipeline Mode = Integrated`, **Enable 32-Bit Applications = True** nếu gặp lỗi 64-bit).
   - **Physical path:** `D:\gunny\Tank.Request`
3. Phân quyền ghi thư mục: chuột phải `D:\gunny\Tank.Request` → *Properties → Security* → cấp quyền **Modify / Full Control** cho `IIS_IUSRS` và `Users` (để các file `.ashx` ghi log và xuất XML không bị lỗi quyền).
4. Kiểm tra IIS hoạt động bằng cách mở trình duyệt vào:
   `http://127.0.0.1/request/flash/config.xml` (hiện nội dung XML là thành công).

---

### Bước 4: Đổi IP máy chủ & Chuỗi kết nối SQL
Nếu máy mới có **IP khác `26.22.47.170`**, **đường dẫn khác `D:\gunny`**, hoặc **SQL instance / mật khẩu `sa` khác `.\SQLEXPRESS` / `123123`**, hãy cập nhật các file sau:

1. **`Tank.Request\Web.config`:**
   - `conString` (`Db_Tank41`) và `crosszoneString` (`Db_Tank`)
   - `ReqPath` và `LogPath` (nếu đổi thư mục khỏi `D:\gunny`)
   - `LoginIP`, `ChargeIP`, `AdminIP`, `SentRewardIP` → đổi `26.22.47.170` thành `IP_MAY_CHU_MOI`
2. **`Tank.Request\flash\config.xml`:**
   - Thay toàn bộ `26.22.47.170` thành `IP_MAY_CHU_MOI` (ở `FLASHSITE`, `BACKUP_FLASHSITE`, `REQUEST_PATH`, `LOGIN_PATH`, `WEEKLYSITE`, `PHP`, `OFFICIAL_SITE`).
3. **`Center.Service\bin\Debug\Center.Service.exe.config`:**
   - Cập nhật `conString` và `crosszoneString` (nếu đổi SQL/password).
4. **`Fighting.Service\bin\Debug\Fighting.Service.exe.config`:**
   - Cập nhật `conString` và `crosszoneString` (nếu đổi SQL/password).
5. **`Road.Service\bin\Debug\Road.Service.exe.config`:**
   - Cập nhật `conString`, `crosszoneString`, `Db_Tank41Entities`, `Db_TankEntities` (nếu đổi SQL/password).
6. **`Tank.Request\launcher_auth.ashx`** (dòng 27):
   - Fallback connection string mặc định (nếu `Web.config` đã đúng `conString` thì file này tự đọc từ `Web.config`).
7. **`GunnyLauncher\Program.cs`** *(tùy chọn)*:
   - Sửa IP mặc định ở `txtServer.Text = "IP_MAY_CHU_MOI"` rồi build lại nếu muốn Launcher điền sẵn IP mới (không bắt buộc vì người chơi vẫn gõ trực tiếp IP mới vào ô **IP Server** trên Launcher được).

---

### Bước 5: Mở Firewall (bắt buộc nếu chơi qua LAN / Radmin VPN)
- Chuột phải vào **`OpenFirewall80_81.bat`** → chọn **Run as Administrator** để mở Inbound TCP cổng **`80`**, **`843`**, **`9200`**.

---

### Bước 6: Khởi chạy Server & Kiểm tra
1. Nháy đúp **`StartServer.bat`** (để mở đủ 4 cửa sổ: `PolicyServer843`, `Center.Service`, `Fighting.Service`, `Road.Service`).
2. Chờ khoảng **30–60 giây** cho `Road.Service` nạp xong bản đồ (`GameServer is now open for connections!`).
3. Kiểm tra server đã sẵn sàng:
   - Mở trình duyệt vào: `http://<IP_MAY_CHU>/request/serverlist.ashx?rnd=123`
   - Nếu trả về XML có `value="true" message="Success!"` và thẻ `<Item ID="4" Name="Gà Vip" IP="<IP_MAY_CHU>" ... State="2" .../>` là **thành công 100%**.
   - Kiểm tra nhanh các file log không có lỗi nặng tại:
     - `Road.Service\bin\Debug\logs\Error.log`
     - `Fighting.Service\bin\Debug\logs\Error.log`
     - `Center.Service\bin\Debug\logs\Error.log`

---

### Bước 7: Vào chơi & Gửi cho bạn bè
- **Trên máy host:** Chạy **`PlayGunny.bat`** → nhập IP Server, bấm **Đăng ký mới** hoặc **Đăng nhập & Chơi**.
- **Trên máy bạn bè:**
  1. Cài **Radmin VPN** và tham gia cùng phòng mạng với máy host.
  2. Gửi file **`GunnyLauncher_GuiBanBe.zip`**, giải nén ra 1 thư mục riêng (nhớ giữ nguyên 4 file nằm cạnh nhau: `GunnyLauncher.exe`, `c___lib.dll`, `runtime.dll`, `winfl.ocx`).
  3. Chạy **`GunnyLauncher.exe`**, nhập đúng IP Radmin VPN của máy host → đăng ký/đăng nhập là chơi được ngay.

</details>

---

## 4. Lưu ý khi sửa code & Build lại

Mở **`GunnyAE.sln`** bằng Visual Studio (hoặc dùng `MSBuild.exe` cấu hình `Debug`):

```powershell
# Build Game Server (khi sửa Game.Server / Bussiness / SqlDataProvider)
MSBuild.exe D:\gunny\Road.Service\Road.Service.csproj /p:Configuration=Debug /t:Build

# QUAN TRỌNG: Khi sửa Game.Logic (PvP, PvE, Bot AI...), PHẢI build CẢ HAI project dưới đây
# vì cả Fighting.Service.exe và Road.Service.exe đều nhúng Game.Logic.dll qua Costura.Fody:
MSBuild.exe D:\gunny\Fighting.Service\Fighting.Service.csproj /p:Configuration=Debug /t:Build
MSBuild.exe D:\gunny\Road.Service\Road.Service.csproj /p:Configuration=Debug /t:Build
```

> **Lưu ý khi chỉnh DB (Shop / Quest / Active / BXH):** Sau khi sửa bảng dữ liệu tĩnh trong `Db_Tank`, gọi lại các endpoint tạo XML trên IIS (ví dụ `http://127.0.0.1/request/CreateAllXml.ashx` hoặc `http://127.0.0.1/request/CelebList/CreateAllCeleb.ashx`) rồi khởi động lại `Road.Service`.

---

## 5. Khắc phục nhanh các lỗi thường gặp

| Triệu chứng | Nguyên nhân & Cách xử lý |
| :--- | :--- |
| **`Tải danh sách máy chủ thất bại! Fail!` ở bước `10/13`** | `Center.Service.exe` chưa chạy (hoặc bị tắt), khiến `serverlist.ashx` không gọi được WCF `127.0.0.1:2109`. Hãy chạy lại `StartServer.bat` và test `http://<IP>/request/serverlist.ashx?rnd=123`. |
| **Load xong `13/13` báo `Kết nối thất bại`** | 1) `PolicyServer843.exe` (cổng `843`) hoặc `Road.Service.exe` (cổng `9200`) chưa bật.<br>2) Chưa mở Firewall cổng `843` & `9200` (chạy lại `OpenFirewall80_81.bat` bằng Admin).<br>3) IP trong `Db_Tank41.dbo.Server_List` không khớp IP máy chủ. |
| **Mở `Road.Service` báo `Connect 127.0.0.1:9308 failed!`** | `Road.Service` bật quá sớm trước khi `Fighting.Service` kịp mở cổng `9308`. Đợi `Fighting.Service` chạy ổn định 4–5 giây rồi mới mở `Road.Service`. |
| **Đăng nhập báo lỗi SQL / `NullReferenceException` trong `Error.log`** | Kiểm tra dịch vụ `MSSQL$SQLEXPRESS` đã chạy chưa và mật khẩu `sa` trong các file `.exe.config` + `Tank.Request\Web.config` đã đúng chưa. |
| **Bạn bè không tải được game dù máy host chơi được** | Kiểm tra 2 máy đã cùng mạng **Radmin VPN** chưa, thử `ping <IP_HOST>`, và kiểm tra `Tank.Request\flash\config.xml` có bị sót `127.0.0.1` không. |
