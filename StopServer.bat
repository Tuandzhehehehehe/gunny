@echo off
echo Dang tat tat ca service Gunny...
taskkill /IM Road.Service.exe /F 2>nul
taskkill /IM Fighting.Service.exe /F 2>nul
taskkill /IM Center.Service.exe /F 2>nul
echo Da tat xong!
pause
