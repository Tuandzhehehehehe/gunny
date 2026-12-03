@echo off
title Gunny Server - Cai Dat Tu Dong Tren May Moi
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo ==============================================================
    echo  Vui long chuot phai vao SetupNewPC.bat va chon:
    echo  "Run as administrator" de script cau hinh IIS + Firewall!
    echo ==============================================================
    pause
    exit /b 1
)
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0SetupNewPC.ps1"
pause
