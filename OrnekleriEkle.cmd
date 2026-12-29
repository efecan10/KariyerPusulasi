@echo off
cd /d "%~dp0"
dotnet run --project src/KariyerPusulasi.WinForms -c Release -- --ornekleri-ekle
