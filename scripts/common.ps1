# Shared helpers. Windows PowerShell 5.1 or newer.
$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $PSScriptRoot

function Find-GameFolder {
    param([string]$GamePath)
    if ($GamePath) {
        if (Test-Path -LiteralPath (Join-Path $GamePath 'GroundOfAces_Data')) { return (Resolve-Path -LiteralPath $GamePath).Path }
        throw "Ground of Aces was not found in $GamePath"
    }
    $roots = @()
    foreach ($key in 'HKCU:\Software\Valve\Steam', 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam') {
        $item = Get-ItemProperty -Path $key -ErrorAction SilentlyContinue
        foreach ($name in 'SteamPath', 'InstallPath') { if ($item -and $item.$name) { $roots += $item.$name } }
    }
    $libraries = @($roots)
    foreach ($root in $roots) {
        $vdf = Join-Path $root 'steamapps\libraryfolders.vdf'
        if (Test-Path -LiteralPath $vdf) {
            foreach ($m in [regex]::Matches((Get-Content -LiteralPath $vdf -Raw), '"path"\s+"([^"]+)"')) {
                $libraries += $m.Groups[1].Value.Replace('\\', '\')
            }
        }
    }
    foreach ($lib in $libraries) {
        $candidate = Join-Path $lib 'steamapps\common\Ground of Aces'
        if (Test-Path -LiteralPath (Join-Path $candidate 'GroundOfAces_Data')) { return (Resolve-Path -LiteralPath $candidate).Path }
    }
    throw 'Ground of Aces was not found. Pass its folder with -GamePath.'
}

function Get-GameUserFolder {
    # Unity's persistentDataPath is LocalLow\<company>\<product>; both names are in app.info.
    param([string]$Game)
    $info = @(Get-Content -LiteralPath (Join-Path $Game 'GroundOfAces_Data\app.info'))
    if ($info.Count -lt 2) { throw 'app.info does not contain a company and product name' }
    Join-Path (Join-Path (Join-Path $env:USERPROFILE 'AppData\LocalLow') $info[0].Trim()) $info[1].Trim()
}

function Invoke-ModTool {
    param([string]$Command, [string]$Game)
    $tool = Join-Path $PSScriptRoot 'GoaModTool\GoaModTool.csproj'
    & dotnet build $tool -c Release -v quiet --nologo | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'GoaModTool did not compile (the .NET 8 SDK or newer is required)' }
    & dotnet run --project $tool -c Release --no-build -- $Command $ProjectRoot $Game | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "GoaModTool $Command failed" }
}
