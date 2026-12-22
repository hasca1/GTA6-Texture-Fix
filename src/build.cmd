@echo off
setlocal
cd /d "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /win32manifest:application.manifest /win32icon:TextureFix.ico /out:TextureFix.exe TextureFix.cs
exit /b %errorlevel%
