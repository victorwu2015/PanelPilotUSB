@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist artifacts mkdir artifacts
set "FLAGS=/nologo /warnaserror+ /codepage:65001 /optimize+ /r:System.Drawing.dll /r:System.Web.Extensions.dll"
"%CSC%" %FLAGS% /out:artifacts\PanelPilotUSB.exe src\*.cs || exit /b 1
"%CSC%" %FLAGS% /out:artifacts\ProtocolTests.exe src\D215.cs src\TestCard.cs tests\ProtocolTests.cs || exit /b 1
artifacts\ProtocolTests.exe || exit /b 1
artifacts\PanelPilotUSB.exe --help || exit /b 1
echo Built artifacts\PanelPilotUSB.exe
