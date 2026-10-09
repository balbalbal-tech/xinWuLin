using Godot;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.World;

internal sealed record AudioObjectWitness(string Role,ulong Id,WeakReference<GodotObject> Wrapper)
{
    internal bool IsSource => Role.EndsWith("/cache") || Role.EndsWith("/getter");
}
internal sealed record AudioObjectState(string Role,ulong Id,bool NativeAlive,bool ManagedAlive,long ManagedNativePointer);
internal sealed record AudioOwnershipState(bool CacheEmpty,bool CallbackEmpty,bool PlayerOwnerEmpty,bool TargetOwnerEmpty,bool PlayerPresent,bool Playing,bool PlayerStreamEmpty);
internal sealed record AudioVoiceState(bool OriginalFormat,double Length,bool Playing,string Bus,float Gain,float Pitch);

// QA-only weak/value observers. No Godot resource or wrapper escapes a getter
// scope into the async driver; these methods never dispose somebody else's ref.
public partial class GameAudio
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal AudioObjectWitness[] ObserveAudioObjectsForQa(string role,bool legacy=false)
    {
        var result=new List<AudioObjectWitness>();
        void Add(string suffix,GodotObject? value)
        {
            if(value is not null&&GodotObject.IsInstanceValid(value))result.Add(new(role+"/"+suffix,value.GetInstanceId(),new WeakReference<GodotObject>(value)));
        }
        Add("owner",this);var player=legacy?_effect:_npcEffect;var cache=legacy?_effectSource:_npcSource;
        Add("player",player);Add("cache",cache);
        if(legacy){Add("music_player",_music);Add("ambient",_ambient);}
        if(player is not null&&GodotObject.IsInstanceValid(player))Add("getter",player.Stream);
        return result.ToArray();
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal AudioOwnershipState ObserveAudioOwnershipForQa(bool legacy=false)
    {
        var player=legacy?_effect:_npcEffect;
        bool present=player is not null&&GodotObject.IsInstanceValid(player);
        return new((legacy?_effectSource:_npcSource) is null,_npcCurrent is null,_npcPlayerOwner is null,_npcTargetOwner is null,present,
            present&&player!.Playing,!present||player!.Stream is null);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal AudioVoiceState ObserveNpcVoiceForQa()
    {
        var stream=_npcEffect!.Stream;
        return new(stream is AudioStreamOggVorbis ogg&&!ogg.Loop,stream?.GetLength()??0,_npcEffect.Playing,_npcEffect.Bus,_npcEffect.VolumeDb,_npcEffect.PitchScale);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static AudioObjectState[] ObserveWitnessesForQa(IEnumerable<AudioObjectWitness> witnesses)
    {
        var result=new List<AudioObjectState>();
        foreach(var witness in witnesses)
        {
            bool alive=witness.Wrapper.TryGetTarget(out var wrapper);
            result.Add(new(witness.Role,witness.Id,GodotObject.IsInstanceIdValid(witness.Id),alive,alive?wrapper!.NativeInstance.ToInt64():0));
        }
        return result.ToArray();
    }
}
