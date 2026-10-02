using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client;

/// <summary>Standalone rendered all-map acceptance tour; off unless --qa-map-tour.</summary>
public partial class Main
{
    private bool _qaMapTour,_qaTourSampling;
    private QaEngineLogger? _qaTourLogger;
    private List<MapSummary> _qaTourCatalog=[];
    private readonly List<QaTourMap> _qaTourMaps=[];
    private readonly List<double> _qaTourFrameMs=[];
    private double _qaTourPreviousFrame;
    private sealed record QaTourMap(uint MapId,string Name,string Status,string Screenshot="",long PayloadBytes=0,double LoadMilliseconds=0,
        double CaptureMilliseconds=0,double ObservedFps=0,double AverageFrameMs=0,double P95FrameMs=0,int FrameSamples=0,int MeshNodes=0,
        int ErrorCount=0,int WarningCount=0,string Detail="",QaTourTileCoverage? Tilemaps=null);
    private sealed record QaTourTileCoverage(long SourceTilemaps,long ActiveTilemaps,long SourceCells,long VisibleCells,long NullSpriteCells,long InactiveCells,long NativeBatches,long PayloadVertices,long ActualMeshVertices,long SourceNullTextureCells,string[] SourceWarnings,JsonElement[] SourceNullTextureMetadata);
    private void QaTourInstallLogger(){_qaTourLogger=new QaEngineLogger();OS.AddLogger(_qaTourLogger);}
    private void QaObserveMapTour(Packet packet)
    {if(_qaMapTour&&packet.Opcode==Op.MapListResult)_qaTourCatalog=packet.Json<MapListResult>().Maps;}
    private void QaTourProcess(double delta)
    {
        if(!_qaMapTour||!_qaTourSampling)return;
        double now=_qaClock.Elapsed.TotalMilliseconds;
        if(_qaTourPreviousFrame>0)_qaTourFrameMs.Add(now-_qaTourPreviousFrame);
        _qaTourPreviousFrame=now;
    }
    private async Task QaRunMapTour()
    {
        _qaCase="map-tour-renderer-guard";
        QaAssert(DisplayServer.GetName()!="headless","Map tour requires actual rendered viewport; headless screenshots are not accepted");
        _qaCase="map-tour-disposable-ui-account";
        QaFill("Username",_qaUsername);QaFill("Password",_qaPassword);QaPress("RegisterButton");
        await QaUntil(()=>_qaAuthSucceeded&&_ui.Page=="characters",12,"Map tour registration failed");
        QaAssert(_qaCharacters.Count==0,"Map tour uses a fresh disposable local account");
        QaFill("CharacterName","QaTour"+Guid.NewGuid().ToString("N")[..8]);QaPress("CreateCharacterButton");
        await QaUntil(()=>_qaCharacters.Count==1,8,"Map tour character creation failed");
        _qaTourLogger!.MapId=10001;double initialStart=_qaClock.Elapsed.TotalMilliseconds;
        QaPress("SelectCharacter_"+_qaCharacters[0].Id);
        await QaUntil(()=>QaSelf() is not null&&_ui.Page=="world"&&_world.Visible,60,"Map tour initial world load failed");
        double initialLoad=_qaClock.Elapsed.TotalMilliseconds-initialStart;
        QaPress("OpenTravel");await QaUntil(()=>_qaTourCatalog.Count>0,10,"Map tour did not receive actual server map catalog");QaTap(Key.Escape);await QaFrames(2);
        _qaCase="map-tour-catalog";
        QaAssert(_qaTourCatalog.Count==29&&_qaTourCatalog.All(m=>m.Available)&&_qaTourCatalog.Select(m=>m.MapId).Distinct().Count()==29,"Server catalog exposes exactly 29 unique available destinations");
        var catalog=_qaTourCatalog.OrderBy(m=>m.MapId==_snapshot!.MapId?0:1).ThenBy(m=>m.RecommendedLevel).ThenBy(m=>m.MapId).ToList();
        foreach(var entry in catalog)_qaTourMaps.Add(new(entry.MapId,entry.Name,"not_run",Detail:"Not yet visited"));
        QaWriteTourReport();
        for(int index=0;index<catalog.Count;index++)
        {
            var map=catalog[index];_qaCase="map-tour-"+map.MapId;_qaTourLogger.MapId=map.MapId;
            _qaTourMaps[index]=new(map.MapId,map.Name,"loading");QaWriteTourReport();
            double started=_qaClock.Elapsed.TotalMilliseconds;double loadMs=initialLoad;long bytes=0;
            try
            {
                if(_snapshot!.MapId!=map.MapId)
                {
                    QaAssert(QaSelf()!.InSafeZone,"Tour starts normal travel from current safe camp");
                    QaPress("OpenTravel");await QaUntil(()=>QaFind<Button>("Travel_"+map.MapId) is not null,10,"Catalog travel control missing: "+map.MapId);
                    QaAssert(QaFind<Button>("Travel_"+map.MapId) is {Disabled:false},"Fresh character can use catalog destination "+map.MapId);
                    long mark=_qaReplySequence;started=_qaClock.Elapsed.TotalMilliseconds;QaPress("Travel_"+map.MapId);
                    await QaUntil(()=>_snapshot!.MapId==map.MapId&&_map?.MapId==map.MapId&&_world.Visible&&!_ui.ModalOpen,60,"Authoritative map/presentation travel failed: "+map.MapId);
                    QaAssert(_qaReplies.Any(r=>r.Sequence>mark&&r.Opcode==Op.Travel&&r.Success),"Server accepted normal UI travel");
                    loadMs=_qaClock.Elapsed.TotalMilliseconds-started;
                }
                await QaFrames(6);await QaSeconds(.6);
                QaAssert(_snapshot!.MapId==map.MapId&&QaSelf()!.MapId==map.MapId&&_map!.MapId==map.MapId,"Server, self and MapLoader agree on destination");
                QaAssert(_world.Visible&&_map!.IsVisibleInTree()&&_map.GetParent()==_world,"Current map is visibly attached beneath world root");
                QaAssert(QaNodes(_world).OfType<MapLoader>().Count()==1&&_map!.Name=="SourceMap_"+map.MapId,"Exactly one current SourceMap root remains after queued cleanup");
                QaAssert(_actors.ContainsKey(_selfId)&&_actors[_selfId].IsVisibleInTree(),"Player actor is present and visible in destination");
                QaAssert(_snapshot.Npcs.All(n=>_actors.ContainsKey(n.Id)),"All destination NPCs have presentation actors");
                int meshes=QaNodes(_map!).OfType<MeshInstance3D>().Count();QaAssert(meshes>0,"Converted destination contains real mesh nodes");
                var folder=DirAccess.GetDirectoriesAt("res://assets/maps").Single(n=>n.StartsWith(map.MapId+"_",StringComparison.Ordinal));
                QaTourTileCoverage tiles;
                using(var payload=Godot.FileAccess.Open("res://assets/maps/"+folder+"/map.json",Godot.FileAccess.ModeFlags.Read))
                {
                    bytes=(long)payload.GetLength();using var document=JsonDocument.Parse(payload.GetBuffer(bytes));var root=document.RootElement;var stats=root.GetProperty("statistics");
                    long sourceCells=stats.GetProperty("sourceTileCells").GetInt64(),visibleCells=stats.GetProperty("visibleTileCells").GetInt64(),nullCells=stats.GetProperty("nullSpriteTileCells").GetInt64(),inactiveCells=stats.GetProperty("inactiveTileCells").GetInt64();
                    long sourceLayers=stats.GetProperty("sourceTilemaps").GetInt64(),activeLayers=stats.GetProperty("activeTilemaps").GetInt64(),nativeBatches=stats.GetProperty("nativeTilemapBatches").GetInt64(),vertices=stats.GetProperty("tilemapVertices").GetInt64();
                    QaAssert(sourceLayers>0&&activeLayers>0&&visibleCells>0&&nativeBatches>0,"Corrected source payload includes active Tilemap floor layers/cells/batches");
                    QaAssert(sourceCells==visibleCells+nullCells+inactiveCells,"Every source Tilemap cell is accounted for as visible, null-sprite or inactive");
                    // Textureless source sprites are already included in nullSpriteTileCells.
                    // Report their audited subset separately; never double-count them or invent geometry.
                    long nullTextureCells=stats.GetProperty("sourceNullTextureTileCells").GetInt64();
                    long expectedNullTextureCells=map.MapId==10009?1:0;
                    QaAssert(nullTextureCells==expectedNullTextureCells&&nullTextureCells<=nullCells,"Source-null-texture subset is exactly one audited cell on 10009 and zero elsewhere");
                    var sourceWarnings=root.GetProperty("warnings").EnumerateArray().Select(w=>w.GetString()??"").ToArray();
                    var unresolved=root.GetProperty("tilemaps").EnumerateArray().SelectMany(layer=>layer.GetProperty("unresolvedCells").EnumerateArray()).Select(cell=>cell.Clone()).ToArray();
                    QaAssert(unresolved.LongLength==nullTextureCells,"Every textureless source cell retains explicit unresolved-cell metadata");
                    if(nullTextureCells>0)
                    {
                        QaAssert(sourceWarnings.Any(w=>w.Contains("Source Tilemap has 1 active cell",StringComparison.Ordinal)&&w.Contains("no source texture",StringComparison.Ordinal)),"Audited textureless source cell retains its explicit conversion warning");
                        QaAssert(unresolved.All(cell=>cell.GetProperty("cell").GetArrayLength()==3&&!string.IsNullOrWhiteSpace(cell.GetProperty("sprite").GetString())&&cell.GetProperty("reason").GetString()!.Contains("texture fileID 0",StringComparison.Ordinal)),"Source warning retains cell coordinates, original sprite GUID and texture-fileID-zero reason");
                        GD.Print("QA_SOURCE_WARNING map="+map.MapId+" source_null_texture_cells="+nullTextureCells+"; retained metadata-only with no invented replacement");
                    }
                    int batchIndex=0;long emittedCells=0,emittedVertices=0,actualVertices=0,actualBatches=0;
                    foreach(var batch in root.GetProperty("batches").EnumerateArray())
                    {
                        if(batch.TryGetProperty("sourceKind",out var kind)&&kind.GetString()=="tilemap")
                        {
                            emittedCells+=batch.GetProperty("tileCount").GetInt64();emittedVertices+=batch.GetProperty("vertexCount").GetInt64();
                            var native=_map!.GetNodeOrNull<MeshInstance3D>("Batch_"+batchIndex);
                            if(native?.Mesh is ArrayMesh mesh&&mesh.GetSurfaceCount()>0){actualBatches++;actualVertices+=mesh.SurfaceGetArrayLen(0);}
                        }
                        batchIndex++;
                    }
                    QaAssert(emittedCells==visibleCells&&emittedVertices==vertices,"Tilemap emitted batch metadata conserves visible cells and vertices");
                    QaAssert(actualBatches==nativeBatches&&actualVertices==vertices,"All Tilemap floor batches exist as native meshes with exact expected vertices");
                    QaAssert(_map!.SourceTileCellCount==sourceCells&&_map.VisibleTileCellCount==visibleCells&&_map.TilemapCount==sourceLayers&&_map.LoadedTilemapBatchCount==nativeBatches,"MapLoader runtime Tilemap counters match corrected source coverage");
                    tiles=new(sourceLayers,activeLayers,sourceCells,visibleCells,nullCells,inactiveCells,nativeBatches,vertices,actualVertices,nullTextureCells,sourceWarnings,unresolved);
                }
                string audioManifest=$"res://assets/audio/maps/{map.MapId}.json";
                int expectedVoices=0;
                if(Godot.FileAccess.FileExists(audioManifest))
                {
                    using var audioData=JsonDocument.Parse(Godot.FileAccess.GetFileAsString(audioManifest));
                    expectedVoices=audioData.RootElement.GetProperty("statistics").GetProperty("eligibleOnLoad").GetInt32();
                }
                QaAssert(_audio.Ambient.MapId==map.MapId&&_audio.Ambient.LoadedVoiceCount==expectedVoices,
                    "Source ambient voices match this map and previous map voices are released: "+expectedVoices);
                QaAssert(QaNodes(_audio.Ambient).OfType<AudioStreamPlayer>().Count()==expectedVoices,
                    "Each active source ambient emitter owns exactly one real Godot audio player");
                _qaTourFrameMs.Clear();_qaTourPreviousFrame=0;_qaTourSampling=true;await QaSeconds(1.2);_qaTourSampling=false;
                double fps=Performance.GetMonitor(Performance.Monitor.TimeFps);var frames=_qaTourFrameMs.Order().ToArray();
                double mean=frames.Length>0?frames.Average():0,p95=frames.Length>0?frames[Math.Min(frames.Length-1,(int)Math.Ceiling(frames.Length*.95)-1)]:0;
                string screenshot="map-tour-map-"+map.MapId+".png";await QaCapture("map-"+map.MapId);
                QaAssert(_qaScreenshots.Contains(screenshot),"Actual viewport PNG saved for destination "+map.MapId);
                var diagnostics=_qaTourLogger.Entries.Where(e=>e.MapId==map.MapId).ToArray();int errors=diagnostics.Count(e=>e.Severity=="error"),warnings=diagnostics.Count(e=>e.Severity=="warning");
                _qaTourMaps[index]=new(map.MapId,map.Name,errors==0?"pass":"fail",screenshot,bytes,Math.Round(loadMs,2),Math.Round(_qaClock.Elapsed.TotalMilliseconds-started,2),fps,Math.Round(mean,2),Math.Round(p95,2),frames.Length,meshes,errors,warnings,errors==0?(tiles.SourceNullTextureCells>0?"Captured with audited source warning: one textureless source cell remains metadata-only; no replacement invented":"Rendered viewport captured; visual correctness requires image review"):"Engine errors occurred during map load/render",tiles);
                QaWriteTourReport();GD.Print($"QA_MAP_CAPTURE {map.MapId} load_ms={loadMs:F1} fps={fps:F1} frame_p95_ms={p95:F1} bytes={bytes} screenshot={screenshot}");
                // Continue after engine diagnostics to collect every map; final report fails.
            }
            catch(Exception e)
            {
                _qaTourSampling=false;var diagnostics=_qaTourLogger.Entries.Where(x=>x.MapId==map.MapId).ToArray();
                _qaTourMaps[index]=new(map.MapId,map.Name,"fail",PayloadBytes:bytes,LoadMilliseconds:Math.Round(_qaClock.Elapsed.TotalMilliseconds-started,2),ErrorCount:diagnostics.Count(x=>x.Severity=="error"),WarningCount:diagnostics.Count(x=>x.Severity=="warning"),Detail:e.GetType().Name+": "+e.Message);
                QaWriteTourReport();throw;
            }
        }
        _qaCase="map-tour-completeness";
        QaAssert(_qaTourMaps.Count==29&&_qaTourMaps.All(m=>m.Status=="pass")&&_qaTourMaps.Select(m=>m.Screenshot).Distinct().Count()==29,"All 29 destinations captured through successful authoritative UI travel with no engine errors");
        QaPress("LogoutButton");await QaUntil(()=>_ui.Page=="login",6,"Map tour final logout failed");
        QaAssert(_audio.Ambient.LoadedVoiceCount==0,"Returning to login releases all scene ambient audio");
    }
    private void QaWriteTourReport()
    {
        var entries=_qaTourLogger?.Entries.ToArray()??[];
        var report=new{suite="jianxia2-rendered-map-tour-v1",expectedMaps=29,visited=_qaTourMaps.Count(m=>m.Screenshot!=""),attempted=_qaTourMaps.Count(m=>m.Status!="not_run"),
            succeeded=_qaTourMaps.Count(m=>m.Status=="pass"),failed=_qaTourMaps.Count(m=>m.Status=="fail"),notRun=29-_qaTourMaps.Count(m=>m.Status is "pass" or "fail"),
            passed=_qaTourMaps.Count==29&&_qaTourMaps.All(m=>m.Status=="pass")&&entries.All(e=>e.Severity!="error"),
            display=DisplayServer.GetName(),renderer=ProjectSettings.GetSetting("rendering/renderer/rendering_method").AsString(),videoAdapter=RenderingServer.GetVideoAdapterName(),videoVendor=RenderingServer.GetVideoAdapterVendor(),
            performanceInterpretation="Observational only: software/cloud renderers vary; no strict FPS pass threshold. CaptureMilliseconds includes settle, sampling and screenshot time.",
            slowestLoads=_qaTourMaps.Where(m=>m.LoadMilliseconds>0).OrderByDescending(m=>m.LoadMilliseconds).Take(5).Select(m=>new{m.MapId,m.Name,m.LoadMilliseconds,m.PayloadBytes}),
            slowestFrames=_qaTourMaps.Where(m=>m.FrameSamples>0).OrderByDescending(m=>m.P95FrameMs).Take(5).Select(m=>new{m.MapId,m.Name,m.ObservedFps,m.AverageFrameMs,m.P95FrameMs,m.FrameSamples}),
            sourceCoverageComplete=_qaTourMaps.Count==29&&_qaTourMaps.All(m=>m.Status=="pass"&&m.Tilemaps?.SourceNullTextureCells==0),
            sourceNullTextureCells=_qaTourMaps.Sum(m=>m.Tilemaps?.SourceNullTextureCells??0),
            sourceWarnings=_qaTourMaps.Where(m=>m.Tilemaps?.SourceNullTextureCells>0).Select(m=>new{m.MapId,m.Name,m.Tilemaps!.SourceNullTextureCells,m.Tilemaps.SourceWarnings,m.Tilemaps.SourceNullTextureMetadata}),
            maps=_qaTourMaps,engineDiagnostics=entries,limitations=new[]{"Synthetic in-engine UI travel, not manual pointer testing","Screenshots require visual review; scene/mesh presence alone does not prove correct ground coverage","No FPS threshold is used"}};
        System.IO.File.WriteAllText(System.IO.Path.Combine(_qaOutput,"map-tour.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
    }
    private void QaTourFinish()
    {
        _qaTourSampling=false;
        if(_qaTourLogger?.Entries.Any(e=>e.Severity=="error")==true)QaRecord("map-tour-engine-errors",false,"Engine logger recorded errors; see map-tour.json and full Godot log");
        QaWriteTourReport();if(_qaTourLogger is not null){OS.RemoveLogger(_qaTourLogger);_qaTourLogger.Dispose();_qaTourLogger=null;}
    }
}
