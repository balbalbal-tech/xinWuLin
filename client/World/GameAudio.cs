using Godot;
namespace Jianxia2.Client.World;

/// <summary>Original supplied audio assets. Audio is presentation only and never advances simulation.</summary>
public partial class GameAudio : Node
{
    private AudioStreamPlayer _music=null!,_effect=null!;
    private string _current="";
    private MapAmbientAudio _ambient=null!;
    public MapAmbientAudio Ambient=>_ambient;
    private AudioStreamOggVorbis? _musicSource,_effectSource;
    public bool Muted {get;private set;}
    // The adventure scene owns only NPC click audio; legacy Main keeps its existing music.
    public bool EffectsOnly { get; init; }
    public override void _Ready()
    {
        if (EffectsOnly) return;
        _ambient=new MapAmbientAudio{Name="SourceEnvironment"};AddChild(_ambient);
        _music=new AudioStreamPlayer{Name="SourceMusic",VolumeDb=-23};AddChild(_music);
        _effect=new AudioStreamPlayer{Name="SourceCombatSound",VolumeDb=-13};AddChild(_effect);
        PlayMusic(10001);
    }
    public void EnterMap(uint mapId,Vector3 listener)
    {
        _ambient.LoadMap(mapId);_ambient.UpdateListener(listener);_ambient.SetMuted(Muted);PlayMusic(mapId);
    }
    public void UpdateListener(Vector3 position)=>_ambient.UpdateListener(position);
    public void StopAmbient(){if(_ambient is not null&&GodotObject.IsInstanceValid(_ambient))_ambient.StopAudio();}
    public void PlayMusic(uint mapId)
    {
        string track=mapId switch {10007=>"mpshaolin.ogg",10004=>"mpemei.ogg",10033=>"mpmingjiao.ogg",10036=>"mpwudang.ogg",10027=>"mpwudu.ogg",_=>"shan_he_zhi_mei.ogg"};
        if(_current==track)return;_current=track;
        var path="res://assets/audio/"+track;if(!Godot.FileAccess.FileExists(path))return;
        _music.Stop();_music.Stream=null;_musicSource?.Dispose();
        _musicSource=AudioStreamOggVorbis.LoadFromFile(path);_musicSource.Loop=true;_music.Stream=_musicSource;_music.Play();_music.StreamPaused=Muted;
    }
    public void Combat()
    {
        if(Muted)return;var path="res://assets/audio/jian.ogg";if(!Godot.FileAccess.FileExists(path))return;
        _effectSource??=AudioStreamOggVorbis.LoadFromFile(path);_effect.Stream=_effectSource;_effect.Play();
    }
    public void StopAudio()
    {
        StopNpcInteraction();
        _npcSource?.Dispose(); _npcSource=null;
        StopAmbient();
        if(_music is not null&&GodotObject.IsInstanceValid(_music)){_music.Stop();_music.Stream=null;}
        if(_effect is not null&&GodotObject.IsInstanceValid(_effect)){_effect.Stop();_effect.Stream=null;}
        _musicSource?.Dispose();_effectSource?.Dispose();_musicSource=null;_effectSource=null;
    }
    public override void _ExitTree()=>StopAudio();
    public void ToggleMute()
    {
        Muted=!Muted;
        if (_music is not null && GodotObject.IsInstanceValid(_music)) _music.StreamPaused=Muted;
        if (_ambient is not null && GodotObject.IsInstanceValid(_ambient)) _ambient.SetMuted(Muted);
        if (Muted)
        {
            if (_effect is not null && GodotObject.IsInstanceValid(_effect)) _effect.Stop();
            StopNpcInteraction();
        }
    }
}
