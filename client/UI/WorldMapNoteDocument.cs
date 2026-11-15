using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.UI;

// NEW local personal data only. These values never grant movement or map access.
public sealed record WorldMapNoteOwner(string Mode,string DirectoryId,string SlotId,string CharacterId);
public sealed record WorldMapSavedNote(string Name,double X,double Z);
public sealed record WorldMapNoteDocument(int Version,WorldMapNoteOwner Owner,uint MapId,WorldMapSavedNote[] Notes);
public static class WorldMapNoteDocumentCodec
{
    public const string Mode="NEW-configured-ordinary-lobby-notes-v1";
    public const int MaximumBytes=16*1024,MaximumNotes=8;
    private static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    private static bool DirectoryToken(string? value)=>value is not null&&Guid.TryParseExact(value,"N",out var id)&&
        id!=Guid.Empty&&value==id.ToString("N");
    // Directory protocol supplies an opaque <=128 character ID; preserve exact spelling.
    // Reject ill-formed UTF16 instead of allowing JSON replacement-character aliases.
    private static bool CharacterToken(string? value)
    {
        if(string.IsNullOrWhiteSpace(value)||value.Length>128||value.Any(char.IsControl))return false;
        for(int i=0;i<value.Length;i++)
        {
            if(char.IsHighSurrogate(value[i])){if(i+1>=value.Length||!char.IsLowSurrogate(value[++i]))return false;}
            else if(char.IsLowSurrogate(value[i]))return false;
        }
        return true;
    }
    private static bool OwnerValid(WorldMapNoteOwner? owner)=>owner is not null&&owner.Mode==Mode&&
        DirectoryToken(owner.DirectoryId)&&DirectoryToken(owner.SlotId)&&CharacterToken(owner.CharacterId);
    // Canonical bounded identity tuple; no raw identity or map name is a filesystem path.
    public static string? FileName(WorldMapNoteOwner owner,uint mapId)
    {
        if(!OwnerValid(owner)||mapId==0)return null;
        byte[] key=JsonSerializer.SerializeToUtf8Bytes(new[]{owner.Mode,owner.DirectoryId,owner.SlotId,owner.CharacterId,
            mapId.ToString(System.Globalization.CultureInfo.InvariantCulture)},Json);
        return Convert.ToHexString(SHA256.HashData(key)).ToLowerInvariant()+".json";
    }
    private static bool Valid(WorldMapNoteDocument? document,WorldMapNoteOwner owner,uint mapId,Func<uint,double,double,bool> allowed)
    {
        if(!OwnerValid(owner)||mapId==0||document is null||document.Version!=1||document.Owner!=owner||
            document.MapId!=mapId||document.Notes is not{Length:<=MaximumNotes})return false;
        var positions=new HashSet<(double,double)>();
        foreach(var note in document.Notes)
        {
            if(note is null||note.Name is not{Length:>=1 and <=24}||note.Name!=note.Name.Trim()||!CharacterToken(note.Name)||
                !double.IsFinite(note.X)||!double.IsFinite(note.Z)||Math.Abs(note.X)>100000||Math.Abs(note.Z)>100000||
                !positions.Add((note.X,note.Z))||!allowed(mapId,note.X,note.Z))return false;
        }
        return true;
    }
    private static bool Fields(JsonElement value,params string[] names)
    {
        if(value.ValueKind!=JsonValueKind.Object)return false;
        var remaining=new HashSet<string>(names,StringComparer.Ordinal);
        foreach(var property in value.EnumerateObject())if(!remaining.Remove(property.Name))return false;
        return remaining.Count==0;
    }
    private static bool Shape(JsonElement root)
    {
        if(!Fields(root,"Version","Owner","MapId","Notes")||
            !Fields(root.GetProperty("Owner"),"Mode","DirectoryId","SlotId","CharacterId"))return false;
        var notes=root.GetProperty("Notes");
        return notes.ValueKind==JsonValueKind.Array&&notes.GetArrayLength()<=MaximumNotes&&
            notes.EnumerateArray().All(note=>Fields(note,"Name","X","Z"));
    }
    // The caller must enforce the byte limit BEFORE allocating/reading a file body.
    public static bool TryDecode(ReadOnlySpan<byte> bytes,WorldMapNoteOwner owner,uint mapId,
        Func<uint,double,double,bool> allowed,out WorldMapSavedNote[] notes)
    {
        notes=[];if(bytes.Length==0||bytes.Length>MaximumBytes)return false;
        try
        {
            using var parsed=JsonDocument.Parse(bytes.ToArray());
            if(!Shape(parsed.RootElement))return false;
            var document=parsed.RootElement.Deserialize<WorldMapNoteDocument>(Json);
            if(!Valid(document,owner,mapId,allowed))return false;
            notes=document!.Notes.Select(n=>new WorldMapSavedNote(n.Name,n.X,n.Z)).ToArray();return true;
        }
        catch(JsonException){return false;}
    }
    public static bool TryEncode(WorldMapNoteOwner owner,uint mapId,IReadOnlyList<WorldMapSavedNote> notes,
        Func<uint,double,double,bool> allowed,out byte[] bytes)
    {
        bytes=[];if(notes.Count>MaximumNotes)return false;
        var document=new WorldMapNoteDocument(1,owner,mapId,notes.ToArray());
        if(!Valid(document,owner,mapId,allowed))return false;
        var encoded=JsonSerializer.SerializeToUtf8Bytes(document,Json);
        if(encoded.Length>MaximumBytes)return false;
        bytes=encoded;return true;
    }
}
