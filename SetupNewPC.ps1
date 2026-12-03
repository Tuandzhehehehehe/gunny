$ErrorActionPreference = "Stop"

$RootDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host "   GUNNY PRIVATE SERVER - CAI DAT TU DONG TREN MAY MOI" -ForegroundColor Cyan
Write-Host "   Thu muc source: $RootDir" -ForegroundColor Gray
Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host ""

# Auto-detect Radmin VPN IP if present, else 127.0.0.1
$defaultIp = "127.0.0.1"
try {
    $radminIp = Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue |
        Where-Object { $_.InterfaceAlias -like "*Radmin*" -and $_.IPAddress -like "26.*" } |
        Select-Object -First 1 -ExpandProperty IPAddress
    if ($radminIp) { $defaultIp = $radminIp }
} catch {}

$ServerIp = Read-Host "1. Nhap IP may chu (Enter de dung mac dinh: $defaultIp)"
if ([string]::IsNullOrWhiteSpace($ServerIp)) { $ServerIp = $defaultIp }
$ServerIp = $ServerIp.Trim()

$SqlInstance = Read-Host "2. Nhap SQL Server Instance (Enter de dung mac dinh: .\SQLEXPRESS)"
if ([string]::IsNullOrWhiteSpace($SqlInstance)) { $SqlInstance = ".\SQLEXPRESS" }
$SqlInstance = $SqlInstance.Trim()

$SqlUser = Read-Host "3. Nhap tai khoan SQL (Enter de dung mac dinh: sa)"
if ([string]::IsNullOrWhiteSpace($SqlUser)) { $SqlUser = "sa" }
$SqlUser = $SqlUser.Trim()

$SqlPass = Read-Host "4. Nhap mat khau SQL cho '$SqlUser' (Enter de dung mac dinh: 123123)"
if ([string]::IsNullOrWhiteSpace($SqlPass)) { $SqlPass = "123123" }

Write-Host ""
Write-Host ">>> Thong tin cai dat:" -ForegroundColor Yellow
Write-Host "    - Thu muc      : $RootDir"
Write-Host "    - IP may chu   : $ServerIp"
Write-Host "    - SQL Server   : $SqlInstance (User: $SqlUser)"
Write-Host ""

# ------------------------------------------------------------------
# STEP 1: Test SQL connection & Restore 3 databases
# ------------------------------------------------------------------
Write-Host "[1/4] Dang kiem tra ket noi SQL Server va Restore 3 Database..." -ForegroundColor Green

$masterConnStr = "Data Source=$SqlInstance;Initial Catalog=master;Persist Security Info=True;User ID=$SqlUser;Password=$SqlPass;TrustServerCertificate=True"
try {
    $conn = New-Object System.Data.SqlClient.SqlConnection($masterConnStr)
    $conn.Open()
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(512)), CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS nvarchar(512))"
    $reader = $cmd.ExecuteReader()
    $reader.Read() | Out-Null
    $dataPath = $reader.GetString(0).TrimEnd('\')
    $logPath  = $reader.GetString(1).TrimEnd('\')
    $reader.Close()
    Write-Host "    Ket noi SQL OK! Thu muc DATA: $dataPath" -ForegroundColor Gray
} catch {
    Write-Host "[LOI] Khong ket noi duoc SQL Server ($SqlInstance / $SqlUser)!" -ForegroundColor Red
    Write-Host "      Chi tiet: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "      Hay dam bao da cai SQL Server, bat Mixed Mode + tai khoan '$SqlUser' va thu lai." -ForegroundColor Yellow
    exit 1
}

$tmpRestore = "C:\Users\Public\gunny_db_restore"
if (Test-Path $tmpRestore) { Remove-Item $tmpRestore -Recurse -Force }
New-Item -ItemType Directory -Path $tmpRestore -Force | Out-Null

$dbs = @(
    @{ Name = "Db_Member"; Data = "Db_Member"; Log = "Db_Member_log" },
    @{ Name = "Db_Tank";   Data = "Db_Tank";   Log = "Db_Tank_log"   },
    @{ Name = "Db_Tank41"; Data = "Db_Tank41"; Log = "Db_Tank41_log" }
)

foreach ($db in $dbs) {
    $zipFile = Join-Path $RootDir "Database\$($db.Name).zip"
    if (-not (Test-Path $zipFile)) {
        Write-Host "[LOI] Khong tim thay file backup: $zipFile" -ForegroundColor Red
        $conn.Close()
        exit 1
    }
    Write-Host "    Dang giai nen & restore $($db.Name)..." -ForegroundColor Gray
    Expand-Archive -Path $zipFile -DestinationPath $tmpRestore -Force
    $bakFile = Join-Path $tmpRestore "$($db.Name).bak"

    $restoreSql = @"
IF DB_ID(N'$($db.Name)') IS NOT NULL
BEGIN
    ALTER DATABASE [$($db.Name)] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
END
RESTORE DATABASE [$($db.Name)]
FROM DISK = N'$bakFile'
WITH REPLACE,
     MOVE N'$($db.Data)' TO N'$dataPath\$($db.Name).mdf',
     MOVE N'$($db.Log)'  TO N'$logPath\$($db.Name)_log.ldf';
ALTER DATABASE [$($db.Name)] SET MULTI_USER;
"@
    $rcmd = $conn.CreateCommand()
    $rcmd.CommandTimeout = 300
    $rcmd.CommandText = $restoreSql
    $rcmd.ExecuteNonQuery() | Out-Null
    Write-Host "    -> Restore $($db.Name) thanh cong!" -ForegroundColor Green
}

# Update Server_List IP
$updCmd = $conn.CreateCommand()
$updCmd.CommandText = "UPDATE [Db_Tank41].[dbo].[Server_List] SET IP = @ip, Port = 9200, State = 2 WHERE ID = 4;"
$updCmd.Parameters.AddWithValue("@ip", $ServerIp) | Out-Null
$updCmd.ExecuteNonQuery() | Out-Null
$conn.Close()
Remove-Item $tmpRestore -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "    -> Da cap nhat IP=$ServerIp trong Db_Tank41.dbo.Server_List." -ForegroundColor Green

# ------------------------------------------------------------------
# STEP 2: Update all configuration files
# ------------------------------------------------------------------
Write-Host ""
Write-Host "[2/4] Dang cap nhat IP, duong dan va chuoi ket noi SQL trong cac file config..." -ForegroundColor Green

$connTank41 = "Data Source=$SqlInstance;Initial Catalog=Db_Tank41;Persist Security Info=True;User ID=$SqlUser;Password=$SqlPass"
$connTank   = "Data Source=$SqlInstance;Initial Catalog=Db_Tank;Persist Security Info=True;User ID=$SqlUser;Password=$SqlPass"
$connMember = "Data Source=$SqlInstance;Initial Catalog=Db_Member;Persist Security Info=True;User ID=$SqlUser;Password=$SqlPass"

function Escape-RegexReplacement {
    param([string]$s)
    return $s.Replace('$', '$$')
}

$eTank41 = Escape-RegexReplacement $connTank41
$eTank   = Escape-RegexReplacement $connTank
$eMember = Escape-RegexReplacement $connMember
$eSqlInst = Escape-RegexReplacement $SqlInstance
$eSqlUser = Escape-RegexReplacement $SqlUser
$eSqlPass = Escape-RegexReplacement $SqlPass

function Update-AppConfig {
    param([string]$Path)
    if (-not (Test-Path $Path)) { return }
    $c = Get-Content -Path $Path -Raw -Encoding UTF8
    $c = [regex]::Replace($c, '(<add\s+key="conString"\s+value=")[^"]*(")', "`${1}$eTank41`$2")
    $c = [regex]::Replace($c, '(<add\s+key="crosszoneString"\s+value=")[^"]*(")', "`${1}$eTank`$2")
    $c = [regex]::Replace($c, '(data source=)[^;]+(;initial catalog=Db_Tank41;persist security info=True;user id=)[^;]+(;password=)[^;&]+', "`${1}$eSqlInst`${2}$eSqlUser`${3}$eSqlPass", 'IgnoreCase')
    $c = [regex]::Replace($c, '(data source=)[^;]+(;initial catalog=Db_Tank;persist security info=True;user id=)[^;]+(;password=)[^;&]+', "`${1}$eSqlInst`${2}$eSqlUser`${3}$eSqlPass", 'IgnoreCase')
    Set-Content -Path $Path -Value $c -Encoding UTF8
    Write-Host "    -> Da cap nhat: $Path" -ForegroundColor Gray
}

Update-AppConfig (Join-Path $RootDir "Center.Service\bin\Debug\Center.Service.exe.config")
Update-AppConfig (Join-Path $RootDir "Fighting.Service\bin\Debug\Fighting.Service.exe.config")
Update-AppConfig (Join-Path $RootDir "Road.Service\bin\Debug\Road.Service.exe.config")

# Tank.Request\Web.config
$webConfig = Join-Path $RootDir "Tank.Request\Web.config"
if (Test-Path $webConfig) {
    $c = Get-Content -Path $webConfig -Raw -Encoding UTF8
    $reqPath = (Join-Path $RootDir "Tank.Request") + "\"
    $logDir  = Join-Path $RootDir "Tank.Request\logs"
    $c = [regex]::Replace($c, '(<add\s+key="conString"\s+value=")[^"]*(")', "`${1}$eTank41`$2")
    $c = [regex]::Replace($c, '(<add\s+key="crosszoneString"\s+value=")[^"]*(")', "`${1}$eTank`$2")
    $c = [regex]::Replace($c, '(<add\s+key="ReqPath"\s+value=")[^"]*(")', "`${1}$reqPath`$2")
    $c = [regex]::Replace($c, '(<add\s+key="LogPath"\s+value=")[^"]*(")', "`${1}$logDir`$2")
    foreach ($ipKey in @("LoginIP", "ChargeIP", "AdminIP", "SentRewardIP")) {
        $c = [regex]::Replace($c, "(<add\s+key=`"$ipKey`"\s+value=`")[^`"]*(`")", "`${1}127.0.0.1|$ServerIp`$2")
    }
    Set-Content -Path $webConfig -Value $c -Encoding UTF8
    Write-Host "    -> Da cap nhat: $webConfig" -ForegroundColor Gray
}

# Tank.Request\flash\config.xml
$flashCfg = Join-Path $RootDir "Tank.Request\flash\config.xml"
if (Test-Path $flashCfg) {
    $c = Get-Content -Path $flashCfg -Raw -Encoding UTF8
    $c = [regex]::Replace($c, 'http://[^/"]+/request/', "http://$ServerIp/request/")
    Set-Content -Path $flashCfg -Value $c -Encoding UTF8
    Write-Host "    -> Da cap nhat: $flashCfg" -ForegroundColor Gray
}

# Tank.Request\launcher_auth.ashx fallback conn
$authFile = Join-Path $RootDir "Tank.Request\launcher_auth.ashx"
if (Test-Path $authFile) {
    $c = Get-Content -Path $authFile -Raw -Encoding UTF8
    $c = [regex]::Replace($c, 'return @"Data Source=[^"]+";', "return @`"$eMember`";")
    Set-Content -Path $authFile -Value $c -Encoding UTF8
    Write-Host "    -> Da cap nhat: $authFile" -ForegroundColor Gray
}

# ------------------------------------------------------------------
# STEP 3: Configure IIS (/request) & folder permissions
# ------------------------------------------------------------------
Write-Host ""
Write-Host "[3/4] Dang cau hinh IIS (/request) va phan quyen thu muc..." -ForegroundColor Green

$appcmd = "$env:windir\system32\inetsrv\appcmd.exe"
$tankReqDir = Join-Path $RootDir "Tank.Request"
if (Test-Path $appcmd) {
    $existing = & $appcmd list app "Default Web Site/request" 2>$null
    if ($existing) {
        & $appcmd set vdir "Default Web Site/request/" "-physicalPath:$tankReqDir" | Out-Null
        Write-Host "    -> Da cap nhat IIS App 'Default Web Site/request' -> $tankReqDir" -ForegroundColor Gray
    } else {
        & $appcmd add app /site.name:"Default Web Site" /path:/request /physicalPath:"$tankReqDir" | Out-Null
        Write-Host "    -> Da tao moi IIS App 'Default Web Site/request' -> $tankReqDir" -ForegroundColor Gray
    }
    & $appcmd set app "Default Web Site/request" /applicationPool:DefaultAppPool | Out-Null
    & $appcmd set apppool DefaultAppPool /managedRuntimeVersion:v4.0 | Out-Null
    & icacls "$tankReqDir" /grant "IIS_IUSRS:(OI)(CI)M" /grant "Users:(OI)(CI)M" /T /Q | Out-Null
    Write-Host "    -> Da phan quyen Modify cho IIS_IUSRS & Users tren Tank.Request." -ForegroundColor Green
} else {
    Write-Host "    [CANH BAO] Chua tim thay IIS ($appcmd)!" -ForegroundColor Yellow
    Write-Host "    Hay bat IIS + ASP.NET 4.8 trong 'Turn Windows features on or off' roi chay lai SetupNewPC.bat." -ForegroundColor Yellow
}

# ------------------------------------------------------------------
# STEP 4: Open Windows Firewall ports 80, 843, 9200
# ------------------------------------------------------------------
Write-Host ""
Write-Host "[4/4] Dang mo Windows Firewall cho cong 80, 843, 9200..." -ForegroundColor Green
netsh advfirewall firewall delete rule name="Gunny Web HTTP (Port 80)" >$null 2>&1
netsh advfirewall firewall delete rule name="Gunny Flash Policy (Port 843)" >$null 2>&1
netsh advfirewall firewall delete rule name="Gunny Game Server (Port 9200)" >$null 2>&1
netsh advfirewall firewall add rule name="Gunny Web HTTP (Port 80)" dir=in action=allow protocol=TCP localport=80 | Out-Null
netsh advfirewall firewall add rule name="Gunny Flash Policy (Port 843)" dir=in action=allow protocol=TCP localport=843 | Out-Null
netsh advfirewall firewall add rule name="Gunny Game Server (Port 9200)" dir=in action=allow protocol=TCP localport=9200 | Out-Null
Write-Host "    -> Da mo xong Firewall cong 80, 843 va 9200!" -ForegroundColor Green

Write-Host ""
Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host "  CAI DAT HOAN TAT 100%!" -ForegroundColor Green
Write-Host "  Buoc tiep theo:" -ForegroundColor White
Write-Host "    1. Chay StartServer.bat (doi ~30-60s cho Road.Service mo cong 9200)" -ForegroundColor White
Write-Host "    2. Kiem tra: http://$ServerIp/request/serverlist.ashx?rnd=123" -ForegroundColor White
Write-Host "    3. Chay PlayGunny.bat va nhap IP '$ServerIp' de vao game!" -ForegroundColor White
Write-Host "  Tai khoan co san: tuandz / 123456 | duyquapro123vn (Top 1) / 123456" -ForegroundColor Gray
Write-Host "==============================================================" -ForegroundColor Cyan
