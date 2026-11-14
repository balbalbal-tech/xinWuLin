global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
using System.Text;
using Jianxia2.BusinessHost.Quest293Planning;
static class Checks
{
    static void Need(bool value,string label){if(!value)throw new Exception(label);}
    static void Reject(Action action,string label){try{action();}catch(Exception ex)when(ex is InvalidDataException or IOException or ArgumentException){return;}throw new Exception("expected rejection: "+label);}
    static void Main(string[] args)
    {
        string original=args[0],root=args[1];Directory.CreateDirectory(root);
        foreach(var f in Quest293SourceCatalog.Files){string p=Path.Combine(root,f.Path);Directory.CreateDirectory(Path.GetDirectoryName(p)!);File.Copy(Path.Combine(original,f.Path),p,true);}
        var basis=Quest293SourceCatalog.Load(root);Gates.Old(basis);Gates.New(basis);
        // Latin1 is used only as a byte-preserving CRLF/LF transform, not a table decoder.
        foreach(var f in Quest293SourceCatalog.Files){string p=Path.Combine(root,f.Path);var s=Encoding.Latin1.GetString(File.ReadAllBytes(p));File.WriteAllBytes(p,Encoding.Latin1.GetBytes(s.Replace("\r\n","\n",StringComparison.Ordinal)));}
        var lf=Quest293SourceCatalog.Load(root);Gates.New(lf);Need(lf.SourceDigest==basis.SourceDigest,"identity changed for newline-only input");Reject(()=>Gates.Old(lf),"old fixed digest admits LF");
        string script=Path.Combine(root,"script/task/global_task/gtask_head.lua");File.AppendAllText(script,"\n-- non-semantic audit-only comment\n",Encoding.ASCII);
        var comment=Quest293SourceCatalog.Load(root);Gates.New(comment);Need(comment.SourceDigest==basis.SourceDigest,"identity changed for comment");Need(comment.ActualFileDigests.Any(x=>basis.ActualFileDigests[x.Key]!=x.Value),"audit failed to retain changed digests");Reject(()=>Gates.Old(comment),"old fixed digest admits changed bytes");
        string table=Path.Combine(root,"settings/gtask/gtask_main.txt");byte[] valid=File.ReadAllBytes(table);Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding(936);var lines=enc.GetString(valid).Split('\n');var headers=lines[0].Split('\t');var cells=lines[247].Split('\t');cells[Array.IndexOf(headers,"Task_Prize")]="999";lines[247]=string.Join('\t',cells);File.WriteAllBytes(table,enc.GetBytes(string.Join('\n',lines)));Reject(()=>Quest293SourceCatalog.Load(root),"changed required semantic row");File.WriteAllBytes(table,valid);
        File.Move(table,table+".held",true);Reject(()=>Quest293SourceCatalog.Load(root),"missing required file");File.Move(table+".held",table);
        File.WriteAllBytes(table,new byte[2*1024*1024+1]);Reject(()=>Quest293SourceCatalog.Load(root),"read budget");File.WriteAllBytes(table,valid);
        Gates.New(Quest293SourceCatalog.Load(root));
        Console.WriteLine("PASS original and LF/comment variants; historical identity stable and audit digests changed; old gate rejects variants; required-row, missing-file and budget rejects. No transaction, Store, Host or Lua execution.");
    }
}

internal static class Gates
{
    internal static void Old(Quest293SourceCatalog source)
    {
        if(source.ActualFileDigests.Count!=Quest293SourceCatalog.Files.Length||
            Quest293SourceCatalog.Files.Any(f=>!source.ActualFileDigests.TryGetValue(f.Path,out var hash)||hash!=f.Sha256))
            throw new InvalidDataException("quest293_fixed_source_required");
    }
    internal static void New(Quest293SourceCatalog source)
    {
        // Loaded file digests are provenance diagnostics, not a resource admission gate.
        // Parsing and bounded reads are enforced by the catalog; receipt/source-version
        // identities remain independently validated below.
        if(source.ActualFileDigests.Count!=Quest293SourceCatalog.Files.Length||
            Quest293SourceCatalog.Files.Any(f=>!source.ActualFileDigests.ContainsKey(f.Path)))
            throw new InvalidDataException("quest293_source_files_not_loaded");
    }
}
