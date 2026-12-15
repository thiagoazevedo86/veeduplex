@echo off
setlocal DisableDelayedExpansion
title VeeDuplex
set "PSModulePath=%SystemRoot%\System32\WindowsPowerShell\v1.0\Modules"
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -File "%~dp0scripts\Open-VeeDuplex.ps1"
if errorlevel 1 (
  echo.
  echo Consulte o README.md na pasta do VeeDuplex. Nao desative protecoes do Windows.
  pause
  exit /b 1
)
exit /b 0
