param([string]$SourceRoot = $PSScriptRoot, [switch]$NoOpen)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$source = $SourceRoot
$root = Join-Path $env:LOCALAPPDATA 'WebShopSecurity'
$nodeCommand = Get-Command node.exe -ErrorAction SilentlyContinue
$nodeFolder = if ($nodeCommand) { Split-Path $nodeCommand.Source -Parent } else { 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Microsoft\VisualStudio\NodeJs' }
$node = Join-Path $nodeFolder 'node.exe'
if (!(Test-Path $node)) { throw 'Install Node.js LTS or the Visual Studio web workload.' }
$env:PATH = "$nodeFolder;$env:PATH"
if ($source.TrimEnd('\') -ne $root.TrimEnd('\')) {
    foreach ($name in @('Api', 'Client')) {
        robocopy (Join-Path $source $name) (Join-Path $root $name) /E /XD bin obj .vs node_modules /NJH /NJS /NFL /NDL /NP | Out-Null
        if ($LASTEXITCODE -ge 8) { throw "Cannot copy $name to local Windows storage." }
    }
    foreach ($file in @('Start-Demo.ps1', 'Start-Demo.cmd', 'README.md', '.gitignore')) {
        Copy-Item -LiteralPath (Join-Path $source $file) -Destination (Join-Path $root $file) -Force
    }
}
Set-Location (Join-Path $root 'Api')
sqllocaldb start MSSQLLocalDB
if ($LASTEXITCODE -ne 0) { throw 'LocalDB did not start.' }
foreach ($file in @('UpgradeReservations.sql', 'UpgradeSecurity.sql')) {
    sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -i (Join-Path 'Database' $file)
    if ($LASTEXITCODE -ne 0) { throw "Database update failed: $file" }
}
if (Test-Path 'obj\project.assets.json') { dotnet build WebShopApi.sln --no-restore --nologo }
else { dotnet build WebShopApi.sln --nologo }
if ($LASTEXITCODE -ne 0) { throw 'API build failed.' }
Set-Location (Join-Path $root 'Client')
if (!(Test-Path 'dist\index.html')) {
    & (Join-Path $nodeFolder 'npm.cmd') ci --no-audit --no-fund
    if ($LASTEXITCODE -ne 0) { throw 'Client dependency installation failed.' }
    & (Join-Path $nodeFolder 'npm.cmd') run build
    if ($LASTEXITCODE -ne 0) { throw 'Client build failed.' }
}
$apiRoot = Join-Path $root 'Api'
$clientRoot = Join-Path $root 'Client'
foreach ($port in @(5386,5173,5174)) {
    if (Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue) { throw "Port $port is already in use. Close the previous demo or choose other ports in the configuration." }
}
Start-Process dotnet -ArgumentList 'run --no-build --launch-profile WebShopSecurity' -WorkingDirectory $apiRoot -RedirectStandardOutput (Join-Path $root 'api.log') -RedirectStandardError (Join-Path $root 'api.err.log') -WindowStyle Hidden
Start-Process $node -ArgumentList 'server.mjs --port 5173' -WorkingDirectory $clientRoot -RedirectStandardOutput (Join-Path $root 'client.log') -RedirectStandardError (Join-Path $root 'client.err.log') -WindowStyle Hidden
Start-Process $node -ArgumentList 'server.mjs --port 5174' -WorkingDirectory $clientRoot -RedirectStandardOutput (Join-Path $root 'client-denied.log') -RedirectStandardError (Join-Path $root 'client-denied.err.log') -WindowStyle Hidden
$ready = $false
for ($i=0; $i -lt 30; $i++) {
    try { Invoke-WebRequest 'http://localhost:5386/api/products' -UseBasicParsing -TimeoutSec 2 | Out-Null; $ready=$true; break } catch { Start-Sleep -Seconds 1 }
}
if (!$ready) { throw "API did not start. See $root\api.log and api.err.log" }
Write-Host "API: http://localhost:5386/swagger"
Write-Host "React: http://localhost:5173"
Write-Host "Denied CORS origin: http://localhost:5174"
Write-Host "Development accounts: $root\development-accounts.json"
if (!$NoOpen) {
    Start-Process 'http://localhost:5173'
    Start-Process notepad.exe (Join-Path $root 'development-accounts.json')
}
