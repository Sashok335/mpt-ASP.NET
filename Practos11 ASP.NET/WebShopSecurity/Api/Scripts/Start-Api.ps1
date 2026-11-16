$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
sqllocaldb start MSSQLLocalDB
if ($LASTEXITCODE -ne 0) { throw 'LocalDB did not start' }
foreach ($file in @('UpgradeReservations.sql', 'UpgradeSecurity.sql')) {
    sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -i (Join-Path 'Database' $file)
    if ($LASTEXITCODE -ne 0) { throw "Database upgrade failed: $file" }
}
dotnet run --launch-profile WebShopSecurity
