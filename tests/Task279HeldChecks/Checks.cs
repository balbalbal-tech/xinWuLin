using System;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

// Narrow tests of actual private wire-shape method, not a full State/root validator.
internal static class HeldTailProgressChecks
{
    internal static int Run()
    {
        var shape=typeof(StarterStoryEnvelope).GetMethod("StateShape",BindingFlags.Static|BindingFlags.NonPublic)!;
        const string prefix="{\"characterId\":1,\"generation\":1,\"revision\":1,\"level\":1,\"experience\":0,\"cash\":0,\"freeCells\":1,\"currentWeight\":0,\"maximumWeight\":1,\"task3359\":0,\"task3378\":0,\"tasks\":[],\"items\":[],\"mainTaskNew1B\":0,\"sourceCatalogSha256\":\"x\",\"policyId\":\"x\",\"mainTaskNew6B\":0,\"inventoryVersion\":2,\"noviceHunting\":{\"policyId\":\"x\",\"sourceCatalogSha256\":\"x\",\"adopted\":true,\"omitted7003\":false";
        bool Shape(string extra){using var d=JsonDocument.Parse(prefix+extra+"}}");return (bool)shape.Invoke(null,new object[]{d.RootElement})!;}
        int checks=0;
        void Check(bool pass){if(!pass)throw new Exception("held_tail_shape_"+checks);checks++;}
        Check(Shape(""));
        Check(Shape(",\"heldVerifiedTailCount\":0"));
        Check(Shape(",\"heldVerifiedTailCount\":5"));
        foreach(string value in new[]{"-1","6","null","\"5\"","1.5"})Check(!Shape(",\"heldVerifiedTailCount\":"+value));
        Check(!Shape(",\"heldVerifiedTailCount\":5,\"heldVerifiedTailCount\":5"));
        Check(!Shape(",\"untrustedCount\":5"));
        var before=new NoviceHuntingStoryState("x","x",true,false);
        var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase};
        int oldBytes=JsonSerializer.SerializeToUtf8Bytes(before,options).Length;
        int newBytes=JsonSerializer.SerializeToUtf8Bytes(before with{HeldVerifiedTailCount=5},options).Length;
        Check(newBytes-oldBytes==Encoding.UTF8.GetByteCount(",\"heldVerifiedTailCount\":5"));
        Console.WriteLine($"{checks} narrow checks passed; optional count bytes +{newBytes-oldBytes}; not full envelope/root or maximum packet validation");
        return 0;
    }
}
