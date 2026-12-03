@echo off
netsh advfirewall firewall add rule name="Gunny Game Server (Port 9200)" dir=in action=allow protocol=TCP localport=9200
netsh advfirewall firewall add rule name="Gunny Flash Policy (Port 843)" dir=in action=allow protocol=TCP localport=843
netsh advfirewall firewall add rule name="Gunny Web HTTP (Port 80)" dir=in action=allow protocol=TCP localport=80
echo Da mo Firewall cong 80, 843 & 9200!
pause
