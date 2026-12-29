@echo off
setlocal
pushd "%~dp0"
dotnet run --project src\KariyerPusulasi.WinForms --configuration Release -- %*
set "kariyerExit=%ERRORLEVEL%"
popd
if not "%kariyerExit%"=="0" pause
exit /b %kariyerExit%
