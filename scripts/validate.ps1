<#
.SYNOPSIS
  Checks mod/ offline: JSON, limits, every table change through the game's own table editor, script safety, and the
  scripts themselves inside the game's own IronPython.
#>
param([string]$GamePath)
. (Join-Path $PSScriptRoot 'common.ps1')
$game = Find-GameFolder $GamePath
Invoke-ModTool 'validate' $game

# Check every script in the project, including modules that are switched off.
$scripts = @(Get-ChildItem -Path (Join-Path $ProjectRoot 'modules\*\Missions\*.py') -ErrorAction SilentlyContinue)
if ($scripts.Count -eq 0) { Write-Host 'No scripts to check.'; return }

$allowed = 'Blindflug.MinorEvents', 'Blindflug.GameResources', 'Blindflug.Game.Characters.Morale', 'Blindflug.DayPhases', 'Blindflug.Tasks'
$bannedCalls = '\b(clr|eval|exec|compile|__import__|open|globals|getattr|setattr)\s*\('
$bannedNames = '(^|[^.\w])(clr|System|Microsoft|os|sys|io|subprocess|ctypes|socket|shutil|importlib|pickle|marshal|Contexts)\s*\.'
$bad = 0
foreach ($s in $scripts) {
    $n = 0
    foreach ($line in Get-Content -LiteralPath $s.FullName) {
        $n++
        $code = $line -replace '#.*$', ''
        if ($code -match '^\s*(?:from\s+(\S+)\s+import|import\s+(\S+))') {
            $module = if ($Matches[1]) { $Matches[1] } else { $Matches[2] }
            if ($allowed -notcontains $module) { Write-Host "PROBLEM: $($s.Name):$n imports $module"; $bad++ }
        }
        elseif ($code -cmatch $bannedCalls -or $code -cmatch $bannedNames) {
            Write-Host "PROBLEM: $($s.Name):$n uses a forbidden name: $($code.Trim())"; $bad++
        }
    }
}
if ($bad) { throw "$bad script safety problem(s)" }
Write-Host "Script safety: $($scripts.Count) scripts, only documented imports"

$missions = Join-Path $ProjectRoot 'mod\Missions'
if (Test-Path -LiteralPath $missions) {
    foreach ($f in Get-ChildItem -LiteralPath $missions -Filter *.py) {
        $source = $scripts | Where-Object { $_.Name -eq $f.Name }
        if (-not $source -or (Get-FileHash -LiteralPath $source.FullName).Hash -ne (Get-FileHash -LiteralPath $f.FullName).Hash) {
            throw "mod/Missions/$($f.Name) is out of date; run build.ps1"
        }
    }
}

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$support = Get-ChildItem -Path (Join-Path $env:ProgramFiles 'dotnet\sdk\*\Containers\tasks\net472\System.Memory.dll') -ErrorAction SilentlyContinue |
    Sort-Object FullName | Select-Object -Last 1
if (-not (Test-Path -LiteralPath $csc) -or -not $support) {
    throw 'Scripts could not be run: the .NET Framework compiler or the .NET SDK support files are missing.'
}
$out = Join-Path $ProjectRoot '.build\ScriptCheck'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$exe = Join-Path $out 'ScriptCheck.exe'
& $csc /nologo /platform:x64 "/out:$exe" (Join-Path $PSScriptRoot 'ScriptCheck\ScriptCheck.cs') | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'ScriptCheck did not compile' }
& $exe (Join-Path $game 'GroundOfAces_Data\Managed') $support.DirectoryName (Join-Path $PSScriptRoot 'ScriptCheck\harness.py') $scripts.FullName | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'script check failed' }
Write-Host 'ALL CHECKS PASSED (offline; the game itself was not run)'
