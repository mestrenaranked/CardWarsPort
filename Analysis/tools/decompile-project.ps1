param(
    [string]$IlspyDirectory = (Join-Path $PSScriptRoot '..\..\..\Ferramentas\ILSpy_windows_11.2.0.10050-x64'),
    [string]$ManagedDirectory = (Join-Path $PSScriptRoot '..\..\CardWars\game\CardWars_Data\Managed'),
    [string]$Destination = (Join-Path $PSScriptRoot '..\recovered-source\Assembly-CSharp-Legacy'),
    [string]$LanguageVersion = 'CSharp4'
)
$ErrorActionPreference = 'Stop'
$tool = [IO.Path]::GetFullPath($IlspyDirectory)
$managed = [IO.Path]::GetFullPath($ManagedDirectory)
$target = [IO.Path]::GetFullPath($Destination)
if ((Test-Path -LiteralPath $target) -and (Get-ChildItem -LiteralPath $target -Force | Select-Object -First 1)) {
    throw "Destination must be new or empty: $target"
}
[Reflection.Assembly]::LoadFrom((Join-Path $tool 'ICSharpCode.Decompiler.dll')) | Out-Null
$inputAssembly = Join-Path $managed 'Assembly-CSharp.dll'
$resolver = [ICSharpCode.Decompiler.Metadata.UniversalAssemblyResolver]::new(
    $inputAssembly, $false, '.NETFramework,Version=v3.5', $null,
    [System.Reflection.PortableExecutable.PEStreamOptions]::PrefetchEntireImage,
    [System.Reflection.Metadata.MetadataReaderOptions]::Default)
$resolver.AddSearchDirectory($managed)
$language = [ICSharpCode.Decompiler.CSharp.LanguageVersion][Enum]::Parse([ICSharpCode.Decompiler.CSharp.LanguageVersion], $LanguageVersion)
$settings = [ICSharpCode.Decompiler.DecompilerSettings]::new($language)
$decompiler = [ICSharpCode.Decompiler.CSharp.ProjectDecompiler.WholeProjectDecompiler]::new($settings, $resolver, $null, $null, $null)
$decompiler.MaxDegreeOfParallelism = 2
$decompiler.LanguageVersion = $language
$module = [ICSharpCode.Decompiler.Metadata.PEFile]::new(
    $inputAssembly,
    [System.Reflection.PortableExecutable.PEStreamOptions]::PrefetchEntireImage,
    [System.Reflection.Metadata.MetadataReaderOptions]::Default, $null)
try {
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    $decompiler.DecompileProject($module, $target, [Threading.CancellationToken]::None)
    $errorsFound = @($decompiler.Errors | ForEach-Object { $_.ToString() })
    $repairs = @()
    if ($LanguageVersion -eq 'CSharp4') {
        $fpsPath = Join-Path $target 'NcDrawFpsRect.cs'
        $fpsSource = [IO.File]::ReadAllText($fpsPath)
        # ILSpy 11.2 can leave one ref local in this iterator despite C# 4 settings.
        if ($fpsSource.Contains('ref Color reference = ref this.color;')) {
            if (-not $fpsSource.Contains('reference = color;')) { throw 'Unexpected NcDrawFpsRect source; repair skipped.' }
            $fpsSource = $fpsSource.Replace('ref Color reference = ref this.color;', '').Replace('reference = color;', 'this.color = color;')
            [IO.File]::WriteAllText($fpsPath, $fpsSource)
            $repairs += 'NcDrawFpsRect.FPS: replace temporary ref local with direct field assignment.'
        }
    }
    $report = [ordered]@{
        tool = 'ILSpy ICSharpCode.Decompiler'
        toolVersion = [ICSharpCode.Decompiler.CSharp.ProjectDecompiler.WholeProjectDecompiler].Assembly.GetName().Version.ToString()
        languageVersion = $LanguageVersion
        sourceSha256 = (Get-FileHash -LiteralPath $inputAssembly -Algorithm SHA256).Hash.ToLowerInvariant()
        destination = $target
        csFiles = @(Get-ChildItem -LiteralPath $target -Recurse -Filter '*.cs').Count
        errors = $errorsFound
        compatibilityRepairs = $repairs
        compiled = $false
        limitation = 'Decompiled source is not the original Unity project. Compilation and behavior require separate validation.'
    }
    $report | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $PSScriptRoot '..\evidence\ilspy-decompilation.json') -Encoding utf8
    $report | ConvertTo-Json -Depth 6
}
finally { $module.Dispose() }
