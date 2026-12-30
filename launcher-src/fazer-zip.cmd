@echo off
rem Faz o .zip para publicar, ao lado da pasta. Deixa de fora o que a instalacao cria (codigo e dados do jogo, saves e opcoes).
setlocal
cd /d "%~dp0.."
for %%I in (.) do set "NOME=%%~nxI"
rem A versao vem do Setup.cs. O sistema no nome e o recomplauncher.json dentro do .zip sao para o RecompLauncher.
for /f tokens^=2^ delims^=^" %%V in ('findstr /c:"const string Version" launcher-src\Setup.cs') do set "VERSAO=%%V"
set "ZIP=%~dp0..\..\KOF2006-Recomp-v%VERSAO: =-%-Windows-x64.zip"
if not exist recomplauncher.json (echo Falta o recomplauncher.json. & exit /b 1)
if exist "%ZIP%" del "%ZIP%"
"%SystemRoot%\System32\tar.exe" -a -c -f "%ZIP%" --exclude "%NOME%/build" --exclude "%NOME%/generated" --exclude "%NOME%/games" --exclude "%NOME%/launcher.ini" --exclude "%NOME%/versao-recomp.txt" --exclude "%NOME%/.git" -C .. "%NOME%"
if errorlevel 1 (echo Falhou.) else (echo Pronto: "%ZIP%")
if not "%1"=="direto" pause
