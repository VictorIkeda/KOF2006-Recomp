@echo off
rem Recompila o KOF2006-Recomp.exe com o compilador que ja vem no Windows (.NET Framework 4).
cd /d "%~dp0"
set "OUT=..\KOF2006-Recomp.exe"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /win32icon:launcher.ico /resource:fundo.png,fundo.png /r:System.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll "/out:%OUT%" Launcher.cs Visual.cs Prompts.cs Keys.cs Setup.cs Disco.cs Traducao.cs Remover.cs Hosted.cs
if errorlevel 1 (echo Falhou.) else (echo Pronto: KOF2006-Recomp.exe)
if not "%1"=="direto" pause
