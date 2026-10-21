using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
if(args.Length!=3)throw new ArgumentException("private-client current-client-bin current-host-bin");
string root=Path.GetFullPath(args[0]),client=Path.GetFullPath(args[1]),host=Path.GetFullPath(args[2]);
var trees=Directory.GetFiles(root,"*.cs",SearchOption.AllDirectories).Where(p=>!p.Split(Path.DirectorySeparatorChar).Any(s=>s is "bin" or "obj" or ".godot"))
.Select(p=>CSharpSyntaxTree.ParseText(File.ReadAllText(p),new CSharpParseOptions(LanguageVersion.CSharp12),p)).Append(CSharpSyntaxTree.ParseText("global using System;global using System.Collections.Generic;global using System.IO;global using System.Linq;global using System.Net.Http;global using System.Threading;global using System.Threading.Tasks;",new CSharpParseOptions(LanguageVersion.CSharp12),"GeneratedImplicitUsings.cs")).ToArray();
var refs=((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Concat(Directory.GetFiles(client,"*.dll"))
.Where(p=>Path.GetFileName(p) is not("Jianxia2.Client.dll" or "Jianxia2.Shared.dll")).Append(Path.Combine(host,"Jianxia2.Shared.dll"))
.GroupBy(Path.GetFileNameWithoutExtension,StringComparer.OrdinalIgnoreCase).Select(g=>MetadataReference.CreateFromFile(g.Last())).ToArray();
var options=new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,allowUnsafe:true,nullableContextOptions:NullableContextOptions.Enable,metadataImportOptions:MetadataImportOptions.All);
var c=CSharpCompilation.Create("Jianxia2.Client.SourceBinding",trees,refs,options);
var errors=c.GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).ToArray();
foreach(var d in errors.Take(100))Console.WriteLine(d);
Console.WriteLine($"SOURCE_BINDING errors={errors.Length} sourceFiles={trees.Length}; no emit, no engine, no production mutation");
Environment.ExitCode=errors.Length==0?0:1;
