@echo off
cd /d "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /codepage:65001 /optimize+ /win32icon:installer\kitty.ico /resource:kitty.png /resource:walk.png /resource:sip.png /resource:cooling.png /resource:tools.png /out:"CPU Kitty.exe" *.cs
if errorlevel 1 exit /b 1
