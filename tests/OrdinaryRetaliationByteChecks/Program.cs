global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
using Jianxia2.Shared;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryRetaliation;

// Synthetic serialization only. No BusinessStore/Host/root, catalog, IO or network.
internal static class Program
{
    private static void Require(bool value,string name) { if(!value)throw new Exception(name); }
    private static readonly JsonSerializerOptions Json = new(){WriteIndented=true};
    private static int NestedBytes<T>(T value)
    {
        // Place the value deep enough to dominate its real ledger indentation.
        object current=value!;
        for(int i=0;i<61;i++)current=new Dictionary<string,object>{{"x",current}};
        return JsonSerializer.SerializeToUtf8Bytes(current,Json).Length;
    }
    public static void Main()
    {
        var cut=new RetaliationCut(long.MaxValue-1,long.MaxValue-1,DateTimeOffset.MaxValue.ToUnixTimeMilliseconds());
        var hit=new RetaliationHit(16,cut,long.MaxValue,long.MaxValue,
            new AdventurePosition(100,long.MinValue,long.MinValue),new AdventurePosition(100,long.MinValue,long.MinValue),100,95,5);
        var close=new RetaliationClose(new string('_',128),new string('F',64),cut);
        // Subtract identical wrapper overhead; add back the replaced null token.
        // Coordinates intentionally
        // dominate real admitted Q16 coordinates; this is not valid-root evidence.
        int wrapper=NestedBytes<object?>(null);
        int hitBytes=NestedBytes(hit)-wrapper+4, closeBytes=NestedBytes(close)-wrapper+4;
        Require(hitBytes+256+4<8192,"hit_plus_scalar_growth");
        Require(closeBytes+256+2<8192,"close_plus_scalar_growth");
        Require(OrdinaryRetaliationStructure.ReservedCommands(null)==0,"absent_reserve");
        Require((long)17*8192==139264,"maximum_open_reserve_arithmetic");
        var session=new StoredRetaliationSession { Birth=new(new string('A',32),"begin",new string('B',64),
            new PracticeTargetRef(1,1,new string('C',64),2,new string('D',64),1),new(1,1,0),100) };
        var history=new StoredOrdinaryRetaliation { Sessions=[session] };
        Require(OrdinaryRetaliationStructure.ReservedCommands(history)==17,"open0");
        for(int n=1;n<=16;n++)
        {
            int hp=100-(n-1)*5;
            session.Hits.Add(new(n,new(n+1,n+1,n*2000),n,n,new(100,0,0),new(100,0,0),hp,hp-5,5));
            if(n==15)Require(OrdinaryRetaliationStructure.ReservedCommands(history)==2,"open15");
        }
        Require(OrdinaryRetaliationStructure.ReservedCommands(history)==1,"open16_close_reserved");
        session.Close=new("close",new string('E',64),new(18,18,34000));
        Require(OrdinaryRetaliationStructure.ReservedCommands(history)==0,"closed");
        var node=System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(hit))!.AsObject();
        node.Remove("HpBefore");bool rejected=false;
        try { _=JsonSerializer.Deserialize<RetaliationHit>(node.ToJsonString()); }
        catch(JsonException) { rejected=true; }
        Require(rejected,"required_hp_before");
        Console.WriteLine($"PASS hit_nested_bytes={hitBytes}; close_nested_bytes={closeBytes}; absent; open0/15/16; closed; required; max_open_arithmetic");
    }
}
