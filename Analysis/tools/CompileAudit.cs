using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public static class CompileAudit {
 public static string Run(string source,string managed,string report,string binary,string languageVersion,string[] extraReferences) {
  var parse=new CSharpParseOptions((LanguageVersion)Enum.Parse(typeof(LanguageVersion),languageVersion));
  var trees=Directory.GetFiles(source,"*.cs",SearchOption.AllDirectories).Select(p=>CSharpSyntaxTree.ParseText(File.ReadAllText(p),parse,p)).ToArray();
  var referencePaths=Directory.GetFiles(managed,"*.dll").Where(p=>Path.GetFileName(p)!="Assembly-CSharp.dll").Concat(extraReferences??new string[0]).Distinct();
  var references=referencePaths.Select(p=>MetadataReference.CreateFromFile(p)).ToArray();
  var compilation=CSharpCompilation.Create("Assembly-CSharp",trees,references,new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,allowUnsafe:true,optimizationLevel:OptimizationLevel.Release));
  using var stream=File.Create(binary);
  var result=compilation.Emit(stream);
  var diagnostics=result.Diagnostics.Where(d=>d.Severity==DiagnosticSeverity.Error || d.Severity==DiagnosticSeverity.Warning).Select(d=>new{id=d.Id,severity=d.Severity.ToString(),message=d.GetMessage(),file=d.Location.IsInSource?d.Location.GetLineSpan().Path:null,line=d.Location.IsInSource?d.Location.GetLineSpan().StartLinePosition.Line+1:0}).ToArray();
  var json=JsonSerializer.Serialize(new{compiler="Roslyn supplied with PowerShell",languageVersion,source,success=result.Success,sourceFiles=trees.Length,referenceFiles=references.Length,errors=diagnostics.Count(d=>d.severity=="Error"),warnings=diagnostics.Count(d=>d.severity=="Warning"),diagnostics,scope="Standalone compilation against the original managed DLLs. Does not test Unity import, scenes, Android, or gameplay."},new JsonSerializerOptions{WriteIndented=true});
  File.WriteAllText(report,json);
  return $"Compiled: {result.Success}; files: {trees.Length}; errors: {diagnostics.Count(d=>d.severity=="Error")}; warnings: {diagnostics.Count(d=>d.severity=="Warning")}";
 }
}
