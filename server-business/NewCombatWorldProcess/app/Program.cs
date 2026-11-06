using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldProcess;

internal static class Program
{
    private static void Send(WorldReply reply)
    {byte[] bytes=WorldWire.Encode(reply);if(bytes.Length>WorldWire.MaximumReplyBytes)throw new InvalidOperationException("reply_size");Console.Out.WriteLine(Encoding.UTF8.GetString(bytes));Console.Out.Flush();}
    private static byte[]? ReadLineBounded()
    {
        var b=new List<byte>();Stream input=Console.OpenStandardInput();
        while(true){int value=input.ReadByte();if(value<0)return b.Count==0?null:throw new JsonException("unterminated_request");if(value==10)return b.ToArray();if(b.Count==WorldWire.MaximumRequestBytes)throw new JsonException("request_size");b.Add((byte)value);}
    }
    public static int Main(string[] args)
    {
        try
        {
            string path;string? witness=null;
            if(args.Length is 5 or 6&&args[0]=="create")
            {
                if(!int.TryParse(args[2],out int ownerLevel)||!int.TryParse(args[3],out int targetLevel)||!uint.TryParse(args[4],out uint seed))return 2;
                var fresh=WorldJournal.CreateNew(args[1],new(Guid.NewGuid(),1,1,Guid.NewGuid(),ownerLevel,Guid.NewGuid(),targetLevel,seed));
                if(!fresh.Accepted||fresh.Store is null){Console.Error.WriteLine(fresh.Code);return 3;}path=fresh.Store.StorePath;if(args.Length==6)witness=args[5];
            }
            else if(args.Length is 2 or 3&&args[0]=="open"){path=args[1];if(args.Length==3)witness=args[2];}
            else {Console.Error.WriteLine("create <owned-parent> <owner-level> <target-level> <seed> OR open <NEW-world-path>");return 2;}
            var opened=WorldService.Open(path);if(!opened.Accepted||opened.Service is null||opened.Current is null){Console.Error.WriteLine(opened.Code);return 3;}
            using var service=opened.Service;
            if(witness is not null)
            {
                string target=Path.GetFullPath(witness),parent=Path.GetDirectoryName(Path.GetFullPath(path))!;
                if(!target.StartsWith(parent+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new ArgumentException("witness_must_be_in_owned_parent");
                var assemblies=new[]{typeof(Program).Assembly,typeof(WorldService).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly};
                byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(assemblies.Select(a=>new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()}));
                using var output=new FileStream(target,FileMode.CreateNew,FileAccess.Write,FileShare.None);output.Write(bytes);output.Flush(true);
            }
            Send(new(WorldWire.Protocol,Guid.Empty,WorldReplyKind.Snapshot,"ready:"+Path.GetFileName(path),opened.Current,null));
            while(true)
            {
                byte[]? bytes=ReadLineBounded();if(bytes is null)break;
                WorldRequest request;
                try{request=WorldWire.Decode<WorldRequest>(bytes,WorldWire.MaximumRequestBytes);}
                catch(JsonException){Send(new(WorldWire.Protocol,Guid.Empty,WorldReplyKind.VerifiedRejected,"invalid_wire",null,null));continue;}
                Send(service.Handle(request));
            }
            return 0;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or ArgumentException)
        {Console.Error.WriteLine(e.GetType().Name+":"+e.Message);return 1;}
    }
}
