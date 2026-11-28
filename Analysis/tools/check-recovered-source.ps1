param(
 [string]$Source = (Join-Path $PSScriptRoot '..\recovered-source\Assembly-CSharp-Legacy'),
 [string]$Managed = (Join-Path $PSScriptRoot '..\..\CardWars\game\CardWars_Data\Managed'),
 [string]$LanguageVersion = 'CSharp4',
 [string[]]$ExtraReferences = @(),
 [ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$ReportStem = 'source-compilation'
)
$ErrorActionPreference = 'Stop'
$references = @(
 (Join-Path $PSHOME 'Microsoft.CodeAnalysis.dll'),
 (Join-Path $PSHOME 'Microsoft.CodeAnalysis.CSharp.dll'),
 [System.Collections.Immutable.ImmutableArray].Assembly.Location,
 [System.Text.Json.JsonSerializer].Assembly.Location
)
$references += @(Get-ChildItem -LiteralPath (Join-Path $PSHOME 'ref') -Filter '*.dll' | Where-Object Name -notin @('System.Collections.Immutable.dll','System.Text.Json.dll') | ForEach-Object FullName)
Add-Type -Path (Join-Path $PSScriptRoot 'CompileAudit.cs') -ReferencedAssemblies $references -IgnoreWarnings -CompilerOptions '/nowarn:1701'
[CompileAudit]::Run(
 [IO.Path]::GetFullPath($Source),
 [IO.Path]::GetFullPath($Managed),
 [IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\evidence\$ReportStem.json")),
 [IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\evidence\$ReportStem.verification.dll")), $LanguageVersion, $ExtraReferences)
