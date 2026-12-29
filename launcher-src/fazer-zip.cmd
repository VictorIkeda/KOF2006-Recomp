@echo off
rem Faz o .zip para publicar, ao lado da pasta. Deixa de fora o que a instalacao cria (codigo e dados do jogo, saves e opcoes).
setlocal
cd /d "%~dp0.."
for %%I in (.) do set "NOME=%%~nxI"
set "ZIP=%~dp0..\..\%NOME%.zip"
if exist "%ZIP%" del "%ZIP%"
"%SystemRoot%\System32\tar.exe" -a -c -f "%ZIP%" --exclude "%NOME%/build" --exclude "%NOME%/generated" --exclude "%NOME%/games" --exclude "%NOME%/launcher.ini" --exclude "%NOME%/versao-recomp.txt" --exclude "%NOME%/.git" -C .. "%NOME%"
if errorlevel 1 (echo Falhou.) else (echo Pronto: %NOME%.zip)
if not "%1"=="direto" pause
