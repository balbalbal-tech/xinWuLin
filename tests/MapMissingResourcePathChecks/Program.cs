using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
public static class Program
{
 public static void Main(string[] args)
 {
  if(args.Length!=1||(args[0]!="baseline"&&args[0]!="candidate"))throw new Exception("mode label only");
  var rows=new List<object>();
  foreach(var item in new[]{("asset","terrain.png"),("map","map.json"),("navigation","navigation.json.gz"),("ground","ground.json.gz"),("rendering","rendering.json.gz")})
  foreach(string variant in new[]{"ascii","unicode"})
  {
   string path=(variant=="ascii"?"res://assets/maps/map1/":"res://assets/maps/中文 地图/")+item.Item2;
   try{ControlledMissingMapAssets.Throw(item.Item1,path);throw new Exception("expected missing-resource exception");}
   catch(FileNotFoundException error)
   {
    rows.Add(new{Id=item.Item1+":"+variant,Path=path,Message=error.Message,FileName=error.FileName,
     ExceptionType=error.GetType().FullName,HResult=error.HResult,InnerExceptionIsNull=error.InnerException is null,
     Recoverable=RecoveryFilter.IsRecoverable(error),
     // Source-bound display string only. No Main/status Label/tooltip executes.
     Diagnostic="NEW 世界未就绪："+"数据被拒绝："+error.Message});
   }
  }
  if(rows.Count!=10)throw new Exception("row inventory");
  Console.WriteLine(JsonSerializer.Serialize(new{Schema="map-missing-resource-message-v1",Mode=args[0],Rows=rows}));
 }
}
