using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;

// This identical test source compiles against two freshly built real Shared assemblies.
// No JSON serialization surrogate or replacement protocol is used.
internal sealed record GoldenRow(string Name,ushort Opcode,string Payload,string Frame,bool Accepted);
internal static class Golden14
{
    private static readonly JsonSerializerOptions Json=new(){WriteIndented=true};
    private static readonly NewTrainingEquipmentOwner Owner=new("合成-owner-\"\\\n",11,25,21,31,41);
    private static NewTrainingEquipmentSnapshot Snapshot(int kind)=>new(Owner,14,NewTrainingEquipmentProtocol.StorageProfile,
        NewTrainingEquipmentProtocol.PolicySha256,7,Checks.H('c'),Checks.H('d'),NewTrainingEquipmentProtocol.RawKey,
        NewTrainingEquipmentProtocol.DisplayItemType,kind==0?0:1,kind!=0,kind==2,kind==0?"":Checks.H('e'),
        kind==0?"":Checks.H('f'),NewTrainingEquipmentProtocol.DamagePolicySha256,kind==2?43:25,kind==2?43:25,kind==2?61:25);
    internal static List<GoldenRow> Build()
    {
        var rows=new List<GoldenRow>();long id=0;
        void Add(string name,ushort opcode,byte[] bytes,bool accepted=true)=>rows.Add(new(name,opcode,
            Convert.ToBase64String(bytes),Convert.ToBase64String(FrameCodec.Encode(opcode,bytes)),accepted));
        foreach(var op in new[]{NewTrainingEquipmentOperation.Read,NewTrainingEquipmentOperation.Cancel})
        {
            var q=new NewTrainingEquipmentRequest(1,NewTrainingEquipmentProtocol.Mode,++id,Owner,op,NewTrainingEquipmentAction.None,-1,"",Guid.Empty,0);
            Add("request-"+op,NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(q));
        }
        foreach(var op in new[]{NewTrainingEquipmentOperation.Prepare,NewTrainingEquipmentOperation.Confirm})
        foreach(var action in new[]{NewTrainingEquipmentAction.Claim,NewTrainingEquipmentAction.Equip,NewTrainingEquipmentAction.Unequip})
        {
            var q=new NewTrainingEquipmentRequest(1,NewTrainingEquipmentProtocol.Mode,++id,Owner,op,action,7,Checks.H('c'),
                op==NewTrainingEquipmentOperation.Confirm?Guid.Parse("12345678-1234-5678-9abc-def012345678"):Guid.Empty,
                action==NewTrainingEquipmentAction.Claim?NewTrainingEquipmentProtocol.TrainingNpcEntity:0);
            Add("request-"+op+"-"+action,NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(q));
        }
        foreach(int kind in new[]{0,1,2})
        foreach(string code in new[]{"state","committed","cancelled"})
            Add("reply-"+code+"-"+kind,NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,++id,true,code,Snapshot(kind))));
        foreach(var action in new[]{NewTrainingEquipmentAction.Claim,NewTrainingEquipmentAction.Equip,NewTrainingEquipmentAction.Unequip})
            Add("reply-prepared-"+action,NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,++id,true,"prepared",Snapshot(action==NewTrainingEquipmentAction.Claim?0:1),new(Guid.Parse("12345678-1234-5678-9abc-def012345678"),action,10000,NewTrainingEquipmentProtocol.Notice))));
        foreach(bool withState in new[]{false,true})
            Add("reply-rejected-"+withState,NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,++id,false,"Rejected:root_conflict",withState?Snapshot(1):null)));
        var positive=rows.ToArray();
        foreach(var row in positive)
        {
            string text=Encoding.UTF8.GetString(Convert.FromBase64String(row.Payload));
            Add(row.Name+"-null22extension",row.Opcode,Encoding.UTF8.GetBytes(text.Insert(1,"\"default1267\":null,")),false);
            Add(row.Name+"-unknown",row.Opcode,Encoding.UTF8.GetBytes(text.Insert(1,"\"unexpected\":1,")),false);
            Add(row.Name+"-duplicate",row.Opcode,Encoding.UTF8.GetBytes(text.Insert(1,"\"VERSION\":1,")),false);
        }
        string read=Encoding.UTF8.GetString(Convert.FromBase64String(positive[0].Payload));
        foreach((string name,string value) in new[]{("wrong-version",read.Replace("\"version\":1","\"version\":2")),
            ("zero-id",read.Replace("\"requestId\":1","\"requestId\":0")),
            ("unknown-mode",read.Replace(NewTrainingEquipmentProtocol.Mode,"unknown")),
            ("string-number",read.Replace("\"version\":1","\"version\":\"1\"")),
            ("schema22-extension",read.Insert(1,"\"default1267\":{\"schema\":22},")),("array","[]"),("null","null"),("empty",""),
            ("oversize",new string(' ',16385))})Add("malformed-"+name,NewTrainingEquipmentProtocol.Request,Encoding.UTF8.GetBytes(value),false);
        string state=Encoding.UTF8.GetString(Convert.FromBase64String(positive.First(x=>x.Name=="reply-state-1").Payload));
        foreach(int schema in new[]{22,23})Add("reply-schema-"+schema,NewTrainingEquipmentProtocol.Reply,Encoding.UTF8.GetBytes(state.Replace("\"storageSchemaVersion\":14","\"storageSchemaVersion\":"+schema)),false);
        return rows;
    }
    internal static void DecodeEvery(List<GoldenRow> rows,string origin)
    {
        foreach(var row in rows)
        {
            byte[] payload=Convert.FromBase64String(row.Payload),frame=Convert.FromBase64String(row.Frame);
            Checks.That(FrameCodec.Encode(row.Opcode,payload).SequenceEqual(frame),origin+":"+row.Name+":real_frame_bytes");
            using var input=new MemoryStream(frame,false);
            Packet packet=FrameCodec.ReadAsync(input).GetAwaiter().GetResult()??throw new InvalidDataException("frame_eof");
            Checks.That(packet.Opcode==row.Opcode&&packet.Payload.SequenceEqual(payload)&&input.Position==input.Length,origin+":"+row.Name+":real_frame_read");
            byte[] Decode()
            {
                byte[] encoded;
                if(packet.Opcode==NewTrainingEquipmentProtocol.Request)encoded=NewTrainingEquipmentProtocol.EncodeRequest(NewTrainingEquipmentProtocol.DecodeRequest(packet.Payload));
                else if(packet.Opcode==NewTrainingEquipmentProtocol.Reply)encoded=NewTrainingEquipmentProtocol.EncodeReply(NewTrainingEquipmentProtocol.DecodeReply(packet.Payload));
                else throw new InvalidDataException("fixture_opcode");
                return encoded;
            }
            if(row.Accepted)Checks.That(Decode().SequenceEqual(payload),origin+":"+row.Name+":real_codec_bytes");
            else Checks.Reject(()=>
            {
                // A negative vector is classified by its real decoder alone.
                // Encoder failures can never count as decoder rejection.
                if(packet.Opcode==NewTrainingEquipmentProtocol.Request)
                    _ = NewTrainingEquipmentProtocol.DecodeRequest(packet.Payload);
                else if(packet.Opcode==NewTrainingEquipmentProtocol.Reply)
                    _ = NewTrainingEquipmentProtocol.DecodeReply(packet.Payload);
                else throw new InvalidOperationException("fixture_opcode");
            },origin+":"+row.Name+":decoder_reject");
        }
    }
    internal static void Write(string path,List<GoldenRow> rows)=>File.WriteAllText(path,JsonSerializer.Serialize(rows,Json)+"\n");
    internal static List<GoldenRow> Read(string path)=>JsonSerializer.Deserialize<List<GoldenRow>>(File.ReadAllBytes(path))??throw new InvalidDataException("golden_null");
    internal static void Compare(List<GoldenRow> expected,List<GoldenRow> actual)
    {
        Checks.That(expected.Count==actual.Count,"golden_count");
        for(int i=0;i<expected.Count;i++)Checks.That(expected[i]==actual[i],"two_real_versions_exact_wire:"+expected[i].Name);
    }
}
