using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.MobileWorldProtocol;

internal static class Program
{
    static int assertions;
    static readonly List<object> groups = [];
    static readonly byte[] Body = Convert.FromHexString("0B00000016000000210000002C0000000807060504030201");
    static void Check(bool value) { assertions++; if (!value) throw new Exception("assertion " + assertions); }
    static void Throws<T>(Action action) where T : Exception
    {
        assertions++;
        try { action(); } catch (T) { return; }
        throw new Exception("expected " + typeof(T).Name + " at " + assertions);
    }
    static void Group(string name, int expected, Action test)
    {
        int start = assertions; test(); int count = assertions-start;
        if(count!=expected)throw new Exception("wrong planned assertion count: "+name+" "+count);
        groups.Add(new { name, assertions = count });
        Console.WriteLine("CHECK " + name + " " + count);
    }
    static void Main()
    {
        Group("query2_wire",5,()=>{
            var p=MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(0x0807060504030201UL));
            Check(p.Opcode==603);
            Check(p.Payload.SequenceEqual(Convert.FromHexString("020000000102030405060708")));
            Check(MobileWorldCodec.DecodeLifeSkillCostPointRequest(p).Sequence==0x0807060504030201UL);
            Check(MobileWorldCodec.DecodeLifeSkillCostPointRequest(MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(0))).Sequence==0);
            Check(MobileWorldCodec.DecodeLifeSkillCostPointRequest(MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(ulong.MaxValue))).Sequence==ulong.MaxValue);
        });
        Group("request_domain_and_shape",26,()=>{
            byte[] valid=MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(9)).Payload;
            foreach(uint mask in new uint[]{0,4,8,16,30,uint.MaxValue}) {
                byte[] bad=(byte[])valid.Clone(); BinaryPrimitives.WriteUInt32LittleEndian(bad,mask);
                Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(new(603,bad)));
            }
            for(int length=0;length<12;length++) {
                byte[] shortBody=valid[..length];
                Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(new(603,shortBody)));
            }
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(new(603,valid.Concat(new byte[]{0}).ToArray())));
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(new(604,valid)));
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(null!));
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(new(603,null!)));
            Throws<ArgumentNullException>(()=>MobileWorldCodec.EncodeLifeSkillCostPointRequest(null!));
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(new(603,valid),new(MaxPayloadBytes:11)));
            Throws<ProtocolException>(()=>MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(9),new(MaxPayloadBytes:11)));
            Check(MobileWorldCodec.DecodeLifeSkillCostPointRequest(MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(9),new(MaxPayloadBytes:12)),new(MaxPayloadBytes:12)).Sequence==9);
        });
        Group("fixed_body_fields_and_opaque_time",7,()=>{
            var x=MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(Body);
            Check(x.DailyAddedJingLi==11);Check(x.DailyAddedQiLi==22);Check(x.ItemAddedJingLi==33);Check(x.ItemAddedQiLi==44);Check(x.NextRecoverTime==0x0102030405060708UL);
            Check(MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(new byte[24])==new MobileLifeSkillCostPointInfo(0,0,0,0,0));
            Check(MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(Enumerable.Repeat((byte)255,24).ToArray())==new MobileLifeSkillCostPointInfo(uint.MaxValue,uint.MaxValue,uint.MaxValue,uint.MaxValue,ulong.MaxValue));
        });
        Group("body_shape_and_limits",30,()=>{
            for(int length=0;length<24;length++) { byte[] bad=new byte[length];Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(bad)); }
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(new byte[25]));
            Check(MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(Body,new(MaxPayloadBytes:37)).DailyAddedJingLi==11);
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(Body,new(MaxPayloadBytes:36)));
            Check(MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(Body,new(MaxCollectionCount:0)).ItemAddedQiLi==44);
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(Body,new(MaxPayloadBytes:-1)));
            Throws<ArgumentNullException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(null!));
        });
        Group("rpc_envelope_only",6,()=>{
            var x=MobileWorldCodec.DecodeRpcResponse(MobileWorldCodec.EncodeRpcResponse(new(Body,99,0,true)));
            Check(x.Sequence==99);Check(x.Body.SequenceEqual(Body));Check(x.Error==0&&x.EndOfResponse);
            Check(MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(x.Body).NextRecoverTime==0x0102030405060708UL);
            Check(MobileWorldCodec.DecodeRpcResponse(MobileWorldCodec.EncodeRpcResponse(new([],99,7,true))).Error==7);
            Check(!MobileWorldCodec.DecodeRpcResponse(MobileWorldCodec.EncodeRpcResponse(new(Body,99,0,false))).EndOfResponse);
        });
        Group("existing_skill4_unchanged",6,()=>{
            var p=MobileWorldCodec.EncodeLifeSkillInfoRequest(new(4,7));
            Check(MobileWorldCodec.DecodeLifeSkillInfoRequest(p)==new LifeSkillInfoRequest(4,7));
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointRequest(p));
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillInfoRequest(MobileWorldCodec.EncodeLifeSkillCostPointRequest(new(7))));
            Throws<ProtocolException>(()=>MobileWorldCodec.EncodeLifeSkillInfoRequest(new(2,7)));
            byte[] skill=Convert.FromHexString("01000000050000000600000007000000");
            Check(MobileWorldCodec.DecodeLifeSkillInfoBody(skill).Single()==new MobileLifeSkillRecord(5,6,7));
            Throws<ProtocolException>(()=>MobileWorldCodec.DecodeLifeSkillCostPointInfoBody(skill));
        });
        if(assertions!=80)throw new Exception("planned total mismatch");
        Console.WriteLine(JsonSerializer.Serialize(new { status="PASS", groups=groups, assertions, network=false, host=false, authentication=false, store=false, native=false }));
    }
}
