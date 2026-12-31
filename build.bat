@echo off
cd /d "%~dp0"
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set COMMON=/nologo /codepage:65001 /platform:x64 /optimize+ /target:winexe /win32manifest:app.manifest /r:System.Windows.Forms.dll /r:System.Drawing.dll

"%CSC%" %COMMON% /win32icon:powercleaner.ico /out:PowerCleaner.exe PowerCleaner.cs AssemblyInfo.cs
if %errorlevel% neq 0 goto fail

"%CSC%" %COMMON% /define:UNINSTALL /win32icon:Delete.ico /out:Uninstall.exe Uninstall.cs AssemblyInfo.cs
if %errorlevel% neq 0 goto fail

"%CSC%" %COMMON% /define:SETUP /win32icon:powercleaner.ico /resource:PowerCleaner.exe,PowerCleaner.exe /resource:powercleaner.ico,powercleaner.ico /resource:Uninstall.exe,Uninstall.exe /out:PowerCleanerSetup.exe Setup.cs AssemblyInfo.cs
if %errorlevel% neq 0 goto fail

echo BUILD OK
pause
exit /b 0

:fail
echo BUILD FAILED
pause
exit /b 1
