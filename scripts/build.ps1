<#
.SYNOPSIS
  Merges the modules that are on in modules.json into mod/, then validates the result.
.PARAMETER Regenerate
  First rewrite the "every building" and "every cost" command files from the installed game. Use after a game update.
#>
param([string]$GamePath, [switch]$Regenerate, [switch]$SkipValidation)
. (Join-Path $PSScriptRoot 'common.ps1')
$game = Find-GameFolder $GamePath
Write-Host "Game: $game"
if ($Regenerate) { Invoke-ModTool 'generate' $game }
Invoke-ModTool 'build' $game
if (-not $SkipValidation) { & (Join-Path $PSScriptRoot 'validate.ps1') -GamePath $game }
