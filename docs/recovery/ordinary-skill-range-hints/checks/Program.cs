using Jianxia2.Shared;
using Jianxia2.BusinessHost;
using System.Text;

static class Program
{
    static int count;
    static void Check(bool yes,string label){if(!yes)throw new Exception(label);Console.WriteLine("PASS "+label);count++;}
    static void Carrier<T>(string name,Func<string,T> make,Func<T,ActiveSkillState> state)where T:Versioned
    {
        var small=make("");Check(ReferenceEquals(small,BusinessServer.FitForCheck(small)),name+"_small_identity");
        int pad=FrameCodec.MaxPayload-WireJson.Encode(small).Length;
        if(pad<0)throw new Exception("fixture already over budget");
        var exact=make(new string('a',pad));Check(WireJson.Encode(exact).Length==FrameCodec.MaxPayload&&ReferenceEquals(exact,BusinessServer.FitForCheck(exact)),name+"_exact_limit");
        var over=make(new string('a',pad+1));var fitted=BusinessServer.FitForCheck(over);
        Check(state(fitted).RootRanges is null&&state(over).RootRanges is not null,name+"_only_optional_removed");
        var expected=System.Text.Json.Nodes.JsonNode.Parse(WireJson.Encode(over))!;
        System.Text.Json.Nodes.JsonNode node=expected;
        if(name=="activeReply")node=node["state"]!;
        if(name=="ordinary")node=node["combat"]!;
        if(name=="ordinaryReply")node=node["state"]!["combat"]!;
        node.AsObject().Remove("rootRanges");
        Check(System.Text.Json.Nodes.JsonNode.DeepEquals(expected,System.Text.Json.Nodes.JsonNode.Parse(WireJson.Encode(fitted))),name+"_all_original_fields_preserved");
        Check(FrameCodec.EncodeJson(1,fitted).Length<=65535,name+"_frame_fits");
        var excessive=make(new string('a',FrameCodec.MaxPayload));var stripped=BusinessServer.FitForCheck(excessive);
        bool rejected=false;try{FrameCodec.EncodeJson(1,stripped);}catch(InvalidDataException){rejected=true;}
        Check(rejected,name+"_original_overflow_still_rejected");
    }
    static void Main()
    {
        var old=new ActiveSkillState();byte[] bytes=WireJson.Encode(old);
        Check(!Encoding.UTF8.GetString(bytes).Contains("rootRanges")&&ReferenceEquals(old,BusinessServer.FitForCheck(old)),"absent_hint_keeps_bytes_and_identity");
        var target=new ActiveSkillTarget(1,2,3,10025,50,50,"alive",new(),0,0,0);
        var events=Enumerable.Range(1,16).Select(i=>new ActiveSkillEvent(i,"35-1-1-1","Damage",35,35,2,35,1,1,1,2,i,"alive",1000+i,1,50,49,10,9,0,0,0,"synthetic")).ToArray();
        var hints=Enumerable.Range(0,106).Select(i=>new ActiveSkillRootRangeHint(i<2?0:i<22?1:2,i<2?0:i<22?(i-2)/2:(i-22)/2,i%2==0?35:36,2,100,true)).ToArray();
        ActiveSkillState Active(string code)=>new(){Code=code,Target=target,RabbitTargets=Enumerable.Repeat(target,10).ToArray(),PracticeTargets=Enumerable.Repeat(target,42).ToArray(),Events=events,RootRanges=hints};
        Carrier("active",Active,x=>x);
        Carrier("activeReply",s=>new ActiveSkillReply{Code=s,State=Active(""),Events=events},x=>x.State!);
        Carrier("ordinary",s=>new OrdinaryCombatState{Code=s,Combat=Active("")},x=>x.Combat!);
        Carrier("ordinaryReply",s=>new OrdinaryCombatReply{Code=s,State=new(){Combat=Active("")}},x=>x.State!.Combat!);
        string unknown=Jianxia2.Client.UI.GameUi.OrdinarySkillRangeText(null);
        Check(unknown.Contains("待同步")&&unknown.Contains("不判断当前施放资格"),"formatter_unknown");
        foreach(var h in new[]{new ActiveSkillRootRangeHint(0,0,35,1,100,true),new(0,0,35,2,100,false),new(0,0,36,1,100,true),new(0,0,36,2,100,false)})
        {
            string text=Jianxia2.Client.UI.GameUi.OrdinarySkillRangeText(h);
            Check(text.Contains(h.InRange?"范围内":"范围外")&&text.Contains($"技能{h.SkillId}·等级{h.SkillLevel}")&&text.Contains("原始范围100")&&text.Contains("主技能接取距离")&&text.Contains("仅为距离评价")&&text.Contains("非施放许可")&&text.Contains("不保证命中或子技能范围")&&!text.Contains("米"),$"formatter_{h.SkillId}_{h.SkillLevel}");
        }
        Console.WriteLine($"PASS total={count}; synthetic serialization only, not semantic admission or gameplay");
    }
}
