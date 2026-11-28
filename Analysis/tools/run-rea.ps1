param(
    [string]$GameRoot = (Join-Path $PSScriptRoot '..\..\CardWars\game'),
    [string]$ReaVersion = '6.10.1',
    [string]$EvidenceDirectory = (Join-Path $PSScriptRoot '..\evidence\rea'),
    [string[]]$TypeNames = @('GameState', 'Deck', 'Lane', 'CardForm', 'BattleManagerScript', 'PlayerInfoScript', 'PlayerDeckManager')
)
$ErrorActionPreference = 'Stop'
$assembly = [IO.Path]::GetFullPath((Join-Path $GameRoot 'CardWars_Data\Managed\Assembly-CSharp.dll'))
if (-not (Test-Path -LiteralPath $assembly)) { throw "Assembly not found: $assembly" }
$output = [IO.Path]::GetFullPath($EvidenceDirectory)
New-Item -ItemType Directory -Force -Path $output | Out-Null
$nodeVersion = & node -p 'process.versions.node'
if ($LASTEXITCODE -ne 0) { throw 'Node.js is required.' }
# Official package.json for 6.10.1 requires ^22.23.4 || ^24.22.1 || >=26.12.1.
$v = [version]$nodeVersion
if ($ReaVersion -eq '6.10.1' -and -not (($v.Major -eq 22 -and $v -ge [version]'22.23.4') -or ($v.Major -eq 24 -and $v -ge [version]'24.22.1') -or $v -ge [version]'26.12.1')) {
    throw "Node $nodeVersion is unsupported by REA 6.10.1. Update to a supported release. No game files were changed."
}
$env:npm_config_cache = Join-Path $PSScriptRoot '..\.npm-cache'
$npxCommand = (Get-Command npx.cmd -CommandType Application -ErrorAction Stop | Select-Object -First 1).Source
$runnerPrefix = @('--yes', "rea-agents@$ReaVersion")
# Reuse the installed official package without another registry lookup.
$cacheRoot = Join-Path $env:npm_config_cache '_npx'
if (Test-Path -LiteralPath $cacheRoot) {
    foreach ($cacheEntry in (Get-ChildItem -LiteralPath $cacheRoot -Directory)) {
        $packageRoot = Join-Path $cacheEntry.FullName 'node_modules\rea-agents'
        $manifestPath = Join-Path $packageRoot 'package.json'
        $entryPoint = Join-Path $packageRoot 'scripts\rea.mjs'
        if ((Test-Path -LiteralPath $manifestPath) -and (Test-Path -LiteralPath $entryPoint)) {
            $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
            if ($manifest.name -eq 'rea-agents' -and $manifest.version -eq $ReaVersion) {
                $npxCommand = (Get-Command node -CommandType Application -ErrorAction Stop | Select-Object -First 1).Source
                $runnerPrefix = @($entryPoint)
                Write-Host "REA: reusing installed package $ReaVersion."
                break
            }
        }
    }
}
function Invoke-Npx([string[]]$NpxArgs, [string]$StdoutPath, [string]$StderrPath, [string]$Phase) {
    # Windows PowerShell 5.1 wraps native stderr in ErrorRecord objects.
    # npm notices must not become terminating PowerShell errors; the native
    # exit code remains authoritative. Keep stderr in a separate diagnostic log.
    $previousPreference = $ErrorActionPreference
    $PSNativeCommandUseErrorActionPreference = $false
    try {
        $ErrorActionPreference = 'Continue'
        & $npxCommand @NpxArgs 1> $StdoutPath 2> $StderrPath
        $nativeExitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousPreference
    }
    if ($nativeExitCode -ne 0) {
        throw "REA failed during $Phase (exit $nativeExitCode). Inspect $StderrPath."
    }
}
function Invoke-Rea([string[]]$ReaArgs, [string]$Name) {
    $temp = Join-Path $output "$Name.pending.json"
    $log = Join-Path $output "$Name.stderr.txt"
    Write-Host "REA: $Name..."
    Invoke-Npx -NpxArgs ($runnerPrefix + $ReaArgs) -StdoutPath $temp -StderrPath $log -Phase $Name
    $report = Get-Content -LiteralPath $temp -Raw | ConvertFrom-Json
    if ($report.normalized_result.coverage.state -eq 'partial') {
        Write-Warning "REA reported partial coverage for $Name. Read coverage.issues before using the report."
    }
    Move-Item -LiteralPath $temp -Destination (Join-Path $output "$Name.json") -Force
}
Write-Host 'REA: checking version...'
Invoke-Npx -NpxArgs ($runnerPrefix + @('--version')) -StdoutPath (Join-Path $output 'version.txt') -StderrPath (Join-Path $output 'version.stderr.txt') -Phase 'version'
Invoke-Rea -ReaArgs @('inspect-managed-artifact', $assembly, '--json') -Name 'artifact'
$memberArgs = @('inspect-managed-members', $assembly, '--json')
foreach ($typeName in $TypeNames) { $memberArgs += @('--type', $typeName) }
Invoke-Rea -ReaArgs $memberArgs -Name 'members'
Write-Output "REA reports saved to $output"
# No setup command: avoids editing global agent configuration or requiring restart.
# These managed commands need no Hopper/Ghidra. Asset extraction is a separate step.
