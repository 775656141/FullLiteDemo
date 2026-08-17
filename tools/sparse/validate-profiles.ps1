$ErrorActionPreference = "Stop"

$t_root = git rev-parse --show-toplevel
Set-Location $t_root

$t_artPaths = @(
    "FullProject/Assets/Art",
    "FullProject/Assets/Prefabs",
    "FullProject/Assets/Textures"
)

$t_profilesDir = "Config/sparse/profiles"
$t_failed = $false

Get-ChildItem $t_profilesDir -Filter "*.json" | ForEach-Object {
    $t_profile = Get-Content $_.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    Write-Host ("Checking " + $t_profile.profileId + "...")

    if ($t_profile.profileId -eq "art-v1")
    {
        foreach ($t_art in $t_artPaths)
        {
            $t_hit = $false
            foreach ($t_path in $t_profile.paths)
            {
                $t_norm = ($t_path -replace '\\', '/').TrimEnd('/')
                if ($t_norm -eq $t_art -or $t_art.StartsWith($t_norm + "/"))
                {
                    $t_hit = $true
                    break
                }
            }

            if (-not $t_hit)
            {
                Write-Host ("  [FAIL] art-v1 missing: " + $t_art) -ForegroundColor Red
                $t_failed = $true
            }
        }
    }

    if ($t_profile.profileId -eq "dev-no-art-v1")
    {
        foreach ($t_art in $t_artPaths)
        {
            foreach ($t_path in $t_profile.paths)
            {
                $t_norm = ($t_path -replace '\\', '/').TrimEnd('/')
                if ($t_norm -eq $t_art -or $t_art.StartsWith($t_norm + "/") -or $t_norm.StartsWith($t_art + "/"))
                {
                    Write-Host ("  [FAIL] dev-no-art-v1 includes art path: " + $t_art) -ForegroundColor Red
                    $t_failed = $true
                }
            }
        }
    }

    foreach ($t_path in $t_profile.paths)
    {
        $t_norm = ($t_path -replace '\\', '/').TrimEnd('/')
        if ($t_norm -eq ".gitignore")
        {
            continue
        }

        $t_exists = Test-Path $t_norm
        cmd /c "git ls-files --error-unmatch `"$t_norm`" 2>nul" | Out-Null
        $t_inGit = $LASTEXITCODE -eq 0

        if (-not $t_exists -and -not $t_inGit)
        {
            Write-Host ("  [WARN] path missing or not tracked: " + $t_norm) -ForegroundColor Yellow
        }
    }
}

if ($t_failed)
{
    exit 1
}

Write-Host "Profile validation passed."
