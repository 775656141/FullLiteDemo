$ErrorActionPreference = "Stop"

$t_root = git rev-parse --show-toplevel
$t_dir = Join-Path $t_root "Config/sparse/profiles"

if (-not (Test-Path $t_dir))
{
    Write-Host "Config/sparse/profiles not found."
    exit 1
}

Get-ChildItem $t_dir -Filter "*.json" | ForEach-Object {
    $t_profile = Get-Content $_.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    Write-Host ($t_profile.profileId + "  " + $t_profile.description)
}
