@echo off
set "WEBSHOP_SOURCE=%~dp0"
powershell.exe -NoProfile -Command "& ([scriptblock]::Create((Get-Content -LiteralPath (Join-Path $env:WEBSHOP_SOURCE 'Start-Demo.ps1') -Raw))) -SourceRoot $env:WEBSHOP_SOURCE"
pause
