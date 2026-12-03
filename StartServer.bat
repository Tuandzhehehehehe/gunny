@echo off
title Gunny Server Launcher
echo ============================================
echo   KHOI DONG SERVER GUNNY (26.22.47.170:9200)
echo ============================================
echo.
echo [0/3] Dang mo Flash Policy Server (Port 843)...
start /min "PolicyServer843" "%~dp0PolicyServer843.exe"
echo [1/3] Dang mo Center.Service...
start /min "Center.Service" /D "%~dp0Center.Service\bin\Debug" "%~dp0Center.Service\bin\Debug\Center.Service.exe"
timeout /t 4 /nobreak >nul

echo [2/3] Dang mo Fighting.Service...
start /min "Fighting.Service" /D "%~dp0Fighting.Service\bin\Debug" "%~dp0Fighting.Service\bin\Debug\Fighting.Service.exe"
timeout /t 4 /nobreak >nul

echo [3/3] Dang mo Road.Service...
start /min "Road.Service" /D "%~dp0Road.Service\bin\Debug" "%~dp0Road.Service\bin\Debug\Road.Service.exe"

echo.
echo Da gui lenh mo Policy843 + ca 3 service!
echo Doi ~1 phut cho Road.Service nap xong map roi mo PlayGunny.bat de choi.
pause
