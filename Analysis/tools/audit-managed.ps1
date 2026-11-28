param([string]$GameRoot = (Join-Path $PSScriptRoot '..\..\CardWars\game'))
$ErrorActionPreference = 'Stop'
$output = Join-Path $PSScriptRoot '..\evidence\managed-audit.json'
Add-Type -Path (Join-Path $PSScriptRoot 'ManagedAudit.cs')
[ManagedAudit]::Run((Join-Path $GameRoot 'CardWars_Data\Managed\Assembly-CSharp.dll'), [IO.Path]::GetFullPath($output))
Get-Item -LiteralPath $output | Select-Object FullName,Length
