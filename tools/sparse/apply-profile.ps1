param(
    [Parameter(Mandatory = $true)]
    [string]$Profile,

    [switch]$DryRun
)

$ErrorActionPreference = "Stop"

function Get-RepoRoot
{
    $t_root = git rev-parse --show-toplevel 2>$null
    if (-not $t_root)
    {
        throw "Run this script inside a Git repository."
    }

    return ($t_root -replace '\\', '/')
}

function Get-ProfilePath([string]$RepoRoot, [string]$ProfileId)
{
    $t_path = Join-Path $RepoRoot ("Config/sparse/profiles/" + $ProfileId + ".json")
    if (-not (Test-Path $t_path))
    {
        throw ("Profile not found: Config/sparse/profiles/" + $ProfileId + ".json")
    }

    return $t_path
}

function Read-Profile([string]$Path)
{
    $t_json = Get-Content -Path $Path -Raw -Encoding UTF8
    return $t_json | ConvertFrom-Json
}

function Invoke-Git([string[]]$Args)
{
    Write-Host ("git " + ($Args -join " "))
    if ($DryRun)
    {
        return
    }

    & git @Args
    if ($LASTEXITCODE -ne 0)
    {
        throw ("git failed: git " + ($Args -join " "))
    }
}

$t_repoRoot = Get-RepoRoot
Set-Location $t_repoRoot

$t_profilePath = Get-ProfilePath $t_repoRoot $Profile
$t_profile = Read-Profile $t_profilePath

Write-Host "=== FullLite Sparse v1 ==="
Write-Host ("Profile : " + $t_profile.profileId)
Write-Host ("Desc    : " + $t_profile.description)
Write-Host ("Mode    : " + $t_profile.sparseMode)
Write-Host ("Repo    : " + $t_repoRoot)
Write-Host ""

if ($t_profile.sparseMode -eq "disable")
{
    Invoke-Git @("sparse-checkout", "disable")
    Write-Host ""
    Write-Host "Sparse checkout disabled. Working tree is full checkout."
    exit 0
}

if ($t_profile.sparseMode -ne "cone")
{
    throw "v1 supports sparseMode: cone | disable only."
}

$t_paths = @($t_profile.paths | ForEach-Object { ($_ -replace '\\', '/').TrimEnd('/') })
if ($t_paths.Count -eq 0)
{
    throw "Profile paths is empty."
}

Write-Host "Paths to checkout:"
foreach ($t_path in $t_paths)
{
    Write-Host ("  - " + $t_path)
}

Write-Host ""
Invoke-Git @("sparse-checkout", "init", "--cone")
$t_args = @("sparse-checkout", "set") + $t_paths
Invoke-Git $t_args

if (-not $DryRun)
{
    Write-Host ""
    Write-Host "Current sparse rules:"
    & git sparse-checkout list
    Write-Host ""
    Write-Host "Done. Run git pull to sync."
    Write-Host "Restore full checkout: .\tools\sparse\apply-profile.ps1 -Profile full-v1"
}
