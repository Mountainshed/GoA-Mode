<#
.SYNOPSIS
  Copies the mod into the game's local Mods folder. Afterwards click Refresh in Main Menu -> Mods.
.PARAMETER Split
  Deploy the separate mods from mods/ instead of the all-in-one mod/. Modules that are off in modules.json are skipped,
  because the game switches every new mod on.
.PARAMETER IncludeOptional
  With -Split, also deploy the modules that are off in modules.json (Easy Rank-Up is permanent in a save).
.PARAMETER Remove
  Remove the deployed copy instead. With -Split, removes the separate mods.
.PARAMETER BackupSaves
  First copy the Saves folder to a dated backup folder next to it.
.PARAMETER WhatIf
  Show what would happen without changing anything.
#>
[CmdletBinding(SupportsShouldProcess = $true)]
param([string]$GamePath, [switch]$Split, [switch]$IncludeOptional, [switch]$Remove, [switch]$BackupSaves)
. (Join-Path $PSScriptRoot 'common.ps1')

function Read-ModConfig([string]$Folder) {
    $file = Join-Path $Folder 'config.json'
    if (-not (Test-Path -LiteralPath $file)) { return $null }
    Get-Content -LiteralPath $file -Raw | ConvertFrom-Json
}

if ($Split) {
    $sources = @(Get-ChildItem -LiteralPath (Join-Path $ProjectRoot 'mods') -Directory -ErrorAction SilentlyContinue | ForEach-Object FullName)
    if (-not $IncludeOptional -and -not $Remove) {
        $prefix = (Get-Content -LiteralPath (Join-Path $ProjectRoot 'assets\split.json') -Raw | ConvertFrom-Json).idPrefix
        $switches = (Get-Content -LiteralPath (Join-Path $ProjectRoot 'modules.json') -Raw | ConvertFrom-Json).modules
        $sources = @($sources | Where-Object { $switches.((Split-Path -Leaf $_).Substring($prefix.Length)) })
    }
}
else { $sources = @(Join-Path $ProjectRoot 'mod') }
if ($sources.Count -eq 0) { throw 'mods/ has not been built. Run build-split.ps1 first.' }
foreach ($s in $sources) {
    $cfg = Read-ModConfig $s
    if (-not $cfg) { throw "$s has not been built. Run build.ps1 or build-split.ps1 first." }
    if ($cfg.Id -notmatch '^[a-z0-9][a-z0-9_.-]{2,63}$') { throw "Invalid mod id '$($cfg.Id)'" }
}

$user = Get-GameUserFolder (Find-GameFolder $GamePath)
if (-not (Test-Path -LiteralPath $user)) { throw "$user does not exist. Start the game once, then try again." }
$mods = Join-Path $user 'Mods'
Write-Host "Mods folder: $mods"

# Check every target before touching any of them. Only a real folder that already holds the same mod may be replaced.
foreach ($s in $sources) {
    $cfg = Read-ModConfig $s
    $target = Join-Path $mods $cfg.Id
    if (Test-Path -LiteralPath $target) {
        if ((Get-Item -LiteralPath $target -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "$target is a link; remove it by hand. Nothing was changed." }
        $there = Read-ModConfig $target
        if (-not $there -or $there.Id -ne $cfg.Id) { throw "$target exists but is not this mod. Nothing was changed." }
    }
}

if ($BackupSaves) {
    $saves = Join-Path $user 'Saves'
    $backup = Join-Path $user ('Saves-backup-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
    if ((Test-Path -LiteralPath $saves) -and $PSCmdlet.ShouldProcess($saves, "Copy to $backup")) {
        Copy-Item -LiteralPath $saves -Destination $backup -Recurse
        Write-Host "Saves backed up to $backup"
    }
}

$done = 0
foreach ($s in $sources) {
    $cfg = Read-ModConfig $s
    $target = Join-Path $mods $cfg.Id
    if (Test-Path -LiteralPath $target) {
        if ($PSCmdlet.ShouldProcess($target, 'Remove the previously deployed copy')) {
            Remove-Item -LiteralPath $target -Recurse -Force -Confirm:$false
            if ($Remove) { $done++ }
        }
    }
    if (-not $Remove -and $PSCmdlet.ShouldProcess($target, "Copy $s")) {
        New-Item -ItemType Directory -Force -Path $mods | Out-Null
        Copy-Item -LiteralPath $s -Destination $target -Recurse
        Write-Host "Deployed $($cfg.Name) $($cfg.Version)"
        $done++
    }
}
if ($Remove) { Write-Host "Removed $done mod(s). Click Refresh in Main Menu -> Mods." }
elseif ($done) { Write-Host "Deployed $done mod(s). Next: Main Menu -> Mods -> Refresh, choose which are on, then load a save." }

$wholeId = (Read-ModConfig (Join-Path $ProjectRoot 'mod')).Id
if ($Split -and -not $Remove -and (Test-Path -LiteralPath (Join-Path $mods $wholeId))) {
    Write-Host "NOTE: the all-in-one mod is deployed too. Switch it off in the Mods window, or the separate switches will have no effect."
}
