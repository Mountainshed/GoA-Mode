<#
.SYNOPSIS
  Writes every module as its own small mod into mods/, and checks them alone, stacked, and against the all-in-one mod.
.PARAMETER Previews
  Redraw the preview images first. Needed only after a title in assets/split.json changes.
#>
param([string]$GamePath, [switch]$Previews)
. (Join-Path $PSScriptRoot 'common.ps1')
$game = Find-GameFolder $GamePath
$meta = Get-Content -LiteralPath (Join-Path $ProjectRoot 'assets\split.json') -Raw | ConvertFrom-Json
$art = Join-Path $ProjectRoot 'assets\split'
New-Item -ItemType Directory -Force -Path $art | Out-Null
foreach ($m in $meta.modules.PSObject.Properties) {
    $png = Join-Path $art ($m.Name + '.png')
    if ($Previews -or -not (Test-Path -LiteralPath $png)) {
        & (Join-Path $PSScriptRoot 'New-PreviewImage.ps1') -OutFile $png -Width 1024 -Height 1024 -Footer $m.Value.caption -BoldFooter | Out-Null
    }
}
# The stack is compared with mod/, so build that first (this also validates every script).
& (Join-Path $PSScriptRoot 'build.ps1') -GamePath $game
Invoke-ModTool 'split' $game
